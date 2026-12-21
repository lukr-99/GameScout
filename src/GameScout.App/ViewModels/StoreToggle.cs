using GameScout.Core.Filtering;
using DotNetLib.Core.Mvvm;

namespace GameScout.App.ViewModels;

/// <summary>One store's on/off switch on the settings page.</summary>
public sealed class StoreToggle : ObservableObject
{
    private readonly Action<StoreToggle> _changed;
    private bool _isOn;

    /// <summary>Initializes the switch.</summary>
    /// <param name="option">The store it controls.</param>
    /// <param name="isOn">Whether the store is shown now.</param>
    /// <param name="changed">Called after the user flips it.</param>
    public StoreToggle(StoreOption option, bool isOn, Action<StoreToggle> changed)
    {
        Option = option ?? throw new ArgumentNullException(nameof(option));
        _isOn = isOn;
        _changed = changed ?? throw new ArgumentNullException(nameof(changed));
    }

    /// <summary>The store it controls.</summary>
    public StoreOption Option { get; }

    /// <summary>The store's name.</summary>
    public string Label => Option.DisplayName;

    /// <summary>Whether games from the store are shown.</summary>
    public bool IsOn
    {
        get => _isOn;
        set
        {
            if (SetProperty(ref _isOn, value))
                _changed(this);
        }
    }
}
