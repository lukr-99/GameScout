using DotNetLib.Core.Updating;
using GameScout.Core.Abstractions;

namespace GameScout.Core.Updating;

/// <summary>
/// Installs a newer release: downloads the installer to a private folder, checks it against the
/// SHA-256 published next to it, and starts it quietly. Discovery and the version check stay with
/// dotnetlib's <see cref="UpdateService"/>; this class adds the verified download and the launch.
/// </summary>
public sealed class UpdateInstaller
{
    /// <summary>
    /// Inno Setup arguments: a small progress window and no questions. The installer closes the
    /// running app if needed and starts it again when it is done.
    /// </summary>
    public const string SilentArguments = "/SILENT /SUPPRESSMSGBOXES /NORESTART /SP-";

    private readonly UpdateService _updates;
    private readonly IHttpTextClient _http;
    private readonly IInstallerLauncher _launcher;
    private readonly string _downloadDirectory;

    /// <summary>Initializes a new <see cref="UpdateInstaller"/>.</summary>
    /// <param name="updates">dotnetlib's update service, which downloads the installer.</param>
    /// <param name="http">Transport used to fetch the checksum file.</param>
    /// <param name="launcher">Starts the verified installer.</param>
    /// <param name="downloadDirectory">A folder only this user can write, emptied before each download.</param>
    public UpdateInstaller(UpdateService updates, IHttpTextClient http, IInstallerLauncher launcher, string downloadDirectory)
    {
        _updates = updates ?? throw new ArgumentNullException(nameof(updates));
        _http = http ?? throw new ArgumentNullException(nameof(http));
        _launcher = launcher ?? throw new ArgumentNullException(nameof(launcher));
        ArgumentException.ThrowIfNullOrWhiteSpace(downloadDirectory);
        _downloadDirectory = downloadDirectory;
    }

    /// <summary>Downloads, verifies and starts the installer of <paramref name="release"/>.</summary>
    /// <param name="release">A newer release from <see cref="UpdateService.CheckForUpdateAsync"/>.</param>
    /// <param name="cancellationToken">Token used to cancel the download.</param>
    /// <returns>How it ended. Only <see cref="UpdateInstallOutcome.Started"/> means the app should exit.</returns>
    public async Task<UpdateInstallOutcome> InstallAsync(ReleaseInfo release, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(release);

        if (!Uri.TryCreate(release.DownloadUrl, UriKind.Absolute, out Uri? link) || link.Scheme != Uri.UriSchemeHttps)
            return UpdateInstallOutcome.InsecureLink;

        string? expected = await TryReadChecksumAsync(release, cancellationToken).ConfigureAwait(false);
        if (expected is null)
            return UpdateInstallOutcome.NoChecksum;

        string fileName = Path.GetFileName(link.LocalPath);
        if (string.IsNullOrWhiteSpace(fileName))
            fileName = $"GameScoutSetup-{release.Version}.exe";
        string installerPath = Path.Combine(_downloadDirectory, fileName);

        try
        {
            ClearDownloadDirectory();
            await _updates.DownloadAsync(release, installerPath, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is HttpRequestException or IOException or UnauthorizedAccessException or OperationCanceledException)
        {
            TryDelete(installerPath);
            return UpdateInstallOutcome.DownloadFailed;
        }

        string actual;
        try
        {
            actual = await Sha256Checksum.ComputeAsync(installerPath, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or OperationCanceledException)
        {
            TryDelete(installerPath);
            return UpdateInstallOutcome.DownloadFailed;
        }

        if (!string.Equals(actual, expected, StringComparison.Ordinal))
        {
            TryDelete(installerPath);
            return UpdateInstallOutcome.ChecksumMismatch;
        }

        return _launcher.TryStart(installerPath, SilentArguments)
            ? UpdateInstallOutcome.Started
            : UpdateInstallOutcome.LaunchFailed;
    }

    private async Task<string?> TryReadChecksumAsync(ReleaseInfo release, CancellationToken cancellationToken)
    {
        try
        {
            string text = await _http
                .GetStringAsync(release.DownloadUrl + GameScoutReleases.ChecksumSuffix, cancellationToken)
                .ConfigureAwait(false);
            return Sha256Checksum.Parse(text);
        }
        catch (HttpRequestException)
        {
            return null;
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return null; // Timed out.
        }
    }

    private void ClearDownloadDirectory()
    {
        Directory.CreateDirectory(_downloadDirectory);
        foreach (string old in Directory.EnumerateFiles(_downloadDirectory))
            TryDelete(old);
    }

    private static void TryDelete(string path)
    {
        try
        {
            if (File.Exists(path))
                File.Delete(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // A locked leftover is harmless: the next download clears the folder again.
        }
    }
}
