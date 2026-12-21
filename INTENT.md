# INTENT

## Current intent
GameScout: a small WPF (.NET 10) Windows tray app on dotnetlib's tray kit that reports paid games
that are free to keep ("Free now") and popular games on sale ("On sale"), filtered to the stores the
user cares about, and notifies when a game on the user's watchlist is free or on sale. It updates
itself from GitHub Releases. Built to the CodePrint baseline: DI + MVVM, platform-neutral tested Core,
one type per file.

## Where things stand (2026-12-21, session 6)
- Fixed: updates now install (verified download, silent Setup, restart) instead of only downloading.
- Fixed: $0 store deals (Epic 100% off) show under Free now, never under On sale.
- Fixed: third-party key giveaways (Dwarven Realms via Alienware Arena) no longer pass as free store
  games; hidden by default, tagged when shown.
- New: store filter, watchlist with notifications and a 4-hour re-scan, settings page on the
  DotNetLib.Tray kit, System theme, single instance, `--settings <path>`.
- Core tests 108/108 on Linux; App window tests run only on Windows CI. Version is 0.4.0 (not
  tagged yet).

## Next steps
1. Add the `DOTNETLIB_PACKAGES_TOKEN` secret if missing, merge, and check CI on Windows.
2. Visual check on Windows: main window, settings page, tray menu, light and dark.
3. Tag v0.4.0, install it by hand once over 0.3.0, then confirm 0.4.x updates itself.
4. Decide the license (CodePrint default is PolyForm Noncommercial 1.0.0).
5. Optional: import a public Steam wishlist into the watchlist.
