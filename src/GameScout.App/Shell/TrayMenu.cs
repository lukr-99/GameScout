using System.Windows.Controls;
using DotNetLib.Tray;

namespace GameScout.App.Shell;

/// <summary>Builds the tray menu from the current state. The shell builds it again on every change.</summary>
public static class TrayMenu
{
    /// <summary>Builds the menu.</summary>
    /// <param name="state">The labels to show.</param>
    /// <param name="actions">What the items do.</param>
    public static ContextMenu Build(TrayMenuState state, TrayMenuActions actions)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(actions);

        var menu = new TrayMenuBuilder().Label(state.StatusLine);
        if (state.WatchLine is not null)
            menu.Item(state.WatchLine, actions.ShowRundown);
        menu.Separator()
            .Item("Show rundown", actions.ShowRundown, isDefault: true)
            .Item("Refresh now", actions.Refresh)
            .Item("Stores...", actions.OpenStores)
            .Item("Settings...", actions.OpenSettings);
        if (state.InstallLabel is not null)
            menu.Separator().Item(state.InstallLabel, actions.InstallUpdate);
        return menu.Separator()
            .Item("Open log folder", actions.OpenLogFolder)
            .Item("Exit", actions.Exit)
            .Build();
    }
}
