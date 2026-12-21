# TODO

Actionable next slices. Check off as delivered.

## Do first (needs Windows)
- [ ] Add the `DOTNETLIB_PACKAGES_TOKEN` repository secret (classic PAT, `read:packages`) if it is
      missing; CI and the release workflow cannot restore `DotNetLib.*` without it.
- [ ] **Visual check:** main window (both tabs, Watchlist and key tags, Stores button), settings page
      (all 9 sections, jump list, store switches, watchlist add/remove), tray menu, light and dark,
      and the title bar re-tint when the theme changes.
- [ ] Release `v0.4.0`, install it by hand over 0.3.0 (0.2/0.3 cannot self-update), then publish a
      `v0.4.1` and confirm Install update downloads, verifies, installs and restarts the app.
- [ ] Verify Run at startup, `--tray`, a second launch opening the running window, and Exit.

## Near term
- [ ] Decide the license (CodePrint default: PolyForm Noncommercial 1.0.0) and update the About page.
- [ ] Steam wishlist import: read a public profile's wishlist (app ids) and add the names to the
      watchlist.
- [ ] Cover image cache and placeholders; friendlier offline state in the UI.
- [ ] Report the "key giveaway looks like a store giveaway" and "WPF window title bar does not
      re-tint after a theme switch" lessons to CodePrint through GoalMaker if they recur elsewhere.

## Later / optional
- [ ] Add a direct Steam specials source (less reliance on CheapShark/GamerPower).
- [ ] Price-drop threshold per watched game (notify only below a price).

## Done
- [x] Live data pipeline, min-worth filter, update check, installer and release automation.
- [x] 2026-12-21: updates install themselves, $0 deals under Free now, key giveaways marked, store
      filter, watchlist with notifications, settings page on DotNetLib.Tray, periodic re-scan.
