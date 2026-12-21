using System.Net.Http;
using System.Windows;
using System.Windows.Forms;
using GameScout.App.Services;
using GameScout.App.ViewModels;
using GameScout.Core.Abstractions;
using GameScout.Core.DependencyInjection;
using GameScout.Core.Games;
using GameScout.Core.Net;
using GameScout.Core.Settings;
using GameScout.Core.Updating;
using Microsoft.Extensions.DependencyInjection;
using Application = System.Windows.Application;

namespace GameScout.App;

/// <summary>
/// Application composition root. Builds the DI container, owns the tray icon, and runs the initial
/// scans on launch.
/// </summary>
public partial class App : Application, IDisposable
{
    private static readonly string UserAgent = $"GameScout/{AppInfo.NumericVersion} (+https://github.com/lukr-99/GameScout)";

    private ServiceProvider? _services;
    private NotifyIcon? _tray;
    private MainWindow? _window;
    private MainWindowViewModel? _viewModel;
    private ScanLog? _log;
    private ToolStripMenuItem? _updateMenuItem;
    private UpdateCoordinator? _updates;
    private bool _exiting;

    /// <inheritdoc/>
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        bool startInTray = e.Args.Any(a =>
            a.Equals(StartupRegistration.StartupArgument, StringComparison.OrdinalIgnoreCase));

        _services = BuildServices();

        _log = _services.GetRequiredService<ScanLog>();
        _log.Info($"app started v{AppInfo.Version} ({(startInTray ? "tray" : "window")} mode)");

        // Restore the persisted theme before any window is created so its chrome comes up tinted.
        SettingsService settings = _services.GetRequiredService<SettingsService>();
        ThemeManager theme = _services.GetRequiredService<ThemeManager>();
        theme.Apply(ThemeManager.Parse(settings.Current.Theme));

        _viewModel = _services.GetRequiredService<MainWindowViewModel>();
        _viewModel.Free.ScanCompleted += OnFreeScanCompleted;
        _viewModel.Deals.ScanCompleted += report => _log?.RecordDeals(report);

        SetupTrayIcon();

        _window = _services.GetRequiredService<MainWindow>();
        if (!startInTray)
            _window.Show();

        // Kick off both scans immediately so the rundown is ready by the time the user looks.
        _viewModel.RefreshAll();

