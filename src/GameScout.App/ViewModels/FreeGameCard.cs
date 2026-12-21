using GameScout.Core.Games;

namespace GameScout.App.ViewModels;

/// <summary>One free game as a card shows it, with its watchlist match.</summary>
public sealed class FreeGameCard
{
    /// <summary>Initializes a card.</summary>
    /// <param name="game">The game.</param>
    /// <param name="watchedName">The watchlist name it matches, or null.</param>
    public FreeGameCard(FreeGame game, string? watchedName)
    {
        Game = game ?? throw new ArgumentNullException(nameof(game));
        WatchedName = watchedName;
    }

    /// <summary>The game.</summary>
    public FreeGame Game { get; }

    /// <summary>The watchlist name it matches, or null.</summary>
    public string? WatchedName { get; }

    /// <summary>Whether the game is on the watchlist.</summary>
    public bool IsWatched => WatchedName is not null;

    /// <summary>Whether another site hands out keys rather than the store giving it away.</summary>
    public bool IsKeyGiveaway => Game.Channel == ClaimChannel.KeyGiveaway;

    /// <summary>The title.</summary>
    public string Title => Game.Title;

    /// <summary>The store.</summary>
    public GameStore Store => Game.Store;

    /// <summary>The claim link.</summary>
    public string? Url => Game.Url;

    /// <summary>The normal price, for "worth $X".</summary>
    public string? NormalPrice => Game.NormalPrice;

    /// <summary>The cover image.</summary>
    public string? ImageUrl => Game.ImageUrl;
}
