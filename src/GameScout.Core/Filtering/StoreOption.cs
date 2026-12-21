using GameScout.Core.Games;

namespace GameScout.Core.Filtering;

/// <summary>One store the user can show or hide.</summary>
/// <param name="Store">The store this option controls.</param>
/// <param name="DisplayName">The name shown in settings.</param>
public sealed record StoreOption(GameStore Store, string DisplayName);
