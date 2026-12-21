using GameScout.Core.Games;
using GameScout.Core.Sources.CheapShark;
using GameScout.Core.Tests.TestSupport;

namespace GameScout.Core.Tests.Sources;

public sealed class CheapSharkFreeGamesSourceTests
{
    [Fact]
    public void Parse_Sample_KeepsOnlyPaidGamesSoldForZero()
    {
        IReadOnlyList<FreeGame> games = CheapSharkFreeGamesSource.Parse(Samples.CheapSharkFree());

        Assert.Equal(["Graveyard Keeper", "Courier of the Dead"], games.Select(g => g.Title));
    }

    [Fact]
    public void Parse_Sample_MapsAsCurrentlyFreeWithWorth()
    {
        IReadOnlyList<FreeGame> games = CheapSharkFreeGamesSource.Parse(Samples.CheapSharkFree());

        FreeGame courier = games.Single(g => g.Title == "Courier of the Dead");
        Assert.Equal(GameStore.Epic, courier.Store);
        Assert.Equal(GiveawayKind.CurrentlyFree, courier.Kind);
        Assert.Equal(6.99m, courier.WorthAmount);
        Assert.Equal("$6.99", courier.NormalPrice);
        Assert.StartsWith("https://www.cheapshark.com/redirect?dealID=", courier.Url, StringComparison.Ordinal);
    }

    [Fact]
    public void Parse_EmptyArray_ReturnsEmpty()
        => Assert.Empty(CheapSharkFreeGamesSource.Parse("[]"));
}
