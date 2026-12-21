using System.Collections.ObjectModel;
using GameScout.App.Services;
using GameScout.Core.Aggregation;
using GameScout.Core.Filtering;
using GameScout.Core.Games;
using DotNetLib.Core.Mvvm;
using GameScout.Core.Settings;
using GameScout.Core.Watching;

namespace GameScout.App.ViewModels;

/// <summary>
/// The "Free now" tab: currently-free giveaways plus upcoming free games. Keeps the last scan, so a
/// change to the store filter or the watchlist shows at once without scanning again.
/// </summary>
public sealed class FreeGamesViewModel : ScannerViewModel
{
    private readonly GiveawayAggregator _aggregator;
    private readonly SettingsService _settings;
    private FreeGameReport? _report;

    /// <summary>Initializes a new <see cref="FreeGamesViewModel"/>.</summary>
    public FreeGamesViewModel(GiveawayAggregator aggregator, SettingsService settings)
    {
        _aggregator = aggregator ?? throw new ArgumentNullException(nameof(aggregator));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        OpenCommand = new RelayCommand(p => UrlOpener.Open((p as FreeGameCard)?.Url));
        _settings.Changed += (_, _) => ApplyFilter();
    }

    /// <summary>Raised on the UI thread after each completed scan (for the log).</summary>
    public event Action<FreeGameReport>? ScanCompleted;

    /// <summary>Raised whenever the shown games change (after a scan or a settings change).</summary>
    public event EventHandler? Shown;

    /// <summary>Games claimable right now, watched games first.</summary>
    public ObservableCollection<FreeGameCard> CurrentlyFree { get; } = [];

    /// <summary>Games announced to become free soon.</summary>
    public ObservableCollection<FreeGameCard> Upcoming { get; } = [];

    /// <summary>Whether a scan finished at least once.</summary>
    public bool HasScanned => _report is not null;

    /// <summary>The watched games free right now.</summary>
    public IReadOnlyList<WatchHit> WatchHits { get; private set; } = [];

    /// <summary>Opens a game's claim page in the browser.</summary>
    public RelayCommand OpenCommand { get; }

    /// <summary>A note under the status when filters hide games, or empty.</summary>
    public string FilterNote { get; private set; } = string.Empty;

    /// <inheritdoc/>
    protected override string BusyText => "Scanning Epic, Steam, GOG & more…";

    /// <inheritdoc/>
    protected override async Task<ScanOutcome> ScanAsync(CancellationToken cancellationToken)
    {
        _report = await _aggregator.ScanAsync(cancellationToken).ConfigureAwait(true);
        ApplyFilter();
        ScanCompleted?.Invoke(_report);
        return new ScanOutcome(StatusFor(), _report.Errors);
    }

    private void ApplyFilter()
    {
        if (_report is null)
            return;

        GameScoutSettings settings = _settings.Current;
        OfferFilter filter = OfferFilter.From(settings);
        var matcher = new WatchlistMatcher(settings.Watchlist);

        List<FreeGame> current = [.. _report.CurrentlyFree.Where(filter.Allows)];
        Replace(CurrentlyFree, current
            .Select(g => new FreeGameCard(g, matcher.Match(g.Title)))
            .OrderByDescending(card => card.IsWatched));
        Replace(Upcoming, _report.Upcoming.Where(filter.Allows).Select(g => new FreeGameCard(g, matcher.Match(g.Title))));
        WatchHits = WatchAlerts.InFreeGames(matcher, current);

        int hidden = _report.CurrentlyFree.Count() - current.Count;
        FilterNote = hidden > 0 ? $"{hidden} hidden by your store and giveaway settings." : string.Empty;
        OnPropertyChanged(nameof(FilterNote));
        OnPropertyChanged(nameof(HasScanned));
        SetStatus(StatusFor());
        Shown?.Invoke(this, EventArgs.Empty);
    }

    private string StatusFor()
    {
        int free = CurrentlyFree.Count;
        string status = free switch
        {
            0 => "No free games right now.",
            1 => "1 free game to grab.",
            _ => $"{free} free games to grab.",
        };
        if (Upcoming.Count > 0)
            status += $" {Upcoming.Count} coming soon.";
        return status;
    }

    private static void Replace<T>(ObservableCollection<T> target, IEnumerable<T> items)
    {
        target.Clear();
        foreach (T item in items)
            target.Add(item);
    }
}
