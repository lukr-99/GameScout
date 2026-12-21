# GameScout architecture

## Context

GameScout is a Windows tray app for one person: it reads public store feeds, shows which paid games
are free to keep and which are on sale, and tells the user when a game on their watchlist shows up.
It owns no data except its settings and a log. The stores are the source of truth for prices.

## Modules and dependencies

```text
GameScout.App (net10.0-windows, WPF)  --->  GameScout.Core (net10.0, no UI)
      |                                          |
      v                                          v
DotNetLib.Tray (tray, theme, dialogs,      DotNetLib.Core (MVVM helpers,
 settings page kit)                          GitHub release discovery, UpdateService)
```

| Module | Responsibility |
|---|---|
| `Core/Sources` | One adapter per feed (`IGiveawaySource`, `IDealSource`) with a pure `static Parse`. |
| `Core/Aggregation` | Runs the sources in parallel, records failures per source, dedupes. |
| `Core/Filtering` | `OfferFilter`: hidden stores, key giveaways, minimum worth. Applied after a scan. |
| `Core/Watching` | `WatchlistMatcher` (whole-word title match) and `WatchAlerts` (notify once per run). |
| `Core/Settings` | The settings model (format 2) and its atomic JSON store. |
| `Core/Updating` | `UpdateInstaller` (verified download and launch) and `UpdateCoordinator` (state for the UI). |
| `Core/Hosting` | Command line (`StartupOptions`) and tray texts (`ScoutSummary`). |
| `App/Composition/AppServices` | The only composition root. |
| `App/Shell/AppShell` | Tray icon and menu, windows, notifications, re-scan timer, update hand-off, exit. |
| `App/Theming` | `ThemeService` over the kit's `TrayThemeApplier`, GameScout's palettes and extra tokens. |
| `App/ViewModels`, `Views`, windows | MVVM UI. Code-behind only wires views. |

## Data flow

1. On start, and every 4 hours while it runs, both tabs scan. Each scan keeps the whole report.
2. `OfferFilter` and `WatchlistMatcher` turn the report into what the tabs show. A settings change
   re-runs only this step, so filters apply at once. A region change scans the free tab again.
3. After each change of what is shown, `WatchAlerts` hands new watchlist matches to the shell, which
   shows one tray notification. Otherwise, with the window hidden, the shell shows the free summary.
4. Settings save on every change (no Save button) through `SettingsService`, which raises `Changed`.

## Delivery

Tag `vX.Y.Z` runs `.github/workflows/release.yml`: tests, a self-contained win-x64 publish, the Inno
Setup installer and its `.sha256`, attached to a GitHub Release. In the app, dotnetlib's
`UpdateService` finds a newer release; `UpdateInstaller` downloads it over HTTPS to
`%LOCALAPPDATA%\GameScout\updates`, checks the SHA-256, starts it with `/SILENT` and the app exits.
Setup starts the app again. Without a checksum nothing is installed and the release page opens.
Details: [docs/RELEASING.md](docs/RELEASING.md).

## Data and backup

| Data | Owner | Format | Backup and migration |
|---|---|---|---|
| `settings.json` | `JsonGameScoutSettingsStore` | JSON, `schemaVersion` 2 | Small and re-creatable by hand. Older files load with defaults for new fields; a bad field falls back alone. |
| `scout.log` | `ScanLog` | Text lines | Diagnostic only. |
| `updates\` | `UpdateInstaller` | Downloaded installer | Emptied before each download. |

The installer never touches `%LOCALAPPDATA%\GameScout`, so an update or reinstall keeps settings.

## Known constraints

- `DotNetLib.*` packages come from dotnetlib's private GitHub Packages feed, so restore needs a
  `read:packages` token (`DOTNETLIB_PACKAGES_TOKEN` in CI).
- Versions 0.2.0 and 0.3.0 can only open the installer link in the browser; they need one manual
  install of 0.4.0.
- GamerPower has no field that says "key from another site"; `GamerPowerSource` reads it from the
  words "key" or "keys" in the title or description.
