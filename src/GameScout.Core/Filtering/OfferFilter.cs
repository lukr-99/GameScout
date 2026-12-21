using GameScout.Core.Games;
using GameScout.Core.Settings;

namespace GameScout.Core.Filtering;

/// <summary>
/// Decides which free games and deals the user sees: hidden stores, key giveaways from other sites,
/// and the minimum worth of a free game. Applied to a finished scan, so a change shows at once
/// without scanning again.
/// </summary>
public sealed class OfferFilter
{
    private readonly HashSet<GameStore> _hiddenStores;

    /// <summary>Initializes a filter.</summary>
    /// <param name="hiddenStores">Stores to leave out (see <see cref="StoreCatalog.OptionFor"/>).</param>
    /// <param name="includeKeyGiveaways">Whether key giveaways from other sites are kept.</param>
    /// <param name="minimumWorth">Free games whose known normal price is below this are left out; 0 keeps all.</param>
    public OfferFilter(IEnumerable<GameStore> hiddenStores, bool includeKeyGiveaways, decimal minimumWorth)
    {
        ArgumentNullException.ThrowIfNull(hiddenStores);
        _hiddenStores = [.. hiddenStores];
        IncludeKeyGiveaways = includeKeyGiveaways;
        MinimumWorth = Math.Max(0m, minimumWorth);
    }

    /// <summary>A filter that keeps everything.</summary>
    public static OfferFilter None { get; } = new([], includeKeyGiveaways: true, minimumWorth: 0m);

    /// <summary>Whether key giveaways from other sites are kept.</summary>
    public bool IncludeKeyGiveaways { get; }

    /// <summary>The minimum known normal price of a free game.</summary>
    public decimal MinimumWorth { get; }

    /// <summary>Builds the filter the user chose in settings.</summary>
    /// <param name="settings">The current settings.</param>
    /// <returns>The matching filter.</returns>
    public static OfferFilter From(GameScoutSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        IEnumerable<GameStore> hidden = settings.HiddenStores
            .Select(name => Enum.TryParse(name, out GameStore store) ? store : (GameStore?)null)
            .OfType<GameStore>();
        return new OfferFilter(hidden, settings.IncludeKeyGiveaways, settings.MinimumWorth);
    }

    /// <summary>Whether the user wants to see games from <paramref name="store"/>.</summary>
    /// <param name="store">The store.</param>
    public bool ShowsStore(GameStore store) => !_hiddenStores.Contains(StoreCatalog.OptionFor(store));

    /// <summary>Whether a free game passes the filter.</summary>
    /// <param name="game">The game.</param>
    public bool Allows(FreeGame game)
    {
        ArgumentNullException.ThrowIfNull(game);
        return ShowsStore(game.Store) &&
            (IncludeKeyGiveaways || game.Channel != ClaimChannel.KeyGiveaway) &&
            (MinimumWorth <= 0m || game.WorthAmount is null || game.WorthAmount.Value >= MinimumWorth);
    }

    /// <summary>Whether a deal passes the filter (only the store applies to deals).</summary>
    /// <param name="deal">The deal.</param>
    public bool Allows(GameDeal deal)
    {
        ArgumentNullException.ThrowIfNull(deal);
        return ShowsStore(deal.Store);
    }
}
