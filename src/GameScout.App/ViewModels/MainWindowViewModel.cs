using DotNetLib.Core.Mvvm;

namespace GameScout.App.ViewModels;

/// <summary>Shell view-model: hosts the "Free now" and "On sale" tabs and the refresh command.</summary>
public sealed class MainWindowViewModel : ObservableObject
{
    /// <summary>Initializes a new <see cref="MainWindowViewModel"/>.</summary>
    public MainWindowViewModel(FreeGamesViewModel free, DealsViewModel deals)
    {
        Free = free ?? throw new ArgumentNullException(nameof(free));
        Deals = deals ?? throw new ArgumentNullException(nameof(deals));
        RefreshAllCommand = new RelayCommand(_ => RefreshAll());
    }

    /// <summary>The "Free now" tab.</summary>
    public FreeGamesViewModel Free { get; }

    /// <summary>The "On sale" tab.</summary>
    public DealsViewModel Deals { get; }

    /// <summary>Refreshes both tabs.</summary>
    public RelayCommand RefreshAllCommand { get; }

    /// <summary>Runs both scans (on launch, on the timer and from the tray "Refresh now" item).</summary>
    public void RefreshAll()
    {
        _ = Free.RefreshAsync();
        _ = Deals.RefreshAsync();
    }
}
