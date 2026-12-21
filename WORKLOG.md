# WORKLOG

## 2026-12-21 - Session 6: updates that install, store filter, watchlist, dotnetlib tray kit
- **Update fix:** 0.2/0.3 "Download update" only opened the installer link in the browser. Now
  dotnetlib's `UpdateService` finds the release, `UpdateInstaller` downloads it to
  `%LOCALAPPDATA%\GameScout\updates`, checks the release's `.sha256`, runs Setup with `/SILENT` and
  the app exits; Setup restarts it (`[Run]` with `Check: WizardSilent`). The uninstaller now stops a
  running GameScout. The release workflow publishes the `.sha256`.
- **$0 deals:** `CheapSharkFreeGamesSource` lists store sales at 100% off under Free now;
  `DealAggregator` leaves them out of On sale. Live: Epic's Graveyard Keeper, Courier of the Dead,
  Bunnyhop and others moved.
- **Key giveaways:** `FreeGame.Channel`; GamerPower entries that talk about keys are
  `KeyGiveaway` (Dwarven Realms, Alienware Arena). Hidden by default, tagged when shown. Store is now
  read from the title's "(Store)" part only (fixes "My Darkest Witch" as itch.io).
- **Filters and settings format 2:** `OfferFilter` (stores, key giveaways, minimum worth) runs after a
  scan, so changes show at once. Settings gain `schemaVersion`, System theme, `hiddenStores`,
  `includeKeyGiveaways`, `checkForUpdates`, `watchlist`; a bad field falls back alone.
- **Watchlist:** `WatchlistMatcher` (whole words, ignores case, accents, apostrophes, trademark
  signs), tags and sorts matches first, one tray notification per new match per run, re-scan every
  4 hours.
- **dotnetlib 0.4.1 + CodePrint:** `DotNetLib.Tray` for tray icon, menu, theme, dialogs, single
  instance and the settings page; `DotNetLib.Core` for MVVM and release discovery (local copies
  removed). New `ARCHITECTURE.md`, `CONTRIBUTING.md`, `docs/pitfalls.md`, one type per file;
  CodePrint's `validate_repository.py` passes. `nuget.config` + `DOTNETLIB_PACKAGES_TOKEN` in CI.
- **Tests:** Core 108/108 on Linux. New `GameScout.App.Tests` (Windows only): every window opens in
  light and dark on a plain Application, and the palettes meet WCAG AA. Not run here (no Windows).
