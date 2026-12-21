using GameScout.Core.Games;
using GameScout.Core.Settings;
using GameScout.Core.Watching;

namespace GameScout.Core.Tests.Watching;

public sealed class WatchlistTests
{
    [Theory]
    [InlineData("Hollow Knight", "Hollow Knight™", "Hollow Knight")]
    [InlineData("hollow knight", "Hollow Knight: Silksong", "hollow knight")]
    [InlineData("assassins creed", "Assassin's Creed® Unity", "assassins creed")]
    [InlineData("Pokemon", "Pokémon Legends", "Pokemon")]
    [InlineData("war", "Warframe", null)]
    [InlineData("Graveyard Keeper", "Courier of the Dead", null)]
    public void Match_UsesWholeWordsIgnoringCaseAndSigns(string watched, string title, string? expected)
        => Assert.Equal(expected, new WatchlistMatcher([watched]).Match(title));

    [Fact]
    public void Match_EmptyList_MatchesNothing()
        => Assert.Null(new WatchlistMatcher(["  ", ""]).Match("Anything"));

    [Fact]
    public void InFreeGames_FindsOnlyCurrentlyFreeMatches()
    {
        var matcher = new WatchlistMatcher(["Graveyard Keeper"]);
        FreeGame[] games =
        [
            new("Graveyard Keeper", GameStore.Epic, GiveawayKind.CurrentlyFree),
            new("Graveyard Keeper", GameStore.Steam, GiveawayKind.Upcoming),
            new("Other", GameStore.Epic, GiveawayKind.CurrentlyFree),
        ];

        WatchHit hit = Assert.Single(WatchAlerts.InFreeGames(matcher, games));
        Assert.True(hit.IsFree);
        Assert.Equal(GameStore.Epic, hit.Store);
    }

    [Fact]
    public void InDeals_DescribesSalePrice()
    {
        var matcher = new WatchlistMatcher(["Cyberpunk 2077"]);
        GameDeal[] deals = [new("Cyberpunk 2077", GameStore.Gog, "$29.99", "$59.99", 50)];

        WatchHit hit = Assert.Single(WatchAlerts.InDeals(matcher, deals));
        Assert.Equal("$29.99 (-50%)", hit.PriceText);
        Assert.False(hit.IsFree);
    }

    [Fact]
    public void TakeNew_ReturnsEachHitOnce()
    {
        var alerts = new WatchAlerts();
        var hit = new WatchHit("Graveyard Keeper", GameStore.Epic, "Graveyard Keeper", true, "Free");

        Assert.Single(alerts.TakeNew([hit]));
        Assert.Empty(alerts.TakeNew([hit with { WatchedName = "graveyard" }]));
        Assert.Single(alerts.TakeNew([hit with { IsFree = false, PriceText = "$1" }]));
    }

    [Fact]
    public void NormalizeWatchlist_TrimsAndDropsRepeats()
        => Assert.Equal(
            ["Hades", "Celeste"],
            GameScoutSettings.NormalizeWatchlist([" Hades ", "hades", "", null, "Celeste"]));
}
