using GameScout.Core.Games;
using GameScout.Core.Sources.GamerPower;
using GameScout.Core.Tests.TestSupport;

namespace GameScout.Core.Tests.Sources;

public sealed class GamerPowerAllPlatformsTests
{
    [Fact]
    public void Parse_SkipsEpicAndFreeToPlay()
    {
        IReadOnlyList<FreeGame> games = GamerPowerSource.Parse(Samples.GamerPowerAll());

        // Steam, GOG and IndieGala kept; Epic (covered by the Epic source) and the N/A-worth F2P dropped.
        Assert.Equal(3, games.Count);
        Assert.DoesNotContain(games, g => g.Store == GameStore.Epic);
    }

    [Fact]
    public void Parse_MapsGogStoreAndImage()
    {
        IReadOnlyList<FreeGame> games = GamerPowerSource.Parse(Samples.GamerPowerAll());

        FreeGame gog = games.Single(g => g.Store == GameStore.Gog);
        Assert.Equal("GOG Classic Adventure", gog.Title);
        Assert.Equal("https://www.gamerpower.com/offers/1/gog.jpg", gog.ImageUrl);
    }

    [Fact]
    public void Parse_ParsesWorthAmount()
    {
        IReadOnlyList<FreeGame> games = GamerPowerSource.Parse(Samples.GamerPowerAll());

        FreeGame steam = games.Single(g => g.Store == GameStore.Steam);
        Assert.Equal(9.99m, steam.WorthAmount);
    }

    [Fact]
    public void Parse_UsesThumbnailBeforeFullImage()
    {
        IReadOnlyList<FreeGame> games = GamerPowerSource.Parse(Samples.GamerPowerAll());

        FreeGame steam = games.Single(g => g.Store == GameStore.Steam);
        Assert.Equal("https://www.gamerpower.com/offers/1/dwarven.jpg", steam.ImageUrl);
    }

    [Fact]
    public void Parse_SteamKeyFromAnotherSite_IsMarkedKeyGiveaway()
    {
        IReadOnlyList<FreeGame> games = GamerPowerSource.Parse(Samples.GamerPowerAll());

        FreeGame dwarven = games.Single(g => g.Title == "Dwarven Realms");
        Assert.Equal(ClaimChannel.KeyGiveaway, dwarven.Channel);
    }

    [Fact]
    public void Parse_StoreGiveaway_IsMarkedStore()
    {
        IReadOnlyList<FreeGame> games = GamerPowerSource.Parse(Samples.GamerPowerAll());

        FreeGame gog = games.Single(g => g.Store == GameStore.Gog);
        Assert.Equal(ClaimChannel.Store, gog.Channel);
    }

    [Fact]
    public void Parse_StoreOnlyInTitle_IsDetectedFromTitle()
    {
        IReadOnlyList<FreeGame> games = GamerPowerSource.Parse(Samples.GamerPowerAll());

        FreeGame gem = games.Single(g => g.Title == "Indie Gem");
        Assert.Equal(GameStore.IndieGala, gem.Store);
    }

    [Fact]
    public void Parse_StoreNameInsideGameName_IsNotMistakenForTheStore()
    {
        const string json = """
            [{ "title": "My Darkest Witch (IndieGala) Giveaway", "worth": "$4.99", "platforms": "PC, DRM-Free",
               "description": "Free on IndieGala.", "end_date": "N/A" }]
            """;

        FreeGame game = Assert.Single(GamerPowerSource.Parse(json));
        Assert.Equal(GameStore.IndieGala, game.Store);
    }
}
