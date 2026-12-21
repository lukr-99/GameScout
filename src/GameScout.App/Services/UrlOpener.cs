using System.ComponentModel;
using System.Diagnostics;
using DotNetLib.Tray;

namespace GameScout.App.Services;

/// <summary>Opens external links in the user's default browser, with a friendly failure message.</summary>
public static class UrlOpener
{
    /// <summary>Gives the error dialog the app's theme. Set once by the composition root.</summary>
    public static Action<System.Windows.Window>? Prepare { get; set; }

    /// <summary>Opens <paramref name="url"/> in the default browser; ignores null/empty input.</summary>
    public static void Open(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return;

        try
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch (Exception ex) when (ex is Win32Exception or InvalidOperationException)
        {
            TrayMessageWindow.Inform("GameScout", $"Couldn't open the link:\n{ex.Message}", Prepare);
        }
    }
}
