using GameScout.Core.Updating;

namespace GameScout.Core.Tests.TestSupport;

/// <summary>Records launch requests instead of starting a process.</summary>
internal sealed class RecordingInstallerLauncher : IInstallerLauncher
{
    private readonly bool _starts;

    public RecordingInstallerLauncher(bool starts = true) => _starts = starts;

    public List<(string Path, string Arguments)> Launches { get; } = [];

    public bool TryStart(string installerPath, string arguments)
    {
        Launches.Add((installerPath, arguments));
        return _starts;
    }
}
