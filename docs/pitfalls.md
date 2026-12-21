# Pitfalls

Mistakes this repository has already made, kept short so they are not made twice. When something
fails in a way you did not expect, search here for the error text before debugging it.

Add an entry in the same commit as the fix when a bug took longer to find than to fix, came back, or
came from a tool or platform trap. Put new entries at the top, in this shape:

```markdown
## What goes wrong, in a few words

- Symptom: the exact error text, or what you see
- Cause: why it happens
- Fix: what to do about it
- Closed off by: the test, check, or tool that now catches it, or "not yet"
- Seen: date and where (milestone, PR, or commit)
```

A pitfall that could hit another repository is also reported to CodePrint. CodePrint's
`docs/pitfalls/README.md` explains how.

## A store name inside a game title picks the wrong store

- Symptom: "My Darkest Witch (IndieGala)" showed as an itch.io game.
- Cause: store detection searched the whole title, and "Witch" contains "itch".
- Fix: read the store only from the platforms list and the title's last "(...)" part; match itch.io
  as "itch.io" or "itchio".
- Closed off by: `GamerPowerAllPlatformsTests.Parse_StoreNameInsideGameName_IsNotMistakenForTheStore`.
- Seen: 2026-12-21, found by a live scan while fixing the key giveaway listing.

## A key giveaway from another site looks like a free store game

- Symptom: "Dwarven Realms" showed as free on Steam, but Steam sold it for about 3 EUR.
- Cause: GamerPower lists "Dwarven Realms (Steam) Key Giveaway" (Alienware Arena keys that need
  reward points) under the Steam platform, with no field that says the key comes from another site.
- Fix: `GamerPowerSource` marks entries whose title or description mentions "key" or "keys" as
  `ClaimChannel.KeyGiveaway`; they are hidden unless the user turns them on, and tagged when shown.
- Closed off by: `GamerPowerAllPlatformsTests.Parse_SteamKeyFromAnotherSite_IsMarkedKeyGiveaway`.
- Seen: 2026-12-21, reported by the owner on 0.3.0.

## A 100% discount shows up "on sale" for $0.00

- Symptom: Epic games at 100% off appeared in On sale with a price of $0.00.
- Cause: CheapShark lists store-wide free promotions as deals with `salePrice` 0.00, and Epic runs
  many of these outside its weekly giveaway feed.
- Fix: `DealAggregator` drops deals where `GameDeal.IsFree`; `CheapSharkFreeGamesSource` lists them
  under Free now.
- Closed off by: `DealAggregatorTests.ScanAsync_ZeroPriceDeal_IsLeftOutOfOnSale` and
  `CheapSharkFreeGamesSourceTests`.
- Seen: 2026-12-21, reported by the owner on 0.3.0.

## "Download update" only downloads

- Symptom: the app found a new version, the installer downloaded, and nothing happened.
- Cause: the tray item opened the installer link in the browser; nothing ever ran it.
- Fix: `UpdateInstaller` downloads, checks the `.sha256` and starts Setup with `/SILENT`, then the
  app exits and Setup starts it again. 0.2.0 and 0.3.0 still need one manual install of 0.4.0.
- Closed off by: `UpdateInstallerTests` and `UpdateCoordinatorTests`.
- Seen: 2026-12-21, reported by the owner on 0.2.0.
