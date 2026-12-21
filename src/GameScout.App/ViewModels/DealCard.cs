using GameScout.Core.Games;

namespace GameScout.App.ViewModels;

/// <summary>One deal as a card shows it, with its watchlist match.</summary>
public sealed class DealCard
{
    /// <summary>Initializes a card.</summary>
    /// <param name="deal">The deal.</param>
    /// <param name="watchedName">The watchlist name it matches, or null.</param>
    public DealCard(GameDeal deal, string? watchedName)
    {
        Deal = deal ?? throw new ArgumentNullException(nameof(deal));
        WatchedName = watchedName;
    }

    /// <summary>The deal.</summary>
    public GameDeal Deal { get; }

    /// <summary>The watchlist name it matches, or null.</summary>
    public string? WatchedName { get; }

    /// <summary>Whether the game is on the watchlist.</summary>
    public bool IsWatched => WatchedName is not null;

    /// <summary>The title.</summary>
    public string Title => Deal.Title;

    /// <summary>The store.</summary>
    public GameStore Store => Deal.Store;

    /// <summary>The deal link.</summary>
    public string? Url => Deal.Url;

    /// <summary>The cover image.</summary>
    public string? ImageUrl => Deal.ImageUrl;

    /// <summary>The sale price.</summary>
    public string SalePrice => Deal.SalePrice;

    /// <summary>The normal price.</summary>
    public string NormalPrice => Deal.NormalPrice;

    /// <summary>The discount in percent.</summary>
    public int DiscountPercent => Deal.DiscountPercent;
}
