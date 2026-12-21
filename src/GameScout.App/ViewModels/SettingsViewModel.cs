using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using GameScout.App.Services;
using GameScout.Core.Filtering;
using DotNetLib.Core.Mvvm;
using GameScout.Core.Settings;
using GameScout.Core.Updating;

namespace GameScout.App.ViewModels;

/// <summary>
/// The settings page. Every change saves at once through <see cref="SettingsService"/>; there is no
/// Save button. Text fields hand their checks to the page as <c>Validate</c> functions, so a bad
/// value is never saved and the last good one stays in effect.
/// </summary>
public sealed class SettingsViewModel : ObservableObject
{
    private readonly SettingsService _settings;
    private readonly StartupRegistration _startup;
    private readonly UpdateCoordinator _updates;
    private bool _runAtStartup;

    /// <summary>Initializes the page state from the current settings.</summary>
    public SettingsViewModel(SettingsService settings, StartupRegistration startup, UpdateCoordinator updates)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _startup = startup ?? throw new ArgumentNullException(nameof(startup));
        _updates = updates ?? throw new ArgumentNullException(nameof(updates));
        _runAtStartup = startup.IsEnabled();

        GameScoutSettings current = settings.Current;
        Stores = [.. StoreCatalog.Options.Select(option => new StoreToggle(
            option, !current.HiddenStores.Contains(option.Store.ToString()), OnStoreToggled))];
        Watchlist = [.. current.Watchlist];

        ValidateWorth = text => TryParseWorth(text, out _) ? null : "Enter an amount of 0 or more, such as 2.99.";
        ValidateLocale = text => GameScoutSettings.TryNormalizeLocale(text, out _, out string? error) ? null : error;
        ValidateCountry = text => GameScoutSettings.TryNormalizeCountry(text, out _, out string? error) ? null : error;

        CheckCommand = new RelayCommand(_ => _ = _updates.CheckAsync(), _ => !_updates.IsBusy);
        InstallCommand = new RelayCommand(_ => _ = _updates.InstallAsync(), _ => _updates.CanInstall);
        OpenReleasesCommand = new RelayCommand(_ => UrlOpener.Open(GameScoutReleases.ReleasesPageUrl));
        OpenDataFolderCommand = new RelayCommand(_ => UrlOpener.Open(DataFolder));

