using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using ClientPlugin.Settings;
using ClientPlugin.Settings.Elements;

namespace ClientPlugin;

public class Config : INotifyPropertyChanged
{
    #region Options

    private bool enabled = true;
    private float delaySeconds = 1f;

    #endregion

    #region User interface

    public readonly string Title = "Start Paused";

    [Separator("Pause on load")]
    [Checkbox(description: "Pause the game once a world finishes loading. Only works in Offline worlds.")]
    public bool Enabled
    {
        get => enabled;
        set => SetField(ref enabled, value);
    }

    [Slider(
        0f,
        10f,
        0.5f,
        SliderAttribute.SliderType.Float,
        description: "How long to wait after the world reports it is ready, so the last bits can stream in",
        unit: "s",
        enabledBy: nameof(Enabled)
    )]
    public float DelaySeconds
    {
        get => delaySeconds;
        set => SetField(ref delaySeconds, value);
    }

    #endregion

    #region Property change notification boilerplate

    public static readonly Config Default = new Config();
    public static readonly Config Current = ConfigStorage.Load();

    public event PropertyChangedEventHandler PropertyChanged;

    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    private bool SetField<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    #endregion
}
