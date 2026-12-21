namespace GameScout.Core.Updating;

/// <summary>Starts a downloaded installer. The host supplies the platform's process launch.</summary>
public interface IInstallerLauncher
{
    /// <summary>Starts the installer and returns at once, without waiting for it.</summary>
    /// <param name="installerPath">The verified installer on disk.</param>
    /// <param name="arguments">Command-line arguments for the installer.</param>
    /// <returns><see langword="true"/> when the installer process started.</returns>
    bool TryStart(string installerPath, string arguments);
}
