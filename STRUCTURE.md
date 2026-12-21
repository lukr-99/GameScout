# STRUCTURE

Repository layout and dependency intent.

```text
GameScout/
|- .github/workflows/            (ci.yml, release.yml; both need DOTNETLIB_PACKAGES_TOKEN)
|- .kiln/workflows/ci.yml        (local Linux CI)
|- installer/GameScout.iss       (Inno Setup: silent-update relaunch, uninstall stops the app)
|- docs/                         (RELEASING.md, pitfalls.md)
|- nuget.config                  (nuget.org + dotnetlib's GitHub Packages feed for DotNetLib.*)
|- src/
|  |- GameScout.Core/                     (net10.0, platform-neutral, no WPF)
|  |  |- Abstractions/                    (IGiveawaySource, IDealSource, IHttpTextClient)
|  |  |- About/                           (AboutInfo: author, links, credits)
|  |  |- Aggregation/                     (GiveawayAggregator, DealAggregator: leaves $0 deals out)
|  |  |- DependencyInjection/             (GameScoutOptions: live region; AddGameScoutCore, AddGameScoutUpdates)
|  |  |- Filtering/                       (OfferFilter, StoreCatalog, StoreOption)
|  |  |- Games/                           (FreeGame, GameDeal, ClaimChannel, reports, GameStore(+names))
|  |  |- Hosting/                         (StartupOptions: --tray, --settings; ScoutSummary: tray texts)
|  |  |- Net/HttpTextClient.cs
|  |  |- Settings/                        (GameScoutSettings format 2, atomic JSON store)
|  |  |- Sources/
|  |  |  |- Epic/                         (weekly free games; region read at each scan)
|  |  |  |- GamerPower/                   (giveaways; marks key giveaways; skips Epic)
|  |  |  |- CheapShark/                   (deals; CheapSharkFreeGamesSource for $0 deals)
|  |  |- Updating/                        (UpdateInstaller, UpdateCoordinator, Sha256Checksum,
|  |  |                                    GameScoutReleases, IInstallerLauncher)
|  |  |- Watching/                        (WatchlistMatcher, WatchAlerts, WatchHit)
|  |- GameScout.App/                      (net10.0-windows, WPF on DotNetLib.Tray)
|     |- Assets/gamescout.ico
|     |- Composition/AppServices.cs       (the only composition root)
|     |- Converters/                      (one converter per file)
|     |- Services/                        (SettingsService, StartupRegistration, ScanLog, UrlOpener,
|     |                                    AppInfo, AppIconFile, ProcessInstallerLauncher)
|     |- Shell/                           (AppShell, TrayMenu, TrayMenuState, TrayMenuActions)
|     |- Theming/                         (ThemeService, GameScoutPalettes, WindowChromeThemer)
|     |- Themes/                          (Primitives.xaml, Extras.Light.xaml, Extras.Dark.xaml)
|     |- ViewModels/                      (ScannerViewModel, Free/Deals view-models and cards,
|     |                                    MainWindowViewModel, SettingsViewModel, StoreToggle)
|     |- Views/                           (FreeGamesView, DealsView)
|     |- App.xaml (+ .cs)                 (single instance, kit resources, starts the shell)
|     |- MainWindow, SettingsWindow, AboutWindow
|- tests/
|  |- GameScout.Core.Tests/              (net10.0, xUnit; Samples/ fixtures, TestSupport/ stubs)
|  |- GameScout.App.Tests/               (net10.0-windows: windows open in light and dark, contrast)
|- Directory.Build.props / global.json / GameScout.slnx
|- README / ARCHITECTURE / CONTRIBUTING / HANDOFF / RULES / AGENTS / STRUCTURE / INTENT / TODO / WORKLOG
```

## Dependency graph
```text
GameScout.App  ->  GameScout.Core, DotNetLib.Tray (WPF UI, H.NotifyIcon)
GameScout.Core ->  DotNetLib.Core, Microsoft.Extensions.DependencyInjection.Abstractions
GameScout.Core.Tests  ->  GameScout.Core
GameScout.App.Tests   ->  GameScout.App
```

`Core` stays free of any WPF/WinForms dependency. The app builds the `ServiceProvider`, registers
the `HttpClient` + `IHttpTextClient` the sources depend on, and the `IInstallerLauncher`.
