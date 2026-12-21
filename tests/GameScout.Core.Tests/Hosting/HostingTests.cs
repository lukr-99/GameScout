using GameScout.Core.Hosting;

namespace GameScout.Core.Tests.Hosting;

public sealed class HostingTests
{
    [Fact]
    public void Parse_TrayAndSettings_ReadsBoth()
    {
        StartupOptions options = StartupOptions.Parse(["--TRAY", "--settings", @"C:\temp\s.json"]);

        Assert.True(options.StartInTray);
        Assert.Equal(@"C:\temp\s.json", options.SettingsPath);
    }

    [Fact]
    public void Parse_SettingsWithoutPath_IsIgnored()
        => Assert.Null(StartupOptions.Parse(["--settings"]).SettingsPath);

    [Fact]
    public void Parse_Nothing_IsWindowModeWithRealSettings()
        => Assert.Equal(new StartupOptions(false, null), StartupOptions.Parse([]));

    [Theory]
    [InlineData(0, "No free games right now")]
    [InlineData(1, "1 free game to grab")]
    [InlineData(4, "4 free games to grab")]
    public void FreeLine_Counts(int count, string expected)
        => Assert.Equal(expected, ScoutSummary.FreeLine(count));

    [Fact]
    public void ToolTip_MentionsWatchlistMatches()
        => Assert.Equal(
            "GameScout 0.4.0\n2 free games to grab\n1 from your watchlist",
            ScoutSummary.ToolTip("GameScout 0.4.0", 2, 1));

    [Fact]
    public void ToolTip_BeforeFirstScan_SaysScanning()
        => Assert.EndsWith("Scanning...", ScoutSummary.ToolTip("GameScout 0.4.0", null, 0), StringComparison.Ordinal);

    [Fact]
    public void ToolTip_StaysWithinWindowsLimit()
        => Assert.True(ScoutSummary.ToolTip(new string('x', 200), 1, 1).Length <= 127);
}
