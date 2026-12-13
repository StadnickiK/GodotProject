using System;
using Godot;

/// <summary>Controls and persists audio settings for the Audio tab.</summary>
public partial class AudioSettings : VBoxContainer
{
    private HSlider _volumeSlider = null!;
    private float _volume = 0.8f;
    private float _defaultVolume = 0.8f;

    public event Action? SettingsChanged;

    public override void _Ready()
    {
        _volumeSlider = GetNode<HSlider>("VolumeRow/VolumeSlider");
        GetNode<Button>("VolumeRow/ResetVolumeButton").Pressed += ResetVolume;
        _volumeSlider.ValueChanged += OnVolumeChanged;
    }

    public void LoadSettings(ConfigFile defaults, ConfigFile savedSettings)
    {
        _defaultVolume = Mathf.Clamp((float)defaults.GetValue("audio", "master_volume", 0.8f), 0.0f, 1.0f);
        Variant value = savedSettings.HasSectionKey("audio", "master_volume")
            ? savedSettings.GetValue("audio", "master_volume")
            : _defaultVolume;
        _volume = Mathf.Clamp((float)value, 0.0f, 1.0f);
        _volumeSlider.Value = _volume * 100.0;
        ApplyVolume();
    }

    public void SaveSettings(ConfigFile config)
    {
        config.SetValue("audio", "master_volume", _volume);
    }

    private void OnVolumeChanged(double value)
    {
        _volume = (float)(value / 100.0);
        ApplyVolume();
        SettingsChanged?.Invoke();
    }

    private void ResetVolume()
    {
        _volumeSlider.Value = _defaultVolume * 100.0;
        _volume = _defaultVolume;
        ApplyVolume();
        SettingsChanged?.Invoke();
    }

    private void ApplyVolume()
    {
        int masterBus = AudioServer.GetBusIndex("Master");
        if (masterBus < 0)
            return;

        AudioServer.SetBusVolumeDb(masterBus, Mathf.LinearToDb(Mathf.Max(_volume, 0.0001f)));
        AudioServer.SetBusMute(masterBus, _volume <= 0.001f);
    }
}
