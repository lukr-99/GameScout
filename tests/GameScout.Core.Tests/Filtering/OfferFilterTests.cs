using GameScout.Core.Filtering;
using GameScout.Core.Games;
using GameScout.Core.Settings;

namespace GameScout.Core.Tests.Filtering;

public sealed class OfferFilterTests
{
    private static FreeGame Game(GameStore store, decimal? worth = 10m, ClaimChannel channel = ClaimChannel.Store) =>
        new("Game", store, GiveawayKind.CurrentlyFree, WorthAmount: worth, Channel: channel);

    [Fact]
    public void Allows_HiddenStore_LeavesGameOut()
    {
        var filter = new OfferFilter([GameStore.Itch], includeKeyGiveaways: true, minimumWorth: 0m);

        Assert.False(filter.Allows(Game(GameStore.Itch)));
        Assert.True(filter.Allows(Game(GameStore.Steam)));
    }

    [Fact]
    public void Allows_UnknownStore_FollowsOtherSwitch()
    {
        var filter = new OfferFilter([GameStore.Other], includeKeyGiveaways: true, minimumWorth: 0m);

        Assert.False(filter.Allows(Game(GameStore.Unknown)));
    }

    [Fact]
    public void Allows_KeyGiveaway_OnlyWhenIncluded()
    {
        FreeGame key = Game(GameStore.Steam, channel: ClaimChannel.KeyGiveaway);

        Assert.False(new OfferFilter([], includeKeyGiveaways: false, minimumWorth: 0m).Allows(key));
        Assert.True(new OfferFilter([], includeKeyGiveaways: true, minimumWorth: 0m).Allows(key));
    }

    [Fact]
    public void Allows_MinimumWorth_DropsCheapButKeepsUnknownAndDear()
    {
        var filter = new OfferFilter([], includeKeyGiveaways: true, minimumWorth: 3m);

        Assert.False(filter.Allows(Game(GameStore.Itch, worth: 0.99m)));
        Assert.True(filter.Allows(Game(GameStore.Epic, worth: 24.99m)));
        Assert.True(filter.Allows(Game(GameStore.Steam, worth: null)));
    }

    [Fact]
    public void Allows_Deal_UsesStoreOnly()
    {
        var filter = new OfferFilter([GameStore.Fanatical], includeKeyGiveaways: false, minimumWorth: 50m);

        Assert.False(filter.Allows(new GameDeal("A", GameStore.Fanatical, "$1", "$2", 50)));
        Assert.True(filter.Allows(new GameDeal("B", GameStore.Steam, "$1", "$2", 50)));
    }

    [Fact]
    public void From_Settings_ReadsHiddenStoresAndChoices()
    {
        GameScoutSettings settings = GameScoutSettings.Default with
        {
            HiddenStores = ["Gog"],
            IncludeKeyGiveaways = true,
        };

        OfferFilter filter = OfferFilter.From(settings);

        Assert.False(filter.ShowsStore(GameStore.Gog));
        Assert.True(filter.IncludeKeyGiveaways);
        Assert.Equal(settings.MinimumWorth, filter.MinimumWorth);
    }

    [Fact]
    public void StoreCatalog_CoversEveryStoreExceptUnknown()
    {
        IEnumerable<GameStore> expected = Enum.GetValues<GameStore>().Where(s => s != GameStore.Unknown);

        Assert.Equal(expected.Order(), StoreCatalog.Options.Select(o => o.Store).Order());
    }
}
