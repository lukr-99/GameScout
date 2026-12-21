using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using GameScout.Core.Games;

namespace GameScout.Core.Settings;

/// <summary>
/// Persisted user preferences. Stored as JSON in <c>settings.json</c> (see
/// <see cref="JsonGameScoutSettingsStore"/>). Format version 2 added <see cref="HiddenStores"/>,
/// <see cref="IncludeKeyGiveaways"/>, <see cref="CheckForUpdates"/>, <see cref="Watchlist"/> and the
/// System theme; a version 1
/// file (no <c>schemaVersion</c>) loads with the defaults for those fields.
/// </summary>
public sealed record GameScoutSettings
{
    /// <summary>The format version written by this build.</summary>
    public const int CurrentSchemaVersion = 2;

    /// <summary>Canonical value for following the Windows app theme.</summary>
    public const string ThemeSystem = "System";

    /// <summary>Canonical value for the light theme.</summary>
    public const string ThemeLight = "Light";

    /// <summary>Canonical value for the dark theme.</summary>
    public const string ThemeDark = "Dark";

    private const string LocaleError = "Enter a valid locale such as en-US or cs-CZ.";

    /// <summary>Default settings used when no valid settings file exists.</summary>
    public static GameScoutSettings Default { get; } = new("en-US", "US", 2.99m);

    /// <summary>Initializes a settings value.</summary>
    /// <param name="locale">Storefront locale.</param>
    /// <param name="country">Two-letter country code.</param>
    /// <param name="minimumWorth">Minimum normal price for known-price giveaways.</param>
    public GameScoutSettings(string locale, string country, decimal minimumWorth)
    {
        Locale = locale;
        Country = country;
        MinimumWorth = minimumWorth;
    }

    /// <summary>The format version of the file this value came from or is written as.</summary>
    public int SchemaVersion { get; init; } = CurrentSchemaVersion;

    /// <summary>Locale used for Epic queries and store links.</summary>
    public string Locale { get; init; }

    /// <summary>Two-letter country code used for Epic promotions.</summary>
    public string Country { get; init; }

    /// <summary>Minimum normal price for known-price giveaways.</summary>
    public decimal MinimumWorth { get; init; }

    /// <summary>
    /// UI theme: <see cref="ThemeSystem"/>, <see cref="ThemeLight"/> or <see cref="ThemeDark"/>. Kept as
    /// a string so the Core settings model stays independent of the WPF theme types.
    /// </summary>
    public string Theme { get; init; } = ThemeSystem;

    /// <summary>
    /// Stores the user turned off, as <see cref="GameStore"/> names. Hidden rather than shown, so a
    /// store added in a later version is visible until the user turns it off.
    /// </summary>
    public IReadOnlyList<string> HiddenStores { get; init; } = [];

    /// <summary>Whether giveaways of store keys from other sites (see <see cref="ClaimChannel.KeyGiveaway"/>) are listed.</summary>
    public bool IncludeKeyGiveaways { get; init; }

    /// <summary>Whether the app looks for a new version on its own when it starts.</summary>
    public bool CheckForUpdates { get; init; } = true;

    /// <summary>
    /// Game names the user waits for. When a matching game is free or on sale the app notifies.
    /// </summary>
    public IReadOnlyList<string> Watchlist { get; init; } = [];

    /// <summary>The most names the watchlist keeps.</summary>
    public const int MaxWatchlistEntries = 200;

    /// <summary>Trims names, drops empty and repeated ones (ignoring case) and caps the list.</summary>
    /// <param name="names">Candidate names.</param>
    /// <returns>The cleaned list in the given order.</returns>
    public static IReadOnlyList<string> NormalizeWatchlist(IEnumerable<string?>? names)
        =>
        [
            .. (names ?? [])
                .Select(name => name?.Trim() ?? string.Empty)
                .Where(name => name.Length is > 0 and <= 120)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Take(MaxWatchlistEntries),
        ];

    /// <summary>Normalizes an arbitrary theme string to a known value, defaulting to System.</summary>
    /// <param name="theme">Candidate theme name (case-insensitive).</param>
    /// <returns>One of the three canonical theme values.</returns>
    public static string NormalizeTheme(string? theme)
    {
        string trimmed = theme?.Trim() ?? string.Empty;
        if (string.Equals(trimmed, ThemeDark, StringComparison.OrdinalIgnoreCase))
            return ThemeDark;
        if (string.Equals(trimmed, ThemeLight, StringComparison.OrdinalIgnoreCase))
            return ThemeLight;
        return ThemeSystem;
    }

    /// <summary>Keeps known, distinct <see cref="GameStore"/> names in their canonical spelling.</summary>
    /// <param name="stores">Candidate store names.</param>
    /// <returns>The cleaned list.</returns>
    public static IReadOnlyList<string> NormalizeStores(IEnumerable<string?>? stores)
        =>
        [
            .. (stores ?? [])
                .Select(name => Enum.TryParse(name?.Trim(), ignoreCase: true, out GameStore store) && Enum.IsDefined(store)
                    ? store.ToString()
                    : null)
                .OfType<string>()
                .Distinct(StringComparer.Ordinal),
        ];

