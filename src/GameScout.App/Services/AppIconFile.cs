using System.IO;
using System.Windows;

namespace GameScout.App.Services;

/// <summary>The embedded app icon as the bytes of the whole .ico file, which the tray host takes.</summary>
public static class AppIconFile
{
    private static readonly Uri IconUri = new("pack://application:,,,/Assets/gamescout.ico");

    /// <summary>Reads the icon, or returns null when the resource cannot be read.</summary>
    public static byte[]? Load()
    {
        try
        {
            System.Windows.Resources.StreamResourceInfo? info = Application.GetResourceStream(IconUri);
            if (info is null)
                return null;

            using Stream stream = info.Stream;
            using var copy = new MemoryStream();
            stream.CopyTo(copy);
            return copy.ToArray();
        }
        catch (IOException)
        {
            return null;
        }
    }
}
