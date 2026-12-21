using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace GameScout.Core.Updating;

/// <summary>Reads a published SHA-256 checksum and checks a file against it.</summary>
public static partial class Sha256Checksum
{
    /// <summary>
    /// Finds the hash in a checksum file: the first run of 64 hex digits, as written by
    /// <c>sha256sum</c> ("hash  file name") or as the bare hash.
    /// </summary>
    /// <param name="text">The checksum file's text.</param>
    /// <returns>The hash in lower case, or null when there is none.</returns>
    public static string? Parse(string? text)
    {
        Match match = HashPattern().Match(text ?? string.Empty);
        return match.Success ? match.Value.ToLowerInvariant() : null;
    }

    /// <summary>Computes a file's SHA-256 hash in lower-case hex.</summary>
    /// <param name="path">The file.</param>
    /// <param name="cancellationToken">Token used to cancel the read.</param>
    public static async Task<string> ComputeAsync(string path, CancellationToken cancellationToken = default)
    {
        await using FileStream file = File.OpenRead(path);
        byte[] hash = await SHA256.HashDataAsync(file, cancellationToken).ConfigureAwait(false);
        return Convert.ToHexStringLower(hash);
    }

    [GeneratedRegex(@"(?<![0-9A-Fa-f])[0-9A-Fa-f]{64}(?![0-9A-Fa-f])")]
    private static partial Regex HashPattern();
}
