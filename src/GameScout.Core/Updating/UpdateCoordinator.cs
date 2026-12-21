using DotNetLib.Core.Updating;

namespace GameScout.Core.Updating;

/// <summary>
/// The update flow the tray menu and the settings page share: check, then install on the user's
/// word. It holds the state and the words to show, and has no UI types, so it is unit-tested.
/// </summary>
public sealed class UpdateCoordinator
{
    private readonly UpdateService _updates;
    private readonly UpdateInstaller _installer;
    private readonly TimeProvider _time;

    /// <summary>Initializes a new <see cref="UpdateCoordinator"/>.</summary>
    /// <param name="updates">dotnetlib's update service (discovery and version check).</param>
    /// <param name="installer">Downloads, verifies and starts the installer.</param>
    /// <param name="time">Clock for "last checked".</param>
    /// <param name="isDevBuild">
    /// A local -dev build never installs a release over itself; it can still check.
    /// </param>
    public UpdateCoordinator(UpdateService updates, UpdateInstaller installer, TimeProvider time, bool isDevBuild)
    {
        _updates = updates ?? throw new ArgumentNullException(nameof(updates));
        _installer = installer ?? throw new ArgumentNullException(nameof(installer));
        _time = time ?? throw new ArgumentNullException(nameof(time));
        IsDevBuild = isDevBuild;
    }

    /// <summary>Raised after every state change, on the thread that made it.</summary>
    public event EventHandler? Changed;

    /// <summary>The current state.</summary>
    public UpdateState State { get; private set; }

    /// <summary>The newer release, once one was found.</summary>
    public ReleaseInfo? Available { get; private set; }

    /// <summary>When the last check finished, if any.</summary>
    public DateTimeOffset? LastChecked { get; private set; }

    /// <summary>Whether this is a local -dev build, which never installs over itself.</summary>
    public bool IsDevBuild { get; }

    /// <summary>The running version.</summary>
    public string CurrentVersion => _updates.CurrentVersion;

    /// <summary>Whether Install can run now.</summary>
    public bool CanInstall => Available is not null && !IsDevBuild && State is UpdateState.Available or UpdateState.Failed;

    /// <summary>Whether a check or an install is running.</summary>
    public bool IsBusy => State is UpdateState.Checking or UpdateState.Installing;

    /// <summary>One line for the settings page and the log.</summary>
    public string StatusText => State switch
    {
        UpdateState.Checking => "Checking for a new version...",
        UpdateState.UpToDate => "You have the latest version.",
        UpdateState.Available when IsDevBuild => $"Version {Available?.Version} is out. Dev builds do not install it.",
        UpdateState.Available => $"Version {Available?.Version} is ready to install.",
        UpdateState.Installing => "Downloading and checking the update...",
        UpdateState.Started => "Installing. GameScout restarts when it is done.",
        UpdateState.Failed => FailureText,
        _ => "Not checked yet.",
    };

    /// <summary>The label of the tray item that installs the update, or null when there is none.</summary>
    public string? MenuLabel => CanInstall ? $"Install update {Available!.Version}" : null;

    private string FailureText { get; set; } = "The update did not install.";

    /// <summary>Asks for the latest release. Never throws for an unreachable or empty feed.</summary>
    /// <param name="cancellationToken">Token used to cancel the request.</param>
    /// <returns>The newer release, or null.</returns>
    public async Task<ReleaseInfo?> CheckAsync(CancellationToken cancellationToken = default)
    {
        if (IsBusy)
            return Available;

        SetState(UpdateState.Checking);
        ReleaseInfo? found = await _updates.CheckForUpdateAsync(cancellationToken).ConfigureAwait(true);
        LastChecked = _time.GetUtcNow();
        Available = found;
        SetState(found is null ? UpdateState.UpToDate : UpdateState.Available);
        return found;
    }

    /// <summary>
    /// Downloads, verifies and starts the installer of <see cref="Available"/>. When it returns
    /// <see langword="true"/> the installer runs and the host must exit so it can replace the files.
    /// </summary>
    /// <param name="cancellationToken">Token used to cancel the download.</param>
    public async Task<bool> InstallAsync(CancellationToken cancellationToken = default)
    {
        if (!CanInstall || Available is null)
            return false;

        SetState(UpdateState.Installing);
        UpdateInstallOutcome outcome = await _installer.InstallAsync(Available, cancellationToken).ConfigureAwait(true);
        if (outcome == UpdateInstallOutcome.Started)
        {
            SetState(UpdateState.Started);
            return true;
        }

        FailureText = outcome switch
        {
            UpdateInstallOutcome.NoChecksum => "This release has no checksum, so it was not installed. Use the release page.",
            UpdateInstallOutcome.ChecksumMismatch => "The download did not match its checksum and was deleted. Try again.",
            UpdateInstallOutcome.DownloadFailed => "The download failed. Check the connection and try again.",
            UpdateInstallOutcome.LaunchFailed => "Windows did not start the installer. Try again, or use the release page.",
            UpdateInstallOutcome.InsecureLink => "The download link is not secure, so it was not used. Use the release page.",
            _ => "The update did not install.",
        };
        SetState(UpdateState.Failed);
        return false;
    }

    private void SetState(UpdateState state)
    {
        State = state;
        Changed?.Invoke(this, EventArgs.Empty);
    }
}
