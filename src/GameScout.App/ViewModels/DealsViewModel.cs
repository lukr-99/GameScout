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
/// The "On sale" tab: popular, normally-paid games currently discounted. Keeps the last scan, so a
/// change to the store filter or the watchlist shows at once without scanning again.
/// </summary>
public sealed class DealsViewModel : ScannerViewModel
{
    private readonly DealAggregator _aggregator;
    private readonly SettingsService _settings;
    private DealReport? _report;

    /// <summary>Initializes a new <see cref="DealsViewModel"/>.</summary>
    public DealsViewModel(DealAggregator aggregator, SettingsService settings)
    {
        _aggregator = aggregator ?? throw new ArgumentNullException(nameof(aggregator));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        OpenCommand = new RelayCommand(p => UrlOpener.Open((p as DealCard)?.Url));
        _settings.Changed += (_, _) => ApplyFilter();
    }

    /// <summary>Raised on the UI thread after each completed scan (for logging).</summary>
    public event Action<DealReport>? ScanCompleted;

    /// <summary>Raised whenever the shown deals change (after a scan or a settings change).</summary>
    public event EventHandler? Shown;

    /// <summary>The discounted games, watched games first, then deepest discount.</summary>
    public ObservableCollection<DealCard> Deals { get; } = [];

    /// <summary>The watched games on sale right now.</summary>
    public IReadOnlyList<WatchHit> WatchHits { get; private set; } = [];

    /// <summary>Opens a deal's page in the browser.</summary>
    public RelayCommand OpenCommand { get; }

    /// <inheritdoc/>
    protected override string BusyText => "Finding the best deals…";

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

        List<GameDeal> shown = [.. _report.Deals.Where(filter.Allows)];
        Deals.Clear();
        foreach (DealCard card in shown.Select(d => new DealCard(d, matcher.Match(d.Title))).OrderByDescending(c => c.IsWatched))
            Deals.Add(card);
        WatchHits = WatchAlerts.InDeals(matcher, shown);

        SetStatus(StatusFor());
        Shown?.Invoke(this, EventArgs.Empty);
    }

    private string StatusFor() => Deals.Count == 0 ? "No deals found." : $"{Deals.Count} deals on sale.";
}
