namespace GameScout.Core.Updating;

/// <summary>Where GameScout's releases live and which file in a release is the installer.</summary>
public static class GameScoutReleases
{
    /// <summary>The GitHub owner of the release repository.</summary>
    public const string Owner = "lukr-99";

    /// <summary>The GitHub repository that publishes the releases.</summary>
    public const string Repository = "GameScout";

    /// <summary>The page with every release: the manual update path.</summary>
    public const string ReleasesPageUrl = "https://github.com/lukr-99/GameScout/releases";

    /// <summary>The file name ending of the checksum published next to the installer.</summary>
    public const string ChecksumSuffix = ".sha256";

    /// <summary>Whether a release file is the GameScout installer (<c>GameScoutSetup-X.Y.Z.exe</c>).</summary>
    /// <param name="assetName">The release file's name.</param>
    public static bool IsInstallerAsset(string assetName)
        => assetName is not null &&
           assetName.StartsWith("GameScoutSetup-", StringComparison.OrdinalIgnoreCase) &&
           assetName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase);
}
