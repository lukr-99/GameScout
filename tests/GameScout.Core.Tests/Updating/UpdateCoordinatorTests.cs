using System.Security.Cryptography;
using System.Text;
using DotNetLib.Core.Updating;
using GameScout.Core.Tests.TestSupport;
using GameScout.Core.Updating;

namespace GameScout.Core.Tests.Updating;

public sealed class UpdateCoordinatorTests : IDisposable
{
    private const string InstallerUrl = "https://github.com/lukr-99/GameScout/releases/download/v0.4.0/GameScoutSetup-0.4.0.exe";

    private static readonly byte[] InstallerBytes = Encoding.UTF8.GetBytes("pretend installer");
    private static readonly ReleaseInfo Release = new("0.4.0", "v0.4.0", InstallerUrl, string.Empty);
    private static readonly FakeTimeProvider Clock = new(new DateTimeOffset(2026, 12, 21, 9, 0, 0, TimeSpan.Zero));

    private readonly string _folder = Path.Combine(Path.GetTempPath(), $"GameScout-updates-{Guid.NewGuid():N}");

    public void Dispose()
    {
        if (Directory.Exists(_folder))
            Directory.Delete(_folder, recursive: true);
    }

    private UpdateCoordinator Create(ReleaseInfo? latest, RecordingInstallerLauncher launcher, bool isDevBuild = false, bool withChecksum = true)
    {
        var http = new HttpClient(new StubHttpMessageHandler(new() { [InstallerUrl] = InstallerBytes }));
        var service = new UpdateService(new StubReleaseSource(latest), "0.3.0", http);
        Dictionary<string, string> texts = [];
        if (withChecksum)
            texts[InstallerUrl + ".sha256"] = Convert.ToHexStringLower(SHA256.HashData(InstallerBytes));
        var installer = new UpdateInstaller(service, new StubHttpTextClient(texts), launcher, _folder);
        return new UpdateCoordinator(service, installer, Clock, isDevBuild);
    }

    [Fact]
    public async Task CheckAsync_NewerRelease_OffersInstall()
    {
        UpdateCoordinator updates = Create(Release, new RecordingInstallerLauncher());

        await updates.CheckAsync();

        Assert.Equal(UpdateState.Available, updates.State);
        Assert.True(updates.CanInstall);
        Assert.Equal("Install update 0.4.0", updates.MenuLabel);
        Assert.Equal(Clock.GetUtcNow(), updates.LastChecked);
    }

    [Fact]
    public async Task CheckAsync_NoRelease_IsUpToDate()
    {
        UpdateCoordinator updates = Create(null, new RecordingInstallerLauncher());

        await updates.CheckAsync();

        Assert.Equal(UpdateState.UpToDate, updates.State);
        Assert.Null(updates.MenuLabel);
    }

    [Fact]
    public async Task InstallAsync_Verified_StartsInstallerAndReportsStarted()
    {
        var launcher = new RecordingInstallerLauncher();
        UpdateCoordinator updates = Create(Release, launcher);
        await updates.CheckAsync();

        bool started = await updates.InstallAsync();

        Assert.True(started);
        Assert.Equal(UpdateState.Started, updates.State);
        Assert.Single(launcher.Launches);
    }

    [Fact]
    public async Task InstallAsync_NoChecksum_FailsWithManualPathAndCanRetry()
    {
        UpdateCoordinator updates = Create(Release, new RecordingInstallerLauncher(), withChecksum: false);
        await updates.CheckAsync();

        bool started = await updates.InstallAsync();

        Assert.False(started);
        Assert.Equal(UpdateState.Failed, updates.State);
        Assert.Contains("release page", updates.StatusText, StringComparison.Ordinal);
        Assert.True(updates.CanInstall);
    }

    [Fact]
    public async Task InstallAsync_DevBuild_NeverInstalls()
    {
        var launcher = new RecordingInstallerLauncher();
        UpdateCoordinator updates = Create(Release, launcher, isDevBuild: true);
        await updates.CheckAsync();

        Assert.False(updates.CanInstall);
        Assert.False(await updates.InstallAsync());
        Assert.Empty(launcher.Launches);
    }

    [Fact]
    public async Task Changed_IsRaisedForEveryStep()
    {
        UpdateCoordinator updates = Create(Release, new RecordingInstallerLauncher());
        List<UpdateState> seen = [];
        updates.Changed += (_, _) => seen.Add(updates.State);

        await updates.CheckAsync();
        await updates.InstallAsync();

        Assert.Equal([UpdateState.Checking, UpdateState.Available, UpdateState.Installing, UpdateState.Started], seen);
    }
}