- Build: 0 warnings, 0 errors. Version 0.4.0 (not tagged). Windows CI green (Core 108, App 5).
- **License:** PolyForm Noncommercial 1.0.0 (`LICENSE.md`, owner's choice), shown on the About
  page (not in the installer yet). Fixed the author name in the assembly metadata and the installer.

## 2026-08-29 — Session 5: local install repair + persisted settings
- Installed the verified `v0.1.0` release locally and diagnosed Windows failing to admit newly
  created Start Menu shortcuts into its cached app list. Added a root Desktop/Start shortcut and
  per-user App Paths registration locally; Windows Search indexed the Desktop shortcut and the app
  launched responsive. Updated the Inno script so future installs create a root Start Menu shortcut
  with `GameScout.App` identity plus App Paths registration.
- Added a themed **Settings** window for Epic locale, country, and minimum giveaway worth. Settings
  are validated, atomically stored in `%LOCALAPPDATA%\GameScout\settings.json`, and loaded before
  Core services are built; changes apply on next app launch.
- Added six deterministic settings validation/persistence tests and bumped the development version
  to `0.2.0`.
- Verified the `v0.1.0` Windows CI release and installer asset. Confirmed the private repository's
  anonymous `releases/latest` endpoint returns 404, so update discovery/silent downloads remain
  deferred until a public distribution endpoint or explicit authentication design is chosen.

## 2026-08-29 — Session 4: min-worth filter, update checker, installer/release scaffolding
- **Min-worth filter:** `FreeGame` gained numeric `WorthAmount` (Epic from cents, GamerPower from
  parsed worth); `GiveawayAggregator` drops offers below `GameScoutOptions.MinimumWorth` (default
  $2.99, unknown-price kept). Live run trimmed free 17 → 13 (sub-$2.99 itch freebies gone).
- **In-app update checker:** new `Core/Updating` — `IReleaseSource`/`GitHubReleaseSource` (parses the
  GitHub latest-release API, picks the installer asset), `ReleaseVersion` (tag → Version), and
  `UpdateChecker` (compares to the running assembly version). App checks on launch and, when newer,
  shows a tray balloon + "Download update" menu item. Also added an "Open log folder" tray item.
- **Installer + release automation (scaffolding):** `installer/GameScout.iss` (Inno Setup, per-user),
  `.github/workflows/release.yml` (tag `v*` → test, publish self-contained win-x64, build installer,
  create GitHub Release with the asset), and `docs/RELEASING.md`. This closes the loop: a tagged
  release becomes the asset the update checker points at.
- Tests: +11 (min-worth, worth parsing, GitHub release parse, version parse, update-checker paths).
  Build 0/0, tests **39/39**. Verified live/headless.

## 2026-08-29 — Session 3: rebrand to GameScout, DI, deals tab, more sources, theming
- **Renamed** FreeGameScout -> GameScout (solution/projects/namespaces/assembly/registry/log/repo);
  domain types like `FreeGame` unchanged. GitHub repo renamed to `lukr-99/GameScout`.
- **Proper app icon:** generated a multi-size `.ico` (magnifying-glass "scout" over the accent
  gradient with a play mark); wired as exe, window, and tray icon.
- **Dependency Injection:** added `Microsoft.Extensions.DependencyInjection`; Core exposes
  `AddGameScoutCore` (registers sources, aggregators, `TimeProvider`, options). App builds the
  `ServiceProvider` and ctor-injects view-models + `MainWindow`.
- **Two tabs (MVVM):** `ScannerViewModel` base + `FreeGamesViewModel` / `DealsViewModel` /
  `MainWindowViewModel` shell; `FreeGamesView` / `DealsView` user controls. One class per file.
- **On-sale tab:** new `CheapSharkSource` (prices, discount %, cover images, store mapping) +
  `DealAggregator` (dedupe by title, deepest discount first, capped). `GameDeal` / `DealReport` model.
- **More free-game sites:** broadened `GamerPowerSource` to all platforms (GOG, Prime, itch.io, …),
  added images, and it now skips Epic (the direct Epic source is authoritative). `FreeGame` gained
  `ImageUrl`; Epic parses `keyImages`; extended `GameStore` enum + display names.
- **Images on cards** via an async `ImageUrlToSourceConverter`.
- **Themed native chrome:** `WindowChromeThemer` tints the Win11 title bar/border/text to the theme
  via DWM attributes, re-applied on theme toggle.
- **Live end-to-end verification (headless):** DI graph resolves; free scan = 17 free + 1 upcoming
  across Epic/Steam/itch/others, deals scan = 32 on sale. Build 0/0, tests **28/28**.

## 2026-08-29 — Session 2: locale config, scan logging, live smoke test
- **Live end-to-end smoke test (headless):** ran the app in `--tray` mode against the real Epic +
  GamerPower APIs. Result logged: "3 free, 1 upcoming | Breathedge (Epic), Rival Stars (Epic),
  Dwarven Realms (Steam)", no errors. Confirms composition root, HttpClient, both sources, and the
  aggregator all work on real hardware. WPF pixel rendering remains the only unverified piece
  (can't capture the window headless).
- **Epic locale/country now configurable:** `EpicFreeGamesSource(http, locale, country, endpointOverride?)`
  + public `BuildEndpoint(locale, country)`; store links are localized. `Parse(json, locale)` overload.
  Added 2 tests (endpoint build, localized URL). App still uses en-US/US defaults.
- **Scan logging:** new `App/Services/ScanLog.cs` writes best-effort lines to
  `%LOCALAPPDATA%\GameScout\scout.log` on startup and after every scan, so a first run on a new
  machine is diagnosable without watching the UI.
- Build: 0/0. Tests: **15/15** passing.

## 2026-08-29 — Initial build
- Established repo scaffolding mirroring `dotnetlib` conventions: `global.json` (SDK 10.0.102),
  root + tests `Directory.Build.props` (nullable, implicit usings, warnings-as-errors,
  latest-recommended analysis), `.slnx` solution, `.gitignore`.
- **Core (net10.0, platform-neutral):**
  - MVVM base (`ObservableObject`, `RelayCommand`).
  - Domain model: `FreeGame`, `GameStore`, `GiveawayKind`, `FreeGameReport`.
  - Abstractions: `IGiveawaySource`, `IHttpTextClient`; `HttpTextClient` transport.
  - `EpicFreeGamesSource` — parses the live Epic promotions feed; free = promo
    `discountPercentage == 0`; handles current + upcoming; filters F2P; builds store URLs from slugs.
  - `GamerPowerSource` — Steam giveaways of normally-paid games; filters out `N/A`/$0 worth; cleans
    titles; parses end dates.
  - `FreeGameAggregator` — parallel fan-out, per-source error capture, de-dupe, relevance filter,
    display ordering; injectable `TimeProvider`.
- **App (net10.0-windows, WPF + WinForms tray):**
  - Hand-wired composition root in `App.xaml.cs`; owns `HttpClient` + `NotifyIcon`; first scan on
    launch; tray balloon when window hidden; `--tray` starts hidden.
  - `MainWindowViewModel` with refresh / open-in-browser / run-at-startup / theme-toggle.
  - `ThemeManager` (runtime light/dark swap), `StartupRegistration` (HKCU Run key).
  - Semantic light/dark theme dictionaries + primitives; clickable game-card template; converters.
- **Tests:** 13 xUnit tests (Epic parse, GamerPower parse, aggregator merge/dedupe/order/expire),
  deterministic via `FakeTimeProvider` and trimmed real-payload fixtures. All green.
- Verified against **live** Epic and GamerPower endpoints while building the parsers.
- Build: 0 warnings / 0 errors. Tests: 13/13.
- Dev machine hardware began failing — created `HANDOFF.md` and pushed to a private GitHub repo so
  work can continue on another device. **Manual interactive smoke test still pending.**

## About page
- Added `AboutWindow` (footer button): hero with build version, author card with Instagram, GitHub and
  Issues links, credits and licences. Text and links live in `Core/About/AboutInfo`, covered by
  `AboutInfoTests`. Fade-in is skipped when Windows animations are off.
- Not yet eyeballed on a real display. The repo has no licence file, and the page says so.
