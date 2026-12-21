using GameScout.Core.Games;

namespace GameScout.Core.Watching;

/// <summary>
/// Finds watched games in a scan and remembers which ones the user was already told about, so each
/// match notifies once per run of the app, while every scan still marks the matches.
/// </summary>
public sealed class WatchAlerts
{
    private readonly HashSet<string> _notified = new(StringComparer.Ordinal);

    /// <summary>The watched games among the free games.</summary>
    /// <param name="matcher">The current watchlist.</param>
    /// <param name="games">The free games the user sees (already filtered).</param>
    public static IReadOnlyList<WatchHit> InFreeGames(WatchlistMatcher matcher, IEnumerable<FreeGame> games)
    {
        ArgumentNullException.ThrowIfNull(matcher);
        ArgumentNullException.ThrowIfNull(games);
        return
        [
            .. games
                .Where(game => game.Kind == GiveawayKind.CurrentlyFree)
                .Select(game => (Game: game, Name: matcher.Match(game.Title)))
                .Where(match => match.Name is not null)
                .Select(match => new WatchHit(match.Game.Title, match.Game.Store, match.Name!, IsFree: true, "Free")),
        ];
    }

    /// <summary>The watched games among the deals.</summary>
    /// <param name="matcher">The current watchlist.</param>
    /// <param name="deals">The deals the user sees (already filtered).</param>
    public static IReadOnlyList<WatchHit> InDeals(WatchlistMatcher matcher, IEnumerable<GameDeal> deals)
    {
        ArgumentNullException.ThrowIfNull(matcher);
        ArgumentNullException.ThrowIfNull(deals);
        return
        [
            .. deals
                .Select(deal => (Deal: deal, Name: matcher.Match(deal.Title)))
                .Where(match => match.Name is not null)
                .Select(match => new WatchHit(
                    match.Deal.Title,
                    match.Deal.Store,
                    match.Name!,
                    IsFree: false,
                    $"{match.Deal.SalePrice} (-{match.Deal.DiscountPercent}%)")),
        ];
    }

    /// <summary>Returns the hits not notified before and remembers them.</summary>
    /// <param name="hits">The hits of the latest scan.</param>
    public IReadOnlyList<WatchHit> TakeNew(IEnumerable<WatchHit> hits)
    {
        ArgumentNullException.ThrowIfNull(hits);
        return [.. hits.Where(hit => _notified.Add($"{hit.IsFree}|{hit.Store}|{WatchlistMatcher.Normalize(hit.Title)}"))];
    }
}
