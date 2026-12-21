using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;
using DotNetLib.Tray;
using GameScout.App.ViewModels;

namespace GameScout.App;

/// <summary>
/// The settings page. View wiring only: the store switches and the watchlist rows are made from the
/// view-model's lists, because a settings card takes its rows as items.
/// </summary>
public partial class SettingsWindow : Window
{
    private readonly SettingsViewModel _viewModel;
    private readonly List<SettingsRow> _watchRows = [];

    /// <summary>Initializes the window with its view-model.</summary>
    public SettingsWindow(SettingsViewModel viewModel)
    {
        _viewModel = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
        InitializeComponent();
        DataContext = viewModel;

        foreach (StoreToggle toggle in viewModel.Stores)
        {
            var row = new ToggleRow { Label = toggle.Label, DataContext = toggle };
            row.SetBinding(ToggleRow.IsOnProperty, new Binding(nameof(StoreToggle.IsOn)));
            StoresSection.Items.Add(row);
        }

        RebuildWatchRows();
        viewModel.Watchlist.CollectionChanged += OnWatchlistChanged;
        viewModel.PropertyChanged += OnViewModelChanged;
        UpdateInstallRow();
        Closed += (_, _) =>
        {
            viewModel.Watchlist.CollectionChanged -= OnWatchlistChanged;
            viewModel.PropertyChanged -= OnViewModelChanged;
        };
    }

    /// <summary>Raised when the user asks for the About page.</summary>
    public event EventHandler? AboutRequested;

    /// <summary>Scrolls to a section and plays the jump hint (for example "stores" or "updates").</summary>
    /// <param name="sectionId">The section's id.</param>
    public void JumpTo(string sectionId) => Page.JumpTo(sectionId);

    private void OnAddWatchCommitted(object? sender, string name)
    {
        string? problem = _viewModel.AddToWatchlist(name);
        AddWatch.Value = string.Empty;
        if (problem is not null)
            AddWatch.ShowResult(problem, isError: true);
        else
            AddWatch.ClearResult();
    }

    private void OnWatchlistChanged(object? sender, NotifyCollectionChangedEventArgs e) => RebuildWatchRows();

    private void RebuildWatchRows()
    {
        foreach (SettingsRow row in _watchRows)
            WatchSection.Items.Remove(row);
        _watchRows.Clear();

        if (_viewModel.Watchlist.Count == 0)
        {
            var empty = new InfoRow { Label = "Nothing on the list yet", Value = "Add a game above." };
            _watchRows.Add(empty);
            WatchSection.Items.Add(empty);
            return;
        }

        foreach (string name in _viewModel.Watchlist)
        {
            var row = new ButtonRow { Label = name, ButtonText = "Remove" };
            row.Click += (_, _) => _viewModel.RemoveFromWatchlist(name);
            _watchRows.Add(row);
            WatchSection.Items.Add(row);
        }
    }

    private void OnViewModelChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(SettingsViewModel.CanInstall))
            UpdateInstallRow();
    }

    private void UpdateInstallRow()
        => InstallRow.Visibility = _viewModel.CanInstall ? Visibility.Visible : Visibility.Collapsed;

    private void OnAboutClick(object sender, RoutedEventArgs e) => AboutRequested?.Invoke(this, EventArgs.Empty);
}
