using System.Windows;
using DotNetLib.Tray;
using GameScout.Core.Settings;

namespace GameScout.App.Theming;

/// <summary>
/// Applies the theme the user chose: the kit's <see cref="TrayThemeApplier"/> sets the semantic
/// Tray.* brushes (and follows Windows in System mode), this class swaps GameScout's own extra
/// tokens with it and re-tints the title bar of every window it tracks.
/// </summary>
public sealed class ThemeService : IDisposable
{
    private static readonly Uri LightExtras = new("pack://application:,,,/GameScout;component/Themes/Extras.Light.xaml");
    private static readonly Uri DarkExtras = new("pack://application:,,,/GameScout;component/Themes/Extras.Dark.xaml");

    private readonly ResourceDictionary _resources;
    private readonly TrayThemeApplier _applier;
    private readonly List<(Window Window, WindowChromeThemer Themer)> _windows = [];
    private ResourceDictionary? _extras;

    /// <summary>Initializes the service over the application's resources.</summary>
    /// <param name="resources">The application resources (already merged with the kit).</param>
    public ThemeService(ResourceDictionary resources)
    {
        _resources = resources ?? throw new ArgumentNullException(nameof(resources));
        _applier = new TrayThemeApplier(resources, TrayThemeApplier.WindowsAppsUseDark, GameScoutPalettes.Light, GameScoutPalettes.Dark);
        _applier.Applied += OnApplied;
    }

    /// <summary>Raised after every apply, including when Windows switches in System mode.</summary>
    public event EventHandler? Applied;

    /// <summary>Whether the theme in effect is dark.</summary>
    public bool IsDark => _applier.IsDark;

    /// <summary>Gives a dialog the theme (the kit's dialogs take this as their <c>prepare</c>).</summary>
    public Action<Window> Attach => _applier.Attach;

    /// <summary>Applies a persisted theme value (System, Light or Dark).</summary>
    /// <param name="theme">The value from <see cref="GameScoutSettings.Theme"/>.</param>
    public void Apply(string theme) => _applier.Apply(Map(theme));

    /// <summary>Maps a persisted theme value to the kit's mode.</summary>
    /// <param name="theme">System, Light or Dark (anything else means System).</param>
    public static TrayThemeMode Map(string? theme) => GameScoutSettings.NormalizeTheme(theme) switch
    {
        GameScoutSettings.ThemeLight => TrayThemeMode.Light,
        GameScoutSettings.ThemeDark => TrayThemeMode.Dark,
        _ => TrayThemeMode.System,
    };

    /// <summary>
    /// Gives a window the theme and keeps its native title bar in step with every later change,
    /// until it closes.
    /// </summary>
    /// <param name="window">A window of the app.</param>
    public void Track(Window window)
    {
        ArgumentNullException.ThrowIfNull(window);
        _applier.Attach(window);
        var themer = new WindowChromeThemer(window);
        _windows.Add((window, themer));
        window.SourceInitialized += (_, _) => themer.Apply(IsDark);
        window.Closed += (_, _) => _windows.RemoveAll(entry => entry.Window == window);
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        _applier.Applied -= OnApplied;
        _applier.Dispose();
    }

    private void OnApplied(object? sender, EventArgs e)
    {
        var extras = new ResourceDictionary { Source = IsDark ? DarkExtras : LightExtras };
        if (_extras is not null)
            _resources.MergedDictionaries.Remove(_extras);
        _resources.MergedDictionaries.Add(extras);
        _extras = extras;

        foreach ((_, WindowChromeThemer themer) in _windows)
            themer.Apply(IsDark);

        Applied?.Invoke(this, EventArgs.Empty);
    }
}
