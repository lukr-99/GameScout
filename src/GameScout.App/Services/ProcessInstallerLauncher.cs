using System.ComponentModel;
using System.Diagnostics;
using GameScout.Core.Updating;

namespace GameScout.App.Services;

/// <summary>Starts a verified installer as its own process, detached from the app.</summary>
public sealed class ProcessInstallerLauncher : IInstallerLauncher
{
    /// <inheritdoc/>
    public bool TryStart(string installerPath, string arguments)
    {
        try
        {
            using Process? process = Process.Start(new ProcessStartInfo(installerPath, arguments)
            {
                UseShellExecute = true,
            });
            return process is not null;
        }
        catch (Exception ex) when (ex is Win32Exception or InvalidOperationException or System.IO.FileNotFoundException)
        {
            return false;
        }
    }
}
