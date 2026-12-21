namespace GameScout.Core.Updating;

/// <summary>How an attempt to install an update ended.</summary>
public enum UpdateInstallOutcome
{
    /// <summary>The verified installer is running. The app should exit so it can replace the files.</summary>
    Started = 0,

    /// <summary>The release has no HTTPS installer link, so nothing was downloaded.</summary>
    InsecureLink,

    /// <summary>The release has no checksum file, so the download cannot be verified.</summary>
    NoChecksum,

    /// <summary>The download failed (offline, cancelled half way, disk full, ...).</summary>
    DownloadFailed,

    /// <summary>The downloaded file did not match its checksum and was deleted.</summary>
    ChecksumMismatch,

    /// <summary>Windows did not start the installer.</summary>
    LaunchFailed,
}
