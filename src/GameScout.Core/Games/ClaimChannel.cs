namespace GameScout.Core.Games;

/// <summary>Where a free game is claimed, which says how "free on this store" it really is.</summary>
public enum ClaimChannel
{
    /// <summary>The store itself gives the game away: open its page and add it to the library.</summary>
    Store = 0,

    /// <summary>
    /// Another site hands out a limited number of keys for the store (for example Alienware Arena
    /// keys for Steam), often behind an account or points. The game still costs money on the store.
    /// </summary>
    KeyGiveaway,
}
