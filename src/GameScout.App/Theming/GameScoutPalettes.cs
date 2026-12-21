using System.Windows.Media;
using DotNetLib.Tray;

namespace GameScout.App.Theming;

/// <summary>
/// GameScout's light and dark palettes for the kit's semantic tokens: cool grey surfaces with a blue
/// accent. Text pairs keep WCAG AA (4.5 to 1) on their backgrounds.
/// </summary>
public static class GameScoutPalettes
{
    /// <summary>The light palette.</summary>
    public static TrayPalette Light { get; } = new(
        Background: Color.FromRgb(0xF4, 0xF5, 0xF7),
        Surface: Color.FromRgb(0xFF, 0xFF, 0xFF),
        SurfaceRaised: Color.FromRgb(0xFF, 0xFF, 0xFF),
        TextPrimary: Color.FromRgb(0x1B, 0x1F, 0x27),
        TextSecondary: Color.FromRgb(0x4A, 0x51, 0x5E),
        Border: Color.FromRgb(0xD3, 0xD8, 0xE0),
        Primary: Color.FromRgb(0x2F, 0x5F, 0xE0),
        OnPrimary: Color.FromRgb(0xFF, 0xFF, 0xFF),
        Danger: Color.FromRgb(0xB4, 0x23, 0x18),
        Success: Color.FromRgb(0x1A, 0x7A, 0x3A),
        Warning: Color.FromRgb(0x9A, 0x5B, 0x00),
        Focus: Color.FromRgb(0x2F, 0x5F, 0xE0));

    /// <summary>The dark palette.</summary>
    public static TrayPalette Dark { get; } = new(
        Background: Color.FromRgb(0x15, 0x18, 0x1E),
        Surface: Color.FromRgb(0x1E, 0x23, 0x2B),
        SurfaceRaised: Color.FromRgb(0x28, 0x30, 0x3A),
        TextPrimary: Color.FromRgb(0xF2, 0xF4, 0xF8),
        TextSecondary: Color.FromRgb(0xB7, 0xC0, 0xCD),
        Border: Color.FromRgb(0x3A, 0x42, 0x4E),
        Primary: Color.FromRgb(0x6B, 0x93, 0xF7),
        OnPrimary: Color.FromRgb(0x0E, 0x11, 0x16),
        Danger: Color.FromRgb(0xFF, 0x8A, 0x80),
        Success: Color.FromRgb(0x4A, 0xC8, 0x6E),
        Warning: Color.FromRgb(0xF0, 0xB4, 0x29),
        Focus: Color.FromRgb(0x6B, 0x93, 0xF7));
}
