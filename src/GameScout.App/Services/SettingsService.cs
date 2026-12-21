using System.IO;
using GameScout.Core.Settings;

namespace GameScout.App.Services;

/// <summary>
/// Owns the settings for the running app. Every change saves at once (the settings page has no Save
/// button) and raises <see cref="Changed"/>, so the theme, filters and region follow immediately.
/// </summary>
public sealed class SettingsService
{
    private readonly JsonGameScoutSettingsStore _store;

    /// <summary>Initializes the service and loads the current settings from disk.</summary>
    /// <param name="store">JSON settings store.</param>
    public SettingsService(JsonGameScoutSettingsStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        Current = store.Load();
    }

    /// <summary>Raised after a change was saved, with the settings before it.</summary>
    public event EventHandler<GameScoutSettings>? Changed;

    /// <summary>The settings in effect.</summary>
    public GameScoutSettings Current { get; private set; }

    /// <summary>The settings file.</summary>
    public string FilePath => _store.FilePath;

    /// <summary>Applies <paramref name="change"/> to the current settings and saves the result.</summary>
    /// <param name="change">Returns the new settings from the current ones.</param>
    /// <returns>Null when saved, else the error to show in place of the hint.</returns>
    public string? Update(Func<GameScoutSettings, GameScoutSettings> change)
    {
        ArgumentNullException.ThrowIfNull(change);
        GameScoutSettings before = Current;
        GameScoutSettings after = change(before);
        if (after == before)
            return null;

        try
        {
            _store.Save(after);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            return $"Could not save: {ex.Message}";
        }

        Current = _store.Load();
        Changed?.Invoke(this, before);
        return null;
    }
}
