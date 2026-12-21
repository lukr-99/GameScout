# GameScout

GameScout is a small Windows tray app. It checks PC game stores and shows two lists: games you can
keep for free right now, and popular games on sale. It shows a short summary when it starts, so you
can see what is worth grabbing without opening a store.

## Status

- Version 0.4.0 in development on this branch; 0.3.0 is the latest release. See the
  [releases](https://github.com/lukr-99/GameScout/releases).
- Built on dotnetlib 0.4.1 (`DotNetLib.Tray`, `DotNetLib.Core`) and the current CodePrint baseline.
- The solution builds with 0 warnings. `tests/GameScout.Core.Tests` (108 tests) passes; the
  Windows-only `tests/GameScout.App.Tests` runs in CI on Windows.
- Not yet checked on a real display: the new tray kit UI and settings page. See
  [HANDOFF.md](HANDOFF.md).

## Features

- **Free now tab:** paid games that are free to keep right now, including store sales at 100% off,
  plus upcoming free games.
- **On sale tab:** popular discounted games with cover art, the sale price, the normal price, and
  the discount. Nothing priced at $0 shows here.
- **Store filter:** turn stores on or off in Settings > Stores (or the Stores button). Both tabs
  follow at once.
- **Key giveaways:** keys handed out by other sites (for example Alienware Arena keys for Steam) are
  hidden by default, because the game still costs money in the store. Turn them on in Settings and
  they show with a "key from another site" tag.
- **Watchlist:** add game names in Settings. When a matching game is free or on sale, it gets a
  Watchlist tag, moves to the top, and the tray shows a notification. The app scans again every
  4 hours while it runs.
- **Updates that install:** the app checks GitHub Releases on start. Install update (tray menu or
  Settings > Updates) downloads the installer, checks its SHA-256, runs it and restarts GameScout.
- **Settings page:** one scrolling page with no Save button: Appearance, Stores, Free games,
  Watchlist, Region, Startup, Your data, Updates, About. Changes apply at once.
- **Tray app:** one instance per user; a second launch opens the running one. Closing the window
  hides it to the tray.
- **Themes:** System, Light and Dark, including the Windows 11 title bar, with no restart.
- **Run at Windows startup:** a per-user toggle. It needs no admin rights.
- Click a game to open its store or claim page in your browser.

## Requirements

- Windows 11. The app uses Windows 11 title bar theming. It still runs on older Windows, but the
  title bar will not match the theme.
- The .NET 10 SDK, to build from source. `global.json` pins SDK 10.0.102 and allows newer feature
  bands.
- An internet connection. The app reads public data and needs no API key.

## Quick start

From the repository root:

```powershell
dotnet build GameScout.slnx -c Release
dotnet run --project src/GameScout.App
```

Restore needs a token for dotnetlib's private package feed: see [CONTRIBUTING.md](CONTRIBUTING.md).

To start hidden in the tray, the way the startup entry does, add `--tray`. To use a scratch settings
file instead of your real one, add `--settings <path>`:

```powershell
dotnet run --project src/GameScout.App -- --tray
```

## Build and test

Run these from the repository root. Warnings are errors in this repository.

```powershell
dotnet build GameScout.slnx -c Release
dotnet test GameScout.slnx -c Release
```

## Data sources

The app reads three public sources. None needs an API key.

| Source | Used for |
| --- | --- |
| Epic Games Store promotions feed | Epic's weekly free games. This is the main source for Epic. |
| GamerPower giveaways API | Paid games given away free on other stores, and key giveaways. Epic is left out to avoid duplicates. |
| CheapShark deals API | Discounted games with images and prices, and games any store sells for $0. |

The app sends a descriptive `User-Agent` header, which CheapShark asks for.

## Architecture

`src/GameScout.Core` holds the models, sources, filtering, watchlist, settings and the update flow,
with no WPF dependency. `src/GameScout.App` holds the WPF UI on `DotNetLib.Tray`, the tray shell and
the composition root. `tests/GameScout.Core.Tests` has the unit tests (no network);
`tests/GameScout.App.Tests` opens the windows on Windows.

See [ARCHITECTURE.md](ARCHITECTURE.md), [STRUCTURE.md](STRUCTURE.md) and [RULES.md](RULES.md).

## Data safety

- The app only reads the public sources above. Clicking a game opens its page in your browser.
- Settings are saved under `%LOCALAPPDATA%\GameScout\`. The log is `scout.log` in the same folder,
  and update downloads go to `updates\` there. Updating or reinstalling keeps the settings.
- Startup registration writes to the current user's registry hive (`HKCU`) only.

## Delivery

Pushing a tag such as `v0.4.0` starts the release workflow in `.github/workflows/release.yml`. It runs
the tests, publishes a self-contained Windows build, builds the Inno Setup installer and its
`.sha256`, and creates a GitHub Release with both attached. The steps are in
[docs/RELEASING.md](docs/RELEASING.md). Versions 0.2.0 and 0.3.0 cannot install updates themselves,
so install 0.4.0 once by hand.

## License

[PolyForm Noncommercial License 1.0.0](LICENSE.md): free to use, change and share for any
noncommercial purpose. Required Notice: Copyright 2026 Lukáš Krejčí.
