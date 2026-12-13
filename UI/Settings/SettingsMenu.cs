using System.Diagnostics.Contracts;
using Godot;

/// <summary>Coordinates the settings tabs and shared settings file.</summary>
public partial class SettingsMenu : Control
{
    [Export]
    private string SettingsPath = "user://settings.cfg";
    [Export]
    private string DefaultsPath = "res://config/audio_video.cfg";

    private AudioSettings _audioSettings = null!;
    private VideoSettings _videoSettings = null!;
    private KeyBindingsSettings _keyBindingsSettings = null!;
    private Button _saveButton = null!;
    private ConfigFile _defaults = null!;
    private ConfigFile _savedSettings = null!;

    public delegate void UiThemeChangedEventHandler(Theme theme, float scale);

    public event UiThemeChangedEventHandler UiThemeChanged;

    public override void _Ready()
    {
        _audioSettings = GetNode<AudioSettings>("CenterContainer/Panel/Content/Tabs/Audio");
        _videoSettings = GetNode<VideoSettings>("CenterContainer/Panel/Content/Tabs/Video");
        _keyBindingsSettings = GetNode<KeyBindingsSettings>("CenterContainer/Panel/Content/Tabs/Key Bindings");

        _defaults = new ConfigFile();
        Error defaultsError = _defaults.Load(DefaultsPath);
        if (defaultsError != Error.Ok)
            GD.PushWarning($"Could not load settings defaults: {defaultsError}");

        _savedSettings = new ConfigFile();
        _savedSettings.Load(SettingsPath);
        _audioSettings.LoadSettings(_defaults, _savedSettings);
        _videoSettings.LoadSettings(_defaults, _savedSettings);
        _keyBindingsSettings.LoadSettings(_savedSettings);
        _videoSettings.UiThemeChanged += ApplyUiTheme;
        _videoSettings.ApplyCurrentTheme();

        _audioSettings.SettingsChanged += MarkSettingsChanged;
        _videoSettings.SettingsChanged += MarkSettingsChanged;
        _keyBindingsSettings.SettingsChanged += MarkSettingsChanged;

        _saveButton = GetNode<Button>("%SaveButton");
        _saveButton.Disabled = true;
        _saveButton.Pressed += SaveSettings;
        GetNode<Button>("%CloseButton").Pressed += CloseSettings;

        var resetDialog = GetNode<ConfirmationDialog>("%ResetConfirmDialog");
        GetNode<Button>("%ResetButton").Pressed += () => resetDialog.PopupCentered();
        resetDialog.Confirmed += ResetToDefaults;
    }

    private void MarkSettingsChanged()
    {
        _saveButton.Disabled = false;
    }

    private void CloseSettings()
    {
        _audioSettings.LoadSettings(_defaults, _savedSettings);
        _videoSettings.LoadSettings(_defaults, _savedSettings);
        _keyBindingsSettings.LoadSettings(_savedSettings);
        _videoSettings.ApplyCurrentTheme();
        _saveButton.Disabled = true;
        Hide();
    }

    private void ResetToDefaults()
    {
        var emptySettings = new ConfigFile();
        _audioSettings.LoadSettings(_defaults, emptySettings);
        _videoSettings.LoadSettings(_defaults, emptySettings);
        _keyBindingsSettings.LoadSettings(emptySettings);
        _videoSettings.ApplyCurrentTheme();
        MarkSettingsChanged();
    }

    private void ApplyUiTheme(string themePath)
    {
        var panel = GetNode<Control>("CenterContainer/Panel");
        var content = GetNode<Control>("CenterContainer/Panel/Content");
        Theme resolutionTheme = GD.Load<Theme>(themePath);
        if (resolutionTheme != null)
        {
            // content.Theme = resolutionTheme;
            float scale = Mathf.Max(resolutionTheme.DefaultBaseScale, 1.0f);
            UiThemeChanged?.Invoke(resolutionTheme, scale);
            panel.CustomMinimumSize = new Vector2(640, 400) * scale;
            content.CustomMinimumSize = new Vector2(560, 0) * scale;
        }
        else
            GD.PushWarning($"Could not load UI theme: {themePath}");
        panel.Scale = Vector2.One;
    }

    private void SaveSettings()
    {
        var config = new ConfigFile();
        config.Load(SettingsPath);
        _audioSettings.SaveSettings(config);
        _videoSettings.SaveSettings(config);
        _keyBindingsSettings.SaveSettings(config);

        Error error = config.Save(SettingsPath);
        if (error != Error.Ok)
            GD.PushWarning($"Could not save settings: {error}");
        else
        {
            _savedSettings = new ConfigFile();
            _savedSettings.Load(SettingsPath);
            _saveButton.Disabled = true;
        }
    }
}
