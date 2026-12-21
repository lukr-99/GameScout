namespace GameScout.App.Shell;

/// <summary>What the tray menu shows, read fresh before each build.</summary>
/// <param name="StatusLine">"3 free games to grab" or "Scanning...".</param>
/// <param name="WatchLine">"2 from your watchlist", or null.</param>
/// <param name="InstallLabel">"Install update 0.4.0", or null when there is none.</param>
public sealed record TrayMenuState(string StatusLine, string? WatchLine, string? InstallLabel);
