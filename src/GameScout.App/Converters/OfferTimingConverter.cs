using System.Globalization;
using System.Windows.Data;
using GameScout.Core.Games;

namespace GameScout.App.Converters;

/// <summary>
/// Renders a human-readable timing line for an offer: how long a current freebie lasts, or when
/// an upcoming freebie begins.
/// </summary>
public sealed class OfferTimingConverter : IValueConverter
{
    /// <inheritdoc/>
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not FreeGame game)
            return string.Empty;

        DateTimeOffset now = DateTimeOffset.UtcNow;
        if (game.Kind == GiveawayKind.Upcoming)
        {
            return game.StartsUtc is { } starts
                ? $"Free from {starts.ToLocalTime():MMM d}"
                : "Coming soon";
        }

        if (game.EndsUtc is not { } ends)
            return "Free now";

        TimeSpan remaining = ends - now;
        if (remaining <= TimeSpan.Zero)
            return "Ending now";
        if (remaining.TotalDays >= 1)
        {
            int days = (int)Math.Round(remaining.TotalDays);
            return $"Ends in {days} day{(days == 1 ? string.Empty : "s")}";
        }

        int hours = Math.Max(1, (int)Math.Round(remaining.TotalHours));
        return $"Ends in {hours} hour{(hours == 1 ? string.Empty : "s")}";
    }

    /// <inheritdoc/>
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
