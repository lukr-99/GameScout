using GameScout.Core.Abstractions;
using GameScout.Core.Games;

namespace GameScout.Core.Sources.CheapShark;

/// <summary>
/// Finds normally-paid games that a store currently sells for $0 (a 100% discount), through the
/// CheapShark deals feed. Epic runs such sales outside its weekly giveaway, and they belong in "Free
/// now", not in "On sale".
/// </summary>
public sealed class CheapSharkFreeGamesSource : IGiveawaySource
{
    /// <summary>Every deal priced at exactly $0, across the stores CheapShark tracks.</summary>
    public const string DefaultEndpoint =
        "https://www.cheapshark.com/api/1.0/deals?upperPrice=0&onSale=1&pageSize=60";

    private readonly IHttpTextClient _http;
    private readonly string _endpoint;

    /// <summary>Initializes a new <see cref="CheapSharkFreeGamesSource"/>.</summary>
    /// <param name="http">Transport used to fetch the feed.</param>
    /// <param name="endpoint">Feed URL; defaults to <see cref="DefaultEndpoint"/>.</param>
    public CheapSharkFreeGamesSource(IHttpTextClient http, string? endpoint = null)
    {
        _http = http ?? throw new ArgumentNullException(nameof(http));
        _endpoint = endpoint ?? DefaultEndpoint;
    }

    /// <inheritdoc/>
    public string Name => "CheapShark (free)";

    /// <inheritdoc/>
    public async Task<IReadOnlyList<FreeGame>> GetFreeGamesAsync(CancellationToken cancellationToken = default)
    {
        string json = await _http.GetStringAsync(_endpoint, cancellationToken).ConfigureAwait(false);
        return Parse(json);
    }

    /// <summary>
    /// Parses a CheapShark deals array and keeps only the rows that cost nothing and normally cost
    /// something. Exposed for testing.
    /// </summary>
    /// <param name="json">The raw JSON array from the deals endpoint.</param>
    /// <returns>The free-to-keep offers in the payload.</returns>
    public static IReadOnlyList<FreeGame> Parse(string json)
        =>
        [
            .. CheapSharkSource.Parse(json)
                .Where(deal => deal.IsFree && deal.NormalAmount is > 0m)
                .Select(deal => new FreeGame(
                    Title: deal.Title,
                    Store: deal.Store,
                    Kind: GiveawayKind.CurrentlyFree,
                    Url: deal.Url,
                    NormalPrice: deal.NormalPrice,
                    ImageUrl: deal.ImageUrl,
                    WorthAmount: deal.NormalAmount)),
        ];
}
