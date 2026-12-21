using System.IO;
using System.Net.Http;
using System.Windows;
using DotNetLib.Core.Updating;
using DotNetLib.Tray;
using GameScout.App.Services;
using GameScout.App.Shell;
using GameScout.App.Theming;
using GameScout.App.ViewModels;
using GameScout.Core.Aggregation;
using GameScout.Core.Net;
using GameScout.Core.Settings;
using GameScout.Core.Updating;

namespace GameScout.App.Tests;

/// <summary>
/// Opens every window on a plain Application with the kit's and GameScout's resources, in light and
/// dark, so a missing resource, a bad binding path in a template or a broken XAML file fails here
/// instead of on the user's PC. The app's own App class is never created: that would start the app.
/// </summary>
[Collection(WpfApplicationCollectionDefinition.Name)]
public sealed class WindowsLoadTests
{
    private static readonly Uri Primitives = new("pack://application:,,,/GameScout;component/Themes/Primitives.xaml");

    [Fact]
    public void EveryWindow_OpensInLightAndDark()
    {
        string folder = Path.Combine(Path.GetTempPath(), $"GameScout-app-tests-{Guid.NewGuid():N}");
        try
        {
            List<string> failures = WpfThreadRunner.Run(() => OpenEverything(folder));
            Assert.Empty(failures);
        }
        finally
        {
            if (Directory.Exists(folder))
                Directory.Delete(folder, recursive: true);
        }
    }

    private static List<string> OpenEverything(string folder)
    {
        var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        app.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = Primitives });
        TrayResources.Merge(app.Resources);
        using var theme = new ThemeService(app.Resources);

        var settings = new SettingsService(new JsonGameScoutSettingsStore(Path.Combine(folder, "settings.json")));
        settings.Update(s => s with { Watchlist = ["Hollow Knight"] });
        using var http = new HttpClient();
        var updates = new UpdateService(new GitHubReleaseSource(http, "lukr-99", "GameScout", GameScoutReleases.IsInstallerAsset), "0.4.0", http);
        var coordinator = new UpdateCoordinator(
            updates,
            new UpdateInstaller(updates, new HttpTextClient(http), new NoInstallerLauncher(), Path.Combine(folder, "updates")),
            TimeProvider.System,
            isDevBuild: false);

        var free = new FreeGamesViewModel(new GiveawayAggregator([]), settings);
        var deals = new DealsViewModel(new DealAggregator([new EmptyDealSource()]), settings);

        List<string> failures = [];
        foreach (string mode in new[] { GameScoutSettings.ThemeLight, GameScoutSettings.ThemeDark })
        {
            theme.Apply(mode);
            if (app.TryFindResource("Watch") is null)
                failures.Add($"{mode}: the extra tokens were not merged");

            Open(failures, mode, "main", () => new MainWindow(new MainWindowViewModel(free, deals)), theme);
            Open(failures, mode, "settings", () => new SettingsWindow(new SettingsViewModel(settings, new StartupRegistration(), coordinator)), theme);
            Open(failures, mode, "about", () => new AboutWindow(), theme);

            try
            {
                System.Windows.Controls.ContextMenu menu = TrayMenu.Build(
                    new TrayMenuState("1 free game to grab", "★ 1 from your watchlist", "Install update 0.5.0"),
                    new TrayMenuActions(() => { }, () => { }, () => { }, () => { }, () => { }, () => { }, () => { }));
                if (menu.Items.Count < 8)
                    failures.Add($"{mode}: tray menu has {menu.Items.Count} items");
            }
            catch (Exception ex)
            {
                failures.Add($"{mode}: tray menu: {ex.Message}");
            }
        }

        return failures;
    }

    private static void Open(List<string> failures, string mode, string name, Func<Window> create, ThemeService theme)
    {
        Window? window = null;
        try
        {
            window = create();
            theme.Track(window);
            window.Left = -10000;
            window.Top = -10000;
            window.ShowInTaskbar = false;
            if (window is MainWindow main)
                main.AllowClose = true;
            window.Show();
            window.UpdateLayout();
        }
        catch (Exception ex)
        {
            failures.Add($"{mode}: {name}: {ex.GetType().Name}: {ex.Message}");
        }
        finally
        {
            window?.Close();
        }
    }
}
