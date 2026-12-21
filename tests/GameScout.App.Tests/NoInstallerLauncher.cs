using GameScout.Core.Updating;

namespace GameScout.App.Tests;

/// <summary>Never starts anything.</summary>
internal sealed class NoInstallerLauncher : IInstallerLauncher
{
    public bool TryStart(string installerPath, string arguments) => false;
}
