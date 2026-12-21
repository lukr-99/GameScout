namespace GameScout.Core.Hosting;

/// <summary>The command line the app understands.</summary>
/// <param name="StartInTray">Start hidden in the tray (<c>--tray</c>, used by the Windows sign-in entry).</param>
/// <param name="SettingsPath">
/// A settings file to use instead of the real one (<c>--settings &lt;path&gt;</c>), so a smoke test
/// never touches the user's data. Null for the default path.
/// </param>
public sealed record StartupOptions(bool StartInTray, string? SettingsPath)
{
    /// <summary>The argument that starts the app hidden in the tray.</summary>
    public const string TrayArgument = "--tray";

    /// <summary>The argument followed by a scratch settings path.</summary>
    public const string SettingsArgument = "--settings";

    /// <summary>Reads the arguments; unknown ones are ignored.</summary>
    /// <param name="args">The process arguments.</param>
    public static StartupOptions Parse(IReadOnlyList<string> args)
    {
        ArgumentNullException.ThrowIfNull(args);
        bool tray = false;
        string? settingsPath = null;
        for (int i = 0; i < args.Count; i++)
        {
            if (string.Equals(args[i], TrayArgument, StringComparison.OrdinalIgnoreCase))
                tray = true;
            else if (string.Equals(args[i], SettingsArgument, StringComparison.OrdinalIgnoreCase) &&
                     i + 1 < args.Count && !string.IsNullOrWhiteSpace(args[i + 1]))
                settingsPath = args[++i];
        }

        return new StartupOptions(tray, settingsPath);
    }
}
