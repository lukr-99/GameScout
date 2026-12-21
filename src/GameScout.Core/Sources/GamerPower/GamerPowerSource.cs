using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using GameScout.Core.Abstractions;
using GameScout.Core.Games;

namespace GameScout.Core.Sources.GamerPower;

/// <summary>
/// Reads the public GamerPower giveaways feed to surface "normally paid, currently free" games
/// across many storefronts (Steam, GOG, Prime Gaming, itch.io, ...). Free-to-play titles (no real
/// list price) are dropped, and Epic entries are skipped because the dedicated Epic source is
/// authoritative for them. A giveaway where another site hands out store keys (for example Alienware
/// Arena keys for Steam) is marked <see cref="ClaimChannel.KeyGiveaway"/>: the game is not free on
/// the store itself.
/// </summary>
public sealed partial class GamerPowerSource : IGiveawaySource
{
    /// <summary>All full-game giveaways across platforms, most recent first.</summary>
    public const string AllGamesEndpoint =
        "https://www.gamerpower.com/api/giveaways?type=game";

    // GamerPower stamps dates as "yyyy-MM-dd HH:mm:ss" in UTC.
    private const string EndDateFormat = "yyyy-MM-dd HH:mm:ss";

    private readonly IHttpTextClient _http;
    private readonly string _endpoint;

    /// <summary>Initializes a new <see cref="GamerPowerSource"/>.</summary>
    /// <param name="http">Transport used to fetch the feed.</param>
    /// <param name="endpoint">Feed URL; defaults to <see cref="AllGamesEndpoint"/>.</param>
    public GamerPowerSource(IHttpTextClient http, string? endpoint = null)
    {
        _http = http ?? throw new ArgumentNullException(nameof(http));
        _endpoint = endpoint ?? AllGamesEndpoint;
    }

    /// <inheritdoc/>
    public string Name => "GamerPower";

    /// <inheritdoc/>
    public async Task<IReadOnlyList<FreeGame>> GetFreeGamesAsync(CancellationToken cancellationToken = default)
    {
        string json = await _http.GetStringAsync(_endpoint, cancellationToken).ConfigureAwait(false);
        return Parse(json);
    }

    /// <summary>
    /// Parses a raw GamerPower giveaways array into paid-game-now-free offers. Exposed for testing.
    /// </summary>
    /// <param name="json">The raw JSON array from the giveaways endpoint.</param>
    /// <returns>Offers with a real list price; free-to-play and Epic entries are dropped.</returns>
    public static IReadOnlyList<FreeGame> Parse(string json)
    {
        List<GamerPowerGiveawayDto>? entries =
            JsonSerializer.Deserialize<List<GamerPowerGiveawayDto>>(json);
        if (entries is null)
            return [];

        List<FreeGame> games = [];
        foreach (GamerPowerGiveawayDto entry in entries)
        {
            if (string.IsNullOrWhiteSpace(entry.Title))
                continue;

            decimal? worth = ParseWorth(entry.Worth);
            if (worth is null or <= 0m)
                continue; // Free-to-play / unknown value: not a paid-game giveaway.

            GameStore store = DetectStore(entry.Platforms, entry.Title);
            if (store == GameStore.Epic)
                continue; // The dedicated Epic source is authoritative; avoid duplicates.

            games.Add(new FreeGame(
                Title: CleanTitle(entry.Title),
                Store: store,
                Kind: GiveawayKind.CurrentlyFree,
                Url: entry.OpenGiveawayUrl,
                NormalPrice: entry.Worth,
                StartsUtc: null,
                EndsUtc: ParseEndDate(entry.EndDate),
                ImageUrl: entry.Thumbnail ?? entry.Image,
                WorthAmount: worth,
                Channel: IsKeyGiveaway(entry) ? ClaimChannel.KeyGiveaway : ClaimChannel.Store));
        }

        return games;
    }

    private static decimal? ParseWorth(string? worth)
    {
        if (string.IsNullOrWhiteSpace(worth) ||
            worth.Equals("N/A", StringComparison.OrdinalIgnoreCase))
            return null;

        string digits = new(worth.Where(c => char.IsDigit(c) || c == '.').ToArray());
        return decimal.TryParse(digits, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount)
            ? amount
            : null;
    }

    /// <summary>
    /// Whether the giveaway hands out store keys from another site rather than the store giving the
    /// game away. GamerPower names these "Key Giveaway" and its description talks about keys.
    /// </summary>
    /// <param name="entry">The feed entry.</param>
    private static bool IsKeyGiveaway(GamerPowerGiveawayDto entry)
        => KeyWord().IsMatch(entry.Title ?? string.Empty) || KeyWord().IsMatch(entry.Description ?? string.Empty);

    private static GameStore DetectStore(string? platforms, string title)
    {
        // The platforms list is the main signal; the "(Store)" part of the title fills the gaps,
        // for example "(IndieGala)" on a "PC, DRM-Free" entry. Only that part of the title is read:
        // the game's own name can hide a store's name ("My Darkest Witch" contains "itch").
        string haystack = $"{platforms} {StoreHint(title)}";
        if (string.IsNullOrWhiteSpace(haystack))
            return GameStore.Unknown;

        bool Has(string token) => haystack.Contains(token, StringComparison.OrdinalIgnoreCase);

        if (Has("Steam")) return GameStore.Steam;
        if (Has("Epic")) return GameStore.Epic;
        if (Has("GOG")) return GameStore.Gog;
        if (Has("Prime")) return GameStore.PrimeGaming;
        if (Has("itch.io") || Has("itchio")) return GameStore.Itch;
        if (Has("Ubisoft") || Has("Uplay")) return GameStore.Ubisoft;
        if (Has("Origin") || Has("EA ")) return GameStore.Origin;
        if (Has("Fanatical")) return GameStore.Fanatical;
        if (Has("IndieGala")) return GameStore.IndieGala;
        if (Has("Humble")) return GameStore.Humble;
        if (Has("Xbox") || Has("Microsoft")) return GameStore.Microsoft;
        return GameStore.Other;
    }

    private static string StoreHint(string title)
    {
        int open = title.LastIndexOf('(');
        int close = title.LastIndexOf(')');
        return open >= 0 && close > open ? title[(open + 1)..close] : string.Empty;
    }

    private static DateTimeOffset? ParseEndDate(string? endDate)
    {
        if (string.IsNullOrWhiteSpace(endDate) ||
            endDate.Equals("N/A", StringComparison.OrdinalIgnoreCase))
            return null;

        return DateTimeOffset.TryParseExact(
            endDate, EndDateFormat, CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
            out DateTimeOffset parsed)
            ? parsed
            : null;
    }

    private static string CleanTitle(string title)
    {
        // Drop trailing "Giveaway"/"Key Giveaway" noise and any "(Store)" parenthetical.
        string cleaned = title
            .Replace("Key Giveaway", string.Empty, StringComparison.OrdinalIgnoreCase)
            .Replace("Giveaway", string.Empty, StringComparison.OrdinalIgnoreCase);

        int paren = cleaned.IndexOf('(', StringComparison.Ordinal);
        if (paren > 0)
            cleaned = cleaned[..paren];

        return string.Join(' ', cleaned.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
    }

    [GeneratedRegex(@"\bkeys?\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex KeyWord();
}