        // Check for a newer release in the background; notify via the tray if one is found.
        _ = CheckForUpdatesAsync();
    }

    private async Task CheckForUpdatesAsync()
    {
        if (_services is null)
            return;

        _updates = _services.GetRequiredService<UpdateCoordinator>();
        if (await _updates.CheckAsync().ConfigureAwait(true) is { } update)
            OnUpdateAvailable(update.Version);
    }

    private void OnUpdateAvailable(string version)
    {
        _log?.Info($"update available: {version}");

        if (_updateMenuItem is not null && _updates?.MenuLabel is { } label)
        {
            _updateMenuItem.Text = label;
            _updateMenuItem.Visible = true;
        }

        if (_tray is not null)
        {
            _tray.BalloonTipTitle = $"Update available: {version}";
            _tray.BalloonTipText = "Open the tray menu and choose Install update.";
            _tray.ShowBalloonTip(6000);
        }
    }

    private async Task InstallUpdateAsync()
    {
        if (_updates is null)
            return;

        if (await _updates.InstallAsync().ConfigureAwait(true))
        {
            _log?.Info($"update installer started for {_updates.Available?.Version}; exiting");
            ExitApp();
            return;
        }

        _log?.Info($"update failed: {_updates.StatusText}");
        UrlOpener.Open(GameScoutReleases.ReleasesPageUrl);
    }

    private ServiceProvider BuildServices()
    {
        var services = new ServiceCollection();

        string settingsPath = System.IO.Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "GameScout",
            "settings.json");
        var settingsStore = new JsonGameScoutSettingsStore(settingsPath);
        var settingsService = new SettingsService(settingsStore);
        services.AddSingleton(settingsStore);
        services.AddSingleton(settingsService);

        services.AddSingleton(_ =>
        {
            var http = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };
            http.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent);
            return http;
        });
        services.AddSingleton<IHttpTextClient>(sp => new HttpTextClient(sp.GetRequiredService<HttpClient>()));
        services.AddGameScoutCore(options =>
        {
            options.Locale = settingsService.Current.Locale;
            options.Country = settingsService.Current.Country;
        });

        string dataFolder = System.IO.Path.GetDirectoryName(settingsPath)!;
        var updateHttp = new HttpClient { Timeout = TimeSpan.FromMinutes(10) };
        updateHttp.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent);
        services.AddSingleton(updateHttp);
        services.AddSingleton<IInstallerLauncher, ProcessInstallerLauncher>();
        services.AddGameScoutUpdates(AppInfo.NumericVersion, updateHttp, System.IO.Path.Combine(dataFolder, "updates"));
        services.AddSingleton(sp => new UpdateCoordinator(
            sp.GetRequiredService<DotNetLib.Core.Updating.UpdateService>(),
            sp.GetRequiredService<UpdateInstaller>(),
            TimeProvider.System,
            AppInfo.IsPreRelease));

        services.AddSingleton(_ => new ThemeManager(this));
        services.AddSingleton<StartupRegistration>();
        services.AddSingleton<ScanLog>();

        services.AddSingleton<FreeGamesViewModel>();
        services.AddSingleton<DealsViewModel>();
        services.AddSingleton<MainWindowViewModel>();
        services.AddTransient<SettingsViewModel>();
        services.AddTransient<SettingsWindow>();
        services.AddTransient<AboutWindow>();
        services.AddSingleton<MainWindow>();

        return services.BuildServiceProvider();
    }

    /// <summary>Brings the main window to the foreground, restoring it from the tray if needed.</summary>
    public void ShowWindow()
    {
        if (_window is null)
            return;

        _window.Show();
        _window.WindowState = WindowState.Normal;
        _window.Activate();
        _window.Topmost = true;
        _window.Topmost = false;
    }

    /// <summary>Hides the main window to the notification area without exiting.</summary>
    public void HideToTray() => _window?.Hide();

    /// <summary>Shows the modal settings editor owned by <paramref name="owner"/>.</summary>
    /// <param name="owner">Window that owns the settings dialog.</param>
    public void ShowSettings(Window owner)
    {
        if (_services is null)
            return;

        SettingsWindow settingsWindow = _services.GetRequiredService<SettingsWindow>();
        settingsWindow.Owner = owner;
        if (settingsWindow.ShowDialog() == true)
            _log?.Info("settings saved; changes apply on next launch");
    }

    /// <summary>Shows the modal About page owned by <paramref name="owner"/>.</summary>
    /// <param name="owner">Window that owns the About dialog.</param>
    public void ShowAbout(Window owner)
    {
        if (_services is null)
            return;

        AboutWindow about = _services.GetRequiredService<AboutWindow>();
        about.Owner = owner;
        about.ShowDialog();
    }

    /// <summary>Fully exits the application, removing the tray icon.</summary>
    public void ExitApp()
    {
        _exiting = true;
        if (_tray is not null)
        {
            _tray.Visible = false;
            _tray.Dispose();
            _tray = null;
        }

        Shutdown();
    }

    /// <summary>Whether an explicit exit is in progress (used by the window to allow closing).</summary>
    public bool IsExiting => _exiting;

    /// <inheritdoc/>
    protected override void OnExit(ExitEventArgs e)
    {
        Dispose();
        base.OnExit(e);
    }

    /// <summary>Disposes the tray icon and the service provider (which owns the HttpClient).</summary>
    public void Dispose()
    {
        _tray?.Dispose();
        _tray = null;
        _services?.Dispose();
        _services = null;
        GC.SuppressFinalize(this);
    }

    private void SetupTrayIcon()
    {
        var menu = new ContextMenuStrip();
        menu.Items.Add("Show rundown", null, (_, _) => ShowWindow());
        menu.Items.Add("Refresh now", null, (_, _) => _viewModel?.RefreshAll());
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Open log folder", null, (_, _) => OpenLogFolder());

        _updateMenuItem = new ToolStripMenuItem("Install update") { Visible = false };
        _updateMenuItem.Click += (_, _) => _ = InstallUpdateAsync();
        menu.Items.Add(_updateMenuItem);

        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Exit", null, (_, _) => ExitApp());

        _tray = new NotifyIcon
        {
            Icon = AppIcon.LoadTrayIcon(),
            Text = AppInfo.TitleWithVersion,
            Visible = true,
            ContextMenuStrip = menu,
        };
        _tray.DoubleClick += (_, _) => ShowWindow();
    }

    private void OpenLogFolder()
    {
        string? folder = _log is null ? null : System.IO.Path.GetDirectoryName(_log.FilePath);
        UrlOpener.Open(folder);
    }

    private void OnFreeScanCompleted(FreeGameReport report)
    {
        _log?.RecordFree(report);

        if (_tray is null)
            return;

        // Only surface a balloon when the window isn't already showing the result.
        bool windowVisible = _window is { IsVisible: true, WindowState: not WindowState.Minimized };
        if (windowVisible)
            return;

        int free = report.CurrentlyFree.Count();
        string title = free > 0
            ? $"{free} free game{(free == 1 ? string.Empty : "s")} available"
            : "No free games right now";
        string body = free > 0
            ? string.Join(", ", report.CurrentlyFree.Take(4).Select(g => g.Title))
            : "Nothing to grab at the moment.";

        _tray.BalloonTipTitle = title;
        _tray.BalloonTipText = body;
        _tray.ShowBalloonTip(6000);
    }
}
