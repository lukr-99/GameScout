using System.ComponentModel;
using System.Windows;
using GameScout.App.Services;
using GameScout.App.ViewModels;

namespace GameScout.App;

/// <summary>
/// The shell window. View wiring only: its buttons raise events the app shell handles, and the
/// close box hides to the tray (full exit is via the tray menu).
/// </summary>
public partial class MainWindow : Window
{
    /// <summary>Initializes the window with its view-model (injected).</summary>
    public MainWindow(MainWindowViewModel viewModel)
    {
        InitializeComponent();
        // Show the running version in the title bar so a dev/test build is distinct from a release.
        Title = AppInfo.TitleWithVersion;
        DataContext = viewModel;
    }

    /// <summary>Raised for Settings (null) and Stores ("stores"), with the section to open.</summary>
    public event EventHandler<string?>? SettingsRequested;

    /// <summary>Raised for the About button.</summary>
    public event EventHandler? AboutRequested;

    /// <summary>Raised for the Hide button.</summary>
    public event EventHandler? HideRequested;

    /// <summary>Whether closing really closes; false hides to the tray instead.</summary>
    public bool AllowClose { get; set; }

    /// <inheritdoc/>
    protected override void OnClosing(CancelEventArgs e)
    {
        if (!AllowClose)
        {
            e.Cancel = true;
            Hide();
        }

        base.OnClosing(e);
    }

    private void OnHideClick(object sender, RoutedEventArgs e) => HideRequested?.Invoke(this, EventArgs.Empty);

    private void OnSettingsClick(object sender, RoutedEventArgs e) => SettingsRequested?.Invoke(this, null);

    private void OnStoresClick(object sender, RoutedEventArgs e) => SettingsRequested?.Invoke(this, "stores");

    private void OnAboutClick(object sender, RoutedEventArgs e) => AboutRequested?.Invoke(this, EventArgs.Empty);
}
