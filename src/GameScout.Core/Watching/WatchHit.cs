using GameScout.Core.Games;

namespace GameScout.Core.Watching;

/// <summary>A watched game that is free or on sale right now.</summary>
/// <param name="Title">The title as the store shows it.</param>
/// <param name="Store">The store.</param>
/// <param name="WatchedName">The watchlist name it matched.</param>
/// <param name="IsFree">True when it is free to keep, false when it is on sale.</param>
/// <param name="PriceText">"Free" or the sale price with the discount, for the notification.</param>
public sealed record WatchHit(string Title, GameStore Store, string WatchedName, bool IsFree, string PriceText);
