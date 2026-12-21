namespace GameScout.Core.Updating;

/// <summary>Where the update check and install stand, for the tray and the settings page.</summary>
public enum UpdateState
{
    /// <summary>Nothing checked yet.</summary>
    Idle = 0,

    /// <summary>Asking GitHub for the latest release.</summary>
    Checking,

    /// <summary>No newer release was found.</summary>
    UpToDate,

    /// <summary>A newer release is ready to install.</summary>
    Available,

    /// <summary>Downloading and checking the installer.</summary>
    Installing,

    /// <summary>The installer is running; the app is about to exit.</summary>
    Started,

    /// <summary>The last install attempt failed; the manual download still works.</summary>
    Failed,
}
