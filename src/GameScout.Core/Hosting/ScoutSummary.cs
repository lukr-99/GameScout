namespace GameScout.Core.Hosting;

/// <summary>The short texts the tray shows: tooltip, status line and the notification after a scan.</summary>
public static class ScoutSummary
{
    /// <summary>"3 free games to grab" and friends.</summary>
    /// <param name="freeCount">How many games are free now (after the user's filter).</param>
    public static string FreeLine(int freeCount) => freeCount switch
    {
        <= 0 => "No free games right now",
        1 => "1 free game to grab",
        _ => $"{freeCount} free games to grab",
    };

    /// <summary>The tray tooltip: name, version, free count and watchlist matches.</summary>
    /// <param name="titleWithVersion">"GameScout 0.4.0".</param>
    /// <param name="freeCount">How many games are free now, or null before the first scan.</param>
    /// <param name="watchMatches">How many watched games are free or on sale.</param>
    public static string ToolTip(string titleWithVersion, int? freeCount, int watchMatches)
    {
        string text = freeCount is { } free ? $"{titleWithVersion}\n{FreeLine(free)}" : $"{titleWithVersion}\nScanning...";
        if (watchMatches > 0)
            text += $"\n{watchMatches} from your watchlist";

        // Windows cuts tray tooltips at 127 characters.
        return text.Length <= 127 ? text : text[..127];
    }
}
