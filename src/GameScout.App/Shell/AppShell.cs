using System.Windows;
using System.Windows.Threading;
using DotNetLib.Tray;
using GameScout.App.Services;
using GameScout.App.Theming;
using GameScout.App.ViewModels;
using GameScout.Core.DependencyInjection;
using GameScout.Core.Games;
using GameScout.Core.Hosting;
using GameScout.Core.Settings;
using GameScout.Core.Updating;
using GameScout.Core.Watching;

namespace GameScout.App.Shell;

/// <summary>
/// Runs the app around the tray icon: the main window, the scans and the re-scan timer, the
/// notifications (watchlist matches first), the update hand-off and exit.
/// </summary>
public sealed class AppShell : IDisposable
{
    /// <summary>How often the app scans again while it runs, so watched games are caught in time.</summary>
    public static readonly TimeSpan RescanInterval = TimeSpan.FromHours(4);

    private readonly MainWindow _window;
    private readonly MainWindowViewModel _model;
    private readonly SettingsService _settings;
    private readonly ThemeService _theme;
    private readonly UpdateCoordinator _updates;
    private readonly ScanLog _log;
    private readonly GameScoutOptions _region;
    private readonly Func<SettingsWindow> _newSettingsWindow;
    private readonly Func<AboutWindow> _newAboutWindow;
    private readonly WatchAlerts _watchAlerts = new();
    private readonly DispatcherTimer _rescan = new() { Interval = RescanInterval };
    private TrayIconHost? _tray;
    private SettingsWindow? _settingsWindow;
    private bool _watchNotifiedThisScan;
    private bool _updateNotified;
    private bool _exiting;

    /// <summary>Initializes the shell (constructor injection from the composition root).</summary>
    public AppShell(
        MainWindow window,
        MainWindowViewModel model,
        SettingsService settings,
        ThemeService theme,
        UpdateCoordinator updates,
        ScanLog log,
        GameScoutOptions region,
        Func<SettingsWindow> newSettingsWindow,
        Func<AboutWindow> newAboutWindow)
    {
        _window = window ?? throw new ArgumentNullException(nameof(window));
        _model = model ?? throw new ArgumentNullException(nameof(model));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _theme = theme ?? throw new ArgumentNullException(nameof(theme));
        _updates = updates ?? throw new ArgumentNullException(nameof(updates));
        _log = log ?? throw new ArgumentNullException(nameof(log));
        _region = region ?? throw new ArgumentNullException(nameof(region));
        _newSettingsWindow = newSettingsWindow ?? throw new ArgumentNullException(nameof(newSettingsWindow));
        _newAboutWindow = newAboutWindow ?? throw new ArgumentNullException(nameof(newAboutWindow));
    }

    /// <summary>Starts the app: theme, tray icon, window, first scans, update check and the timer.</summary>
    /// <param name="startInTray">Stay hidden in the tray (the Windows sign-in start).</param>
    public void Start(bool startInTray)
    {
        _log.Info($"app started v{AppInfo.Version} ({(startInTray ? "tray" : "window")} mode)");

        _theme.Applied += (_, _) => Render();
        _theme.Apply(_settings.Current.Theme);
        UrlOpener.Prepare = _theme.Attach;

        _tray = new TrayIconHost(AppInfo.TitleWithVersion, leftClick: ShowWindow);
        if (AppIconFile.Load() is { } icon)
            _tray.SetIcon(icon);

        _settings.Changed += OnSettingsChanged;
        _model.Free.Shown += (_, _) => OnOffersShown();
        _model.Deals.Shown += (_, _) => OnOffersShown();
        _model.Free.ScanCompleted += OnFreeScanCompleted;
        _model.Deals.ScanCompleted += report => _log.RecordDeals(report);
        _updates.Changed += (_, _) => OnUpdatesChanged();

        _window.SettingsRequested += (_, section) => ShowSettings(section);
        _window.AboutRequested += (_, _) => ShowAbout(_window);
        _window.HideRequested += (_, _) => _window.Hide();
        _theme.Track(_window);

        Render();
        if (!startInTray)
            ShowWindow();

        _model.RefreshAll();
        _rescan.Tick += (_, _) => _model.RefreshAll();
        _rescan.Start();

        if (_settings.Current.CheckForUpdates)
            _ = _updates.CheckAsync();
    }

    /// <summary>Brings the main window to the front, from the tray if needed.</summary>
    public void ShowWindow()
    {
        _window.Show();
        if (_window.WindowState == WindowState.Minimized)
            _window.WindowState = WindowState.Normal;
        _window.Activate();
        _window.Topmost = true;
        _window.Topmost = false;
    }

    /// <summary>Removes the tray icon and stops the timer.</summary>
    public void Dispose()
    {
        _rescan.Stop();
        _tray?.Dispose();
        _tray = null;
        _theme.Dispose();
    }

