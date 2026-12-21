using System.Globalization;
using System.Windows.Data;
using GameScout.Core.Games;

namespace GameScout.App.Converters;

/// <summary>Maps a <see cref="GameStore"/> to its short display label.</summary>
public sealed class StoreLabelConverter : IValueConverter
{
    /// <inheritdoc/>
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is GameStore store ? store.DisplayName().ToUpperInvariant() : "STORE";

    /// <inheritdoc/>
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
