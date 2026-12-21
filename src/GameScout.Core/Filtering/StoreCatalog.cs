using GameScout.Core.Games;

namespace GameScout.Core.Filtering;

/// <summary>
/// The stores the user can show or hide, in the order settings lists them: the big launchers first,
/// then the key shops, then everything else.
/// </summary>
public static class StoreCatalog
{
    /// <summary>Every selectable store. <see cref="GameStore.Other"/> also covers unknown stores.</summary>
    public static IReadOnlyList<StoreOption> Options { get; } =
    [
        new(GameStore.Steam, "Steam"),
        new(GameStore.Epic, "Epic Games Store"),
        new(GameStore.Gog, "GOG"),
        new(GameStore.Ubisoft, "Ubisoft Connect"),
        new(GameStore.Origin, "EA app"),
        new(GameStore.Microsoft, "Xbox / Microsoft Store"),
        new(GameStore.PrimeGaming, "Prime Gaming"),
        new(GameStore.Humble, "Humble Store"),
        new(GameStore.Fanatical, "Fanatical"),
        new(GameStore.GreenManGaming, "Green Man Gaming"),
        new(GameStore.IndieGala, "IndieGala"),
        new(GameStore.Itch, "itch.io"),
        new(GameStore.Other, "Other stores"),
    ];

    /// <summary>The option that controls <paramref name="store"/>: an unknown store counts as "Other".</summary>
    /// <param name="store">A store from a game or deal.</param>
    /// <returns>The store whose switch decides whether it shows.</returns>
    public static GameStore OptionFor(GameStore store)
        => store == GameStore.Unknown ? GameStore.Other : store;
}
