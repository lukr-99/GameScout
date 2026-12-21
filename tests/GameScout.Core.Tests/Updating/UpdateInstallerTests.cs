using System.Security.Cryptography;
using System.Text;
using DotNetLib.Core.Updating;
using GameScout.Core.Tests.TestSupport;
using GameScout.Core.Updating;

namespace GameScout.Core.Tests.Updating;

public sealed class UpdateInstallerTests : IDisposable
{
    private const string InstallerUrl = "https://github.com/lukr-99/GameScout/releases/download/v0.4.0/GameScoutSetup-0.4.0.exe";

    private static readonly byte[] InstallerBytes = Encoding.UTF8.GetBytes("pretend installer");
    private static readonly ReleaseInfo Release = new("0.4.0", "v0.4.0", InstallerUrl, string.Empty);

    private readonly string _folder = Path.Combine(Path.GetTempPath(), $"GameScout-updates-{Guid.NewGuid():N}");

    public void Dispose()
    {
        if (Directory.Exists(_folder))
            Directory.Delete(_folder, recursive: true);
    }

    private static string HashOf(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));

    private UpdateInstaller Create(
        RecordingInstallerLauncher launcher,
        string? checksumText,
        byte[]? served = null)
    {
        var http = new HttpClient(new StubHttpMessageHandler(new() { [InstallerUrl] = served ?? InstallerBytes }));
        var service = new UpdateService(new StubReleaseSource(Release), "0.3.0", http);
        Dictionary<string, string> texts = [];
        if (checksumText is not null)
            texts[InstallerUrl + ".sha256"] = checksumText;
        return new UpdateInstaller(service, new StubHttpTextClient(texts), launcher, _folder);
    }

    [Fact]
    public async Task InstallAsync_VerifiedDownload_StartsInstallerSilently()
    {
        var launcher = new RecordingInstallerLauncher();
        UpdateInstaller installer = Create(launcher, $"{HashOf(InstallerBytes)}  GameScoutSetup-0.4.0.exe\n");

        UpdateInstallOutcome outcome = await installer.InstallAsync(Release);

        Assert.Equal(UpdateInstallOutcome.Started, outcome);
        (string path, string arguments) = Assert.Single(launcher.Launches);
        Assert.Equal(Path.Combine(_folder, "GameScoutSetup-0.4.0.exe"), path);
        Assert.Equal(UpdateInstaller.SilentArguments, arguments);
        Assert.Equal(InstallerBytes, await File.ReadAllBytesAsync(path));
    }

    [Fact]
    public async Task InstallAsync_ChecksumMismatch_DeletesFileAndDoesNotStart()
    {
        var launcher = new RecordingInstallerLauncher();
        UpdateInstaller installer = Create(launcher, HashOf(InstallerBytes), served: Encoding.UTF8.GetBytes("tampered"));

        UpdateInstallOutcome outcome = await installer.InstallAsync(Release);

        Assert.Equal(UpdateInstallOutcome.ChecksumMismatch, outcome);
        Assert.Empty(launcher.Launches);
        Assert.Empty(Directory.EnumerateFiles(_folder));
    }

    [Fact]
    public async Task InstallAsync_NoChecksumFile_DoesNotDownload()
    {
        var launcher = new RecordingInstallerLauncher();
        UpdateInstaller installer = Create(launcher, checksumText: null);

        UpdateInstallOutcome outcome = await installer.InstallAsync(Release);

        Assert.Equal(UpdateInstallOutcome.NoChecksum, outcome);
        Assert.Empty(launcher.Launches);
        Assert.False(Directory.Exists(_folder));
    }

    [Fact]
    public async Task InstallAsync_HttpLink_IsRefused()
    {
        var launcher = new RecordingInstallerLauncher();
        UpdateInstaller installer = Create(launcher, HashOf(InstallerBytes));

        UpdateInstallOutcome outcome = await installer.InstallAsync(Release with { DownloadUrl = "http://example.com/GameScoutSetup-0.4.0.exe" });

        Assert.Equal(UpdateInstallOutcome.InsecureLink, outcome);
        Assert.Empty(launcher.Launches);
    }

    [Fact]
    public async Task InstallAsync_LauncherFails_ReportsLaunchFailed()
    {
        var launcher = new RecordingInstallerLauncher(starts: false);
        UpdateInstaller installer = Create(launcher, HashOf(InstallerBytes));

        Assert.Equal(UpdateInstallOutcome.LaunchFailed, await installer.InstallAsync(Release));
    }

    [Fact]
    public async Task InstallAsync_RemovesOlderDownloads()
    {
        Directory.CreateDirectory(_folder);
        string stale = Path.Combine(_folder, "GameScoutSetup-0.2.0.exe");
        await File.WriteAllTextAsync(stale, "old");
        UpdateInstaller installer = Create(new RecordingInstallerLauncher(), HashOf(InstallerBytes));

        await installer.InstallAsync(Release);

        Assert.False(File.Exists(stale));
    }

    [Theory]
    [InlineData("ABCDEF0123456789abcdef0123456789ABCDEF0123456789abcdef0123456789  file.exe")]
    [InlineData("abcdef0123456789abcdef0123456789abcdef0123456789abcdef0123456789")]
    public void Sha256Checksum_Parse_ReadsHashInLowerCase(string text)
        => Assert.Equal("abcdef0123456789abcdef0123456789abcdef0123456789abcdef0123456789", Sha256Checksum.Parse(text));

    [Fact]
    public void Sha256Checksum_Parse_NoHash_ReturnsNull()
        => Assert.Null(Sha256Checksum.Parse("not a checksum"));

    [Theory]
    [InlineData("GameScoutSetup-0.4.0.exe", true)]
    [InlineData("GameScoutSetup-0.4.0.exe.sha256", false)]
    [InlineData("Other-0.4.0.exe", false)]
    public void IsInstallerAsset_MatchesOnlyTheInstaller(string name, bool expected)
        => Assert.Equal(expected, GameScoutReleases.IsInstallerAsset(name));

    [Theory]
    [InlineData("v0.4.0", "0.3.0", true)]
    [InlineData("v0.3.0", "0.3.0", false)]
    [InlineData("v0.2.9", "0.3.0", false)]
    public async Task UpdateService_ReportsOnlyNewerReleases(string tag, string current, bool expectUpdate)
    {
        var release = new ReleaseInfo(ReleaseVersion.Parse(tag)!, tag, InstallerUrl, string.Empty);
        using var http = new HttpClient();
        var service = new UpdateService(new StubReleaseSource(release), current, http);

        ReleaseInfo? found = await service.CheckForUpdateAsync();

        Assert.Equal(expectUpdate, found is not null);
    }
}