    private void ShowSettings(string? section)
    {
        if (_settingsWindow is null)
        {
            _settingsWindow = _newSettingsWindow();
            _theme.Track(_settingsWindow);
            _settingsWindow.AboutRequested += (_, _) => ShowAbout(_settingsWindow);
            _settingsWindow.Closed += (_, _) => _settingsWindow = null;
            if (_window.IsVisible)
                _settingsWindow.Owner = _window;
            else
                _settingsWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            _settingsWindow.Show();
        }

        _settingsWindow.Activate();
        if (section is not null)
            _settingsWindow.JumpTo(section);
    }

    private void ShowAbout(Window owner)
    {
        AboutWindow about = _newAboutWindow();
        _theme.Track(about);
        if (owner.IsVisible)
            about.Owner = owner;
        about.ShowDialog();
    }

    private void OnSettingsChanged(object? sender, GameScoutSettings before)
    {
        GameScoutSettings now = _settings.Current;
        if (now.Theme != before.Theme)
            _theme.Apply(now.Theme);

        if (now.Locale != before.Locale || now.Country != before.Country)
        {
            _region.Locale = now.Locale;
            _region.Country = now.Country;
            _log.Info($"region changed to {now.Locale}/{now.Country}; scanning again");
            _ = _model.Free.RefreshAsync();
        }

        Render();
    }

    private void OnOffersShown()
    {
        IReadOnlyList<WatchHit> fresh = _watchAlerts.TakeNew([.. _model.Free.WatchHits, .. _model.Deals.WatchHits]);
        if (fresh.Count > 0)
        {
            _watchNotifiedThisScan = true;
            WatchHit first = fresh[0];
            string title = fresh.Count == 1
                ? $"{first.Title} is {(first.IsFree ? "free" : "on sale")}"
                : $"{fresh.Count} games from your watchlist";
            string body = string.Join("\n", fresh.Take(4).Select(h => $"{h.Title}: {h.PriceText} on {h.Store.DisplayName()}"));
            _tray?.Notify(title, body);
            _log.Info($"watchlist: {string.Join("; ", fresh.Select(h => $"{h.Title} ({h.Store}) {h.PriceText}"))}");
        }

        Render();
    }

    private void OnFreeScanCompleted(FreeGameReport report)
    {
        _log.RecordFree(report);

        // The watchlist balloon already spoke for this scan; one balloon at a time.
        bool watchSpoke = _watchNotifiedThisScan;
        _watchNotifiedThisScan = false;
        if (watchSpoke || _tray is null || _window is { IsVisible: true, WindowState: not WindowState.Minimized })
            return;

        int free = _model.Free.CurrentlyFree.Count;
        string body = free > 0
            ? string.Join(", ", _model.Free.CurrentlyFree.Take(4).Select(g => g.Title))
            : "Nothing to grab at the moment.";
        _tray.Notify(ScoutSummary.FreeLine(free), body);
    }

    private void OnUpdatesChanged()
    {
        switch (_updates.State)
        {
            case UpdateState.Available when !_updateNotified && _updates.CanInstall:
                _updateNotified = true;
                _log.Info($"update available: {_updates.Available?.Version}");
                _tray?.Notify($"Update {_updates.Available?.Version} is ready", "Open the tray menu or Settings > Updates to install it.");
                break;
            case UpdateState.Started:
                _log.Info($"update installer started for {_updates.Available?.Version}; exiting");
                Exit();
                return;
            case UpdateState.Failed:
                _log.Info($"update failed: {_updates.StatusText}");
                TrayMessageWindow.Inform("GameScout update", _updates.StatusText, _theme.Attach);
                break;
        }

        Render();
    }

    private void InstallUpdate()
    {
        if (_updates.CanInstall)
            _ = _updates.InstallAsync();
        else
            UrlOpener.Open(GameScoutReleases.ReleasesPageUrl);
    }

    private void Render()
    {
        if (_tray is null)
            return;

        int? free = _model.Free.HasScanned ? _model.Free.CurrentlyFree.Count : null;
        int watched = _model.Free.WatchHits.Count + _model.Deals.WatchHits.Count;
        _tray.SetToolTip(ScoutSummary.ToolTip(AppInfo.TitleWithVersion, free, watched));
        _tray.SetMenu(TrayMenu.Build(
            new TrayMenuState(
                free is { } count ? ScoutSummary.FreeLine(count) : "Scanning...",
                watched > 0 ? $"★ {watched} from your watchlist" : null,
                _updates.MenuLabel),
            new TrayMenuActions(
                ShowRundown: ShowWindow,
                Refresh: _model.RefreshAll,
                OpenSettings: () => ShowSettings(null),
                OpenStores: () => ShowSettings("stores"),
                InstallUpdate: InstallUpdate,
                OpenLogFolder: () => UrlOpener.Open(System.IO.Path.GetDirectoryName(_log.FilePath)),
                Exit: Exit)));
    }

    private void Exit()
    {
        if (_exiting)
            return;
        _exiting = true;
        _window.AllowClose = true;
        _settingsWindow?.Close();
        Dispose();
        Application.Current.Shutdown();
    }
}
