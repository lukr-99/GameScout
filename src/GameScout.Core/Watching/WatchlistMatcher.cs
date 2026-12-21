using System.Globalization;
using System.Text;

namespace GameScout.Core.Watching;

/// <summary>
/// Matches store titles against the names on the user's watchlist. A watched name matches a title
/// that contains it as whole words, ignoring case, punctuation and trademark signs: "hollow knight"
/// matches "Hollow Knight™" and "Hollow Knight: Silksong", but "war" does not match "Warframe".
/// </summary>
public sealed class WatchlistMatcher
{
    private readonly IReadOnlyList<(string Name, string Key)> _watched;

    /// <summary>Initializes a matcher for <paramref name="names"/>.</summary>
    /// <param name="names">The watched names as the user typed them.</param>
    public WatchlistMatcher(IEnumerable<string> names)
    {
        ArgumentNullException.ThrowIfNull(names);
        _watched =
        [
            .. names
                .Select(name => (Name: name.Trim(), Key: Normalize(name)))
                .Where(entry => entry.Key.Length > 0),
        ];
    }

    /// <summary>Whether the watchlist has any names.</summary>
    public bool IsEmpty => _watched.Count == 0;

    /// <summary>Returns the watched name that <paramref name="title"/> matches, or null.</summary>
    /// <param name="title">A game title from a store.</param>
    public string? Match(string title)
    {
        if (IsEmpty || string.IsNullOrWhiteSpace(title))
            return null;

        string padded = $" {Normalize(title)} ";
        foreach ((string name, string key) in _watched)
        {
            if (padded.Contains($" {key} ", StringComparison.Ordinal))
                return name;
        }

        return null;
    }

    /// <summary>
    /// Lower case, accents removed, every run of other characters turned into one space, so titles
    /// compare word by word.
    /// </summary>
    /// <param name="text">A title or a watched name.</param>
    /// <returns>The comparable form.</returns>
    public static string Normalize(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        string decomposed = text.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(decomposed.Length);
        bool pendingSpace = false;
        foreach (char c in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark)
                continue;

            if (char.IsLetterOrDigit(c))
            {
                if (pendingSpace && builder.Length > 0)
                    builder.Append(' ');
                builder.Append(char.ToLowerInvariant(c));
                pendingSpace = false;
            }
            else if (c != '\'' && c != '\u2019')
            {
                // Apostrophes join ("Assassin's" -> "assassins"); anything else splits words.
                pendingSpace = true;
            }
        }

        return builder.ToString();
    }
}
