using System.IO;
using System.Net.Http;
using System.Windows;
using DotNetLib.Core.Updating;
using GameScout.App.Services;
using GameScout.App.Shell;
using GameScout.App.Theming;
using GameScout.App.ViewModels;
using GameScout.Core.Abstractions;
using GameScout.Core.DependencyInjection;
using GameScout.Core.Hosting;
using GameScout.Core.Net;
using GameScout.Core.Settings;
using GameScout.Core.Updating;
using Microsoft.Extensions.DependencyInjection;

namespace GameScout.App.Composition;

/// <summary>The only composition root: builds the service graph the app runs on.</summary>
public static class AppServices
{
    private static readonly string UserAgent = $"GameScout/{AppInfo.NumericVersion} (+https://github.com/lukr-99/GameScout)";

    /// <summary>Builds the provider. Call once, on the UI thread, after the kit's resources are merged.</summary>
    /// <param name="application">The running application (its resources get the theme).</param>
    /// <param name="options">The parsed command line.</param>
    public static ServiceProvider Build(Application application, StartupOptions options)
    {
        ArgumentNullException.ThrowIfNull(application);
        ArgumentNullException.ThrowIfNull(options);

        var services = new ServiceCollection();

        string settingsPath = options.SettingsPath ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GameScout", "settings.json");
        string dataFolder = Path.GetDirectoryName(Path.GetFullPath(settingsPath))!;
        var settingsStore = new JsonGameScoutSettingsStore(settingsPath);
        var settings = new SettingsService(settingsStore);
        services.AddSingleton(settingsStore);
        services.AddSingleton(settings);

        services.AddSingleton(_ =>
        {
            var http = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };
            http.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent);
            return http;
        });
        services.AddSingleton<IHttpTextClient>(sp => new HttpTextClient(sp.GetRequiredService<HttpClient>()));
        services.AddGameScoutCore(core =>
        {
            core.Locale = settings.Current.Locale;
            core.Country = settings.Current.Country;
        });

        // Updates: a separate client with a timeout long enough for the installer download.
        var updateHttp = new HttpClient { Timeout = TimeSpan.FromMinutes(10) };
        updateHttp.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent);
        services.AddSingleton<IInstallerLauncher, ProcessInstallerLauncher>();
        services.AddGameScoutUpdates(AppInfo.NumericVersion, updateHttp, Path.Combine(dataFolder, "updates"));
        services.AddSingleton(sp => new UpdateCoordinator(
            sp.GetRequiredService<UpdateService>(),
            sp.GetRequiredService<UpdateInstaller>(),
            TimeProvider.System,
            AppInfo.IsPreRelease));

        services.AddSingleton(_ => new ThemeService(application.Resources));
        services.AddSingleton<StartupRegistration>();
        services.AddSingleton(_ => new ScanLog(Path.Combine(dataFolder, "scout.log")));

        services.AddSingleton<FreeGamesViewModel>();
        services.AddSingleton<DealsViewModel>();
        services.AddSingleton<MainWindowViewModel>();
        services.AddTransient<SettingsViewModel>();
        services.AddTransient<SettingsWindow>();
        services.AddTransient<AboutWindow>();
        services.AddSingleton<Func<SettingsWindow>>(sp => sp.GetRequiredService<SettingsWindow>);
        services.AddSingleton<Func<AboutWindow>>(sp => sp.GetRequiredService<AboutWindow>);
        services.AddSingleton<MainWindow>();
        services.AddSingleton<AppShell>();

        return services.BuildServiceProvider();
    }
}