    /// <summary>
    /// Turns any candidate (a loaded file, possibly old or hand-edited) into valid settings. A bad
    /// field falls back to its default on its own, so one typo never resets the other choices.
    /// </summary>
    /// <param name="candidate">The candidate, or null for the defaults.</param>
    /// <returns>Valid settings in the current format.</returns>
    public static GameScoutSettings Sanitize(GameScoutSettings? candidate)
    {
        if (candidate is null)
            return Default;

        string locale = TryNormalizeLocale(candidate.Locale, out string? normalizedLocale, out _)
            ? normalizedLocale
            : Default.Locale;
        string country = TryNormalizeCountry(candidate.Country, out string? normalizedCountry, out _)
            ? normalizedCountry
            : Default.Country;
        decimal worth = candidate.MinimumWorth >= 0 ? candidate.MinimumWorth : Default.MinimumWorth;

        return candidate with
        {
            SchemaVersion = CurrentSchemaVersion,
            Locale = locale,
            Country = country,
            MinimumWorth = worth,
            Theme = NormalizeTheme(candidate.Theme),
            HiddenStores = NormalizeStores(candidate.HiddenStores),
            Watchlist = NormalizeWatchlist(candidate.Watchlist),
        };
    }

    /// <summary>Validates and normalizes user-entered region and worth settings.</summary>
    /// <param name="locale">Candidate locale.</param>
    /// <param name="country">Candidate country code.</param>
    /// <param name="minimumWorth">Candidate minimum worth.</param>
    /// <param name="settings">Normalized settings when validation succeeds.</param>
    /// <param name="error">User-facing validation error when validation fails.</param>
    /// <returns><see langword="true"/> when all values are valid.</returns>
    public static bool TryCreate(
        string? locale,
        string? country,
        decimal minimumWorth,
        [NotNullWhen(true)] out GameScoutSettings? settings,
        [NotNullWhen(false)] out string? error)
    {
        settings = null;

        if (!TryNormalizeLocale(locale, out string? normalizedLocale, out error) ||
            !TryNormalizeCountry(country, out string? normalizedCountry, out error))
        {
            return false;
        }

        if (minimumWorth < 0)
        {
            error = "Minimum worth cannot be negative.";
            return false;
        }

        settings = new GameScoutSettings(normalizedLocale, normalizedCountry, minimumWorth);
        error = null;
        return true;
    }

    /// <summary>Validates a locale such as "en-US" and returns its canonical spelling.</summary>
    /// <param name="locale">Candidate locale.</param>
    /// <param name="normalized">The canonical locale on success.</param>
    /// <param name="error">User-facing error on failure.</param>
    /// <returns><see langword="true"/> when the locale is valid.</returns>
    public static bool TryNormalizeLocale(
        string? locale,
        [NotNullWhen(true)] out string? normalized,
        [NotNullWhen(false)] out string? error)
    {
        normalized = null;
        string trimmed = locale?.Trim() ?? string.Empty;
        string[] parts = trimmed.Split('-');
        bool validShape = parts.Length is 1 or 2 &&
            parts[0].Length is 2 or 3 &&
            parts[0].All(IsAsciiLetter) &&
            (parts.Length == 1 || parts[1].Length == 2 && parts[1].All(IsAsciiLetter));
        if (!validShape)
        {
            error = LocaleError;
            return false;
        }

        try
        {
            CultureInfo culture = CultureInfo.GetCultureInfo(trimmed);
            if (string.IsNullOrEmpty(culture.Name))
            {
                error = LocaleError;
                return false;
            }

            normalized = culture.Name;
            error = null;
            return true;
        }
        catch (CultureNotFoundException)
        {
            error = LocaleError;
            return false;
        }
    }

    /// <summary>Validates a two-letter country code and returns it in upper case.</summary>
    /// <param name="country">Candidate country code.</param>
    /// <param name="normalized">The upper-case code on success.</param>
    /// <param name="error">User-facing error on failure.</param>
    /// <returns><see langword="true"/> when the code is valid.</returns>
    public static bool TryNormalizeCountry(
        string? country,
        [NotNullWhen(true)] out string? normalized,
        [NotNullWhen(false)] out string? error)
    {
        string trimmed = country?.Trim() ?? string.Empty;
        if (trimmed.Length != 2 || !trimmed.All(IsAsciiLetter))
        {
            normalized = null;
            error = "Country must be a two-letter code such as US or CZ.";
            return false;
        }

        normalized = trimmed.ToUpperInvariant();
        error = null;
        return true;
    }

    private static bool IsAsciiLetter(char value)
        => value is >= 'A' and <= 'Z' or >= 'a' and <= 'z';
}