        _updates.Changed += (_, _) => OnUpdatesChanged();
    }

    /// <summary>The theme choices, in the order the segmented row shows them.</summary>
    public IReadOnlyList<string> ThemeOptions { get; } =
        [GameScoutSettings.ThemeSystem, GameScoutSettings.ThemeLight, GameScoutSettings.ThemeDark];

    /// <summary>System, Light or Dark.</summary>
    public string Theme
    {
        get => _settings.Current.Theme;
        set => Save(s => s with { Theme = GameScoutSettings.NormalizeTheme(value) }, nameof(Theme));
    }

    /// <summary>One switch per store.</summary>
    public IReadOnlyList<StoreToggle> Stores { get; }

    /// <summary>Whether key giveaways from other sites are listed.</summary>
    public bool IncludeKeyGiveaways
    {
        get => _settings.Current.IncludeKeyGiveaways;
        set => Save(s => s with { IncludeKeyGiveaways = value }, nameof(IncludeKeyGiveaways));
    }

    /// <summary>The minimum worth in the user's number format.</summary>
    public string MinimumWorthText
    {
        get => _settings.Current.MinimumWorth.ToString("0.##", CultureInfo.CurrentCulture);
        set
        {
            if (TryParseWorth(value, out decimal worth))
                Save(s => s with { MinimumWorth = worth }, nameof(MinimumWorthText));
        }
    }

    /// <summary>Checks a minimum worth entry.</summary>
    public Func<string, string?> ValidateWorth { get; }

    /// <summary>The watched game names.</summary>
    public ObservableCollection<string> Watchlist { get; }

    /// <summary>The storefront locale, such as en-US.</summary>
    public string Locale
    {
        get => _settings.Current.Locale;
        set
        {
            if (GameScoutSettings.TryNormalizeLocale(value, out string? locale, out _))
                Save(s => s with { Locale = locale }, nameof(Locale));
        }
    }

    /// <summary>Checks a locale entry.</summary>
    public Func<string, string?> ValidateLocale { get; }

    /// <summary>The two-letter storefront country.</summary>
    public string Country
    {
        get => _settings.Current.Country;
        set
        {
            if (GameScoutSettings.TryNormalizeCountry(value, out string? country, out _))
                Save(s => s with { Country = country }, nameof(Country));
        }
    }

    /// <summary>Checks a country entry.</summary>
    public Func<string, string?> ValidateCountry { get; }

    /// <summary>Whether GameScout starts in the tray when the user signs in to Windows.</summary>
    public bool RunAtStartup
    {
        get => _runAtStartup;
        set
        {
            if (_runAtStartup == value)
                return;
            _startup.Set(value);
            _runAtStartup = _startup.IsEnabled();
            OnPropertyChanged();
        }
    }

    /// <summary>The folder with the settings, the log and update downloads.</summary>
    public string DataFolder => Path.GetDirectoryName(_settings.FilePath) ?? string.Empty;

    /// <summary>Opens <see cref="DataFolder"/> in Explorer.</summary>
    public RelayCommand OpenDataFolderCommand { get; }

    /// <summary>Whether the app checks for a new version when it starts.</summary>
    public bool CheckForUpdates
    {
        get => _settings.Current.CheckForUpdates;
        set => Save(s => s with { CheckForUpdates = value }, nameof(CheckForUpdates));
    }

    /// <summary>The running version.</summary>
    public string Version => _updates.IsDevBuild ? $"{AppInfo.Version} (dev build)" : AppInfo.Version;

    /// <summary>Where the update check stands, with the time of the last check.</summary>
    public string UpdateStatus => _updates.LastChecked is { } at && _updates.State != UpdateState.Checking
        ? $"{_updates.StatusText} Checked {at.ToLocalTime():t}."
        : _updates.StatusText;

    /// <summary>Whether a check is running.</summary>
    public bool IsChecking => _updates.State == UpdateState.Checking;

    /// <summary>Whether an install is running.</summary>
    public bool IsInstalling => _updates.State is UpdateState.Installing or UpdateState.Started;

    /// <summary>Whether a newer version can be installed now.</summary>
    public bool CanInstall => _updates.CanInstall || IsInstalling;

    /// <summary>"Install 0.4.0".</summary>
    public string InstallLabel => _updates.Available is { } release ? $"Install version {release.Version}" : "Install update";

    /// <summary>Checks for a new version now.</summary>
    public RelayCommand CheckCommand { get; }

    /// <summary>Downloads, verifies and runs the installer; the app then exits.</summary>
    public RelayCommand InstallCommand { get; }

    /// <summary>Opens the release page, the manual update path.</summary>
    public RelayCommand OpenReleasesCommand { get; }

    /// <summary>Adds a name to the watchlist.</summary>
    /// <param name="name">The name as typed.</param>
    /// <returns>Null when added, or a message for the row.</returns>
    public string? AddToWatchlist(string name)
    {
        string trimmed = name?.Trim() ?? string.Empty;
        if (trimmed.Length == 0)
            return null;
        if (Watchlist.Contains(trimmed, StringComparer.OrdinalIgnoreCase))
            return $"\"{trimmed}\" is already on the list.";
        if (Watchlist.Count >= GameScoutSettings.MaxWatchlistEntries)
            return "The watchlist is full. Remove a game first.";

        Watchlist.Add(trimmed);
        return SaveWatchlist();
    }

    /// <summary>Removes a name from the watchlist.</summary>
    /// <param name="name">The name to remove.</param>
    public void RemoveFromWatchlist(string name)
    {
        if (Watchlist.Remove(name))
            SaveWatchlist();
    }

    private string? SaveWatchlist() => _settings.Update(s => s with { Watchlist = [.. Watchlist] });

    private void OnStoreToggled(StoreToggle toggle)
        => _settings.Update(s => s with
        {
            HiddenStores = [.. Stores.Where(t => !t.IsOn).Select(t => t.Option.Store.ToString())],
        });

    private void Save(Func<GameScoutSettings, GameScoutSettings> change, string propertyName)
    {
        _settings.Update(change);
        OnPropertyChanged(propertyName);
    }

    private void OnUpdatesChanged()
    {
        OnPropertyChanged(nameof(UpdateStatus));
        OnPropertyChanged(nameof(IsChecking));
        OnPropertyChanged(nameof(IsInstalling));
        OnPropertyChanged(nameof(CanInstall));
        OnPropertyChanged(nameof(InstallLabel));
        CheckCommand.NotifyCanExecuteChanged();
        InstallCommand.NotifyCanExecuteChanged();
    }

    private static bool TryParseWorth(string? value, out decimal worth)
    {
        const NumberStyles styles = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite;
        return (decimal.TryParse(value, styles, CultureInfo.CurrentCulture, out worth) ||
                decimal.TryParse(value, styles, CultureInfo.InvariantCulture, out worth)) && worth >= 0;
    }
}
