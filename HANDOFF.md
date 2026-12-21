# HANDOFF: GameScout

Snapshot for resuming this project on a different machine. Updated 2026-12-21 (session 6).

## Why this file exists
The machine this was built on had hardware trouble (graphics died mid-session). Everything is pushed
to a **private GitHub repo** (`lukr-99/GameScout`) so you can `git clone` on another device and keep
going with zero context loss.

## What GameScout is
A small **WPF + C# (.NET 10) Windows tray app** on dotnetlib's `DotNetLib.Tray` kit, with two tabs:
- **Free now**: paid games free to keep (Epic weekly, store sales at 100% off, GamerPower giveaways),
  plus upcoming ones. Third-party key giveaways are hidden unless turned on.
- **On sale**: popular discounted games with cover art and prices. Never $0 rows.

Store filter, a watchlist that notifies when a watched game is free or on sale (re-scan every
4 hours), a one-page settings screen (no Save button), System/Light/Dark themes, single instance,
and self-update that downloads, verifies, installs and restarts.

## Current status
- `dotnet build GameScout.slnx -c Release`: **0 warnings, 0 errors**.
- `GameScout.Core.Tests`: **108/108** (Linux). `GameScout.App.Tests` (window load + contrast) runs
  only on Windows and was **not run** in session 6.
- Live headless scan (session 6): Epic 100%-off games land in Free now, Dwarven Realms is a key
  giveaway (hidden), On sale has no $0 rows.
- **Not yet seen on a real display**: the new tray kit UI, settings page and tray menu.
- Restore needs `DOTNETLIB_PACKAGES_TOKEN` (CI) or a user NuGet credential for the `dotnetlib` source.
- Version 0.4.0, not tagged. 0.2.0/0.3.0 cannot self-update: install 0.4.0 once by hand.

## How to resume (new machine)
1. Install the **.NET 10 SDK** (`10.0.102`, per `global.json`). Windows only (WPF + WinForms tray;
   Win11 recommended for the themed title bar).
2. `git clone https://github.com/lukr-99/GameScout.git && cd GameScout`
3. Give NuGet the dotnetlib feed token once (see `CONTRIBUTING.md`), then
   `dotnet build GameScout.slnx -c Release` and `dotnet test GameScout.slnx -c Release`
4. Run: `dotnet run --project src/GameScout.App` (add `-- --tray` to start hidden in the tray, or
   `-- --settings <path>` for a scratch settings file).

## First thing to do on the new machine: visual check
- Both tabs populate; cover images load; Watchlist and "key from another site" tags look right.
- Settings: 9 sections with the jump list, store switches filter both tabs at once, watchlist add and
  remove, theme System/Light/Dark re-tints the title bar.
- Tray: left click opens the window, menu items work, a second launch opens the running window.
- Update: after tagging, Install update downloads, verifies, installs and restarts.

See `ARCHITECTURE.md` for the module map and data flow, `docs/RELEASING.md` for releases and the
update chain, `docs/pitfalls.md` for known traps, and `TODO.md` for the next slices.

## Verification baseline (before committing)
```bash
dotnet build GameScout.slnx -c Release
dotnet test  GameScout.slnx -c Release
```
