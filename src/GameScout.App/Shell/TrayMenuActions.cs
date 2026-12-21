namespace GameScout.App.Shell;

/// <summary>What each tray menu item does.</summary>
/// <param name="ShowRundown">Opens the main window.</param>
/// <param name="Refresh">Scans again.</param>
/// <param name="OpenSettings">Opens settings at the top.</param>
/// <param name="OpenStores">Opens settings at the store switches.</param>
/// <param name="InstallUpdate">Installs the waiting update.</param>
/// <param name="OpenLogFolder">Opens the folder with the log.</param>
/// <param name="Exit">Quits the app.</param>
public sealed record TrayMenuActions(
    Action ShowRundown,
    Action Refresh,
    Action OpenSettings,
    Action OpenStores,
    Action InstallUpdate,
    Action OpenLogFolder,
    Action Exit);
