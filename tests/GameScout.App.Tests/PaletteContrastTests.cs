using System.Windows.Media;
using DotNetLib.Tray;
using GameScout.App.Theming;

namespace GameScout.App.Tests;

public sealed class PaletteContrastTests
{
    public static TheoryData<string> Modes => ["Light", "Dark"];

    private static TrayPalette For(string mode) => mode == "Dark" ? GameScoutPalettes.Dark : GameScoutPalettes.Light;

    [Theory]
    [MemberData(nameof(Modes))]
    public void TextPairs_MeetWcagAa(string mode)
    {
        TrayPalette p = For(mode);
        (string Name, Color Text, Color Back)[] pairs =
        [
            ("primary on background", p.TextPrimary, p.Background),
            ("primary on surface", p.TextPrimary, p.Surface),
            ("secondary on background", p.TextSecondary, p.Background),
            ("secondary on surface", p.TextSecondary, p.Surface),
            ("on-primary on primary", p.OnPrimary, p.Primary),
        ];

        string[] failures = [.. pairs
            .Where(pair => TrayColors.Contrast(pair.Text, pair.Back) < 4.5)
            .Select(pair => $"{pair.Name}: {TrayColors.Contrast(pair.Text, pair.Back):0.00}")];
        Assert.Empty(failures);
    }

    [Theory]
    [MemberData(nameof(Modes))]
    public void StatusAndFocus_MeetThreeToOne(string mode)
    {
        TrayPalette p = For(mode);
        Color[] colors = [p.Primary, p.Danger, p.Success, p.Warning, p.Focus];

        Assert.All(colors, color => Assert.True(TrayColors.Contrast(color, p.Background) >= 3.0, color.ToString(System.Globalization.CultureInfo.InvariantCulture)));
    }
}
