using GameScout.Core.Sources.Epic;

namespace GameScout.Core.DependencyInjection;

/// <summary>
/// The storefront region the sources use. One shared instance: the host changes it when the user
/// edits the region, and the next scan uses the new values.
/// </summary>
public sealed class GameScoutOptions
{
    /// <summary>Locale used for Epic queries and store links (e.g. "en-US").</summary>
    public string Locale { get; set; } = EpicFreeGamesSource.DefaultLocale;

    /// <summary>Country code scoping the Epic promotions query (e.g. "US").</summary>
    public string Country { get; set; } = EpicFreeGamesSource.DefaultCountry;
}
