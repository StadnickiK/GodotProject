using System;
using System.Collections.Generic;
using System.IO;
using Godot;

/// <summary>Controls and persists display settings for the Video tab.</summary>
public partial class VideoSettings : VBoxContainer
{
    private enum DisplayMode
    {
        Fullscreen = 0,
        Borderless = 1,
        Windowed = 2
    }

    private const string ThemeDirectory = "res://config/themes";
    private const string DefaultThemeFile = "settings_3840x2160.tres";

    public static readonly Vector2I[] Resolutions =
    {
        new(1280, 720),
        new(1600, 900),
        new(1920, 1080),
        new(2560, 1440),
        new(3840, 2160)
    };

    private readonly List<ThemeOption> _themes = new();
    private readonly List<int> _availableResolutionIndices = new();
    private OptionButton _displayModeDropdown = null!;
    private OptionButton _resolutionDropdown = null!;
    private OptionButton _themeDropdown = null!;
    private Label _activeThemeLabel = null!;
    private SettingsDropdown _displayModeSetting = null!;
    private SettingsDropdown _resolutionSetting = null!;
    private SettingsDropdown _themeSetting = null!;
    private DisplayMode _displayMode = DisplayMode.Borderless;
    private int _resolutionIndex;
    private int _themeIndex = -1;
    private DisplayMode _defaultDisplayMode = DisplayMode.Borderless;
    private int _defaultResolutionIndex;
    private int _defaultThemeIndex = -1;

    public event Action<string>? UiThemeChanged;
    public event Action? SettingsChanged;
    public string UiThemePath => _themeIndex >= 0 && _themeIndex < _themes.Count ? _themes[_themeIndex].Path : "";

    public override void _Ready()
    {
        _displayModeSetting = GetNode<SettingsDropdown>("DisplayModeSetting");
        _resolutionSetting = GetNode<SettingsDropdown>("ResolutionSetting");
        _themeSetting = GetNode<SettingsDropdown>("ThemeSetting");
        _displayModeDropdown = _displayModeSetting.Dropdown;
        _resolutionDropdown = _resolutionSetting.Dropdown;
        _themeDropdown = _themeSetting.Dropdown;
        _activeThemeLabel = GetNode<Label>("ActiveThemeLabel");

        PopulateDisplayModeDropdown();
        PopulateResolutionDropdown();
        PopulateThemeDropdown();
        _displayModeDropdown.ItemSelected += OnDisplayModeSelected;
        _resolutionDropdown.ItemSelected += OnResolutionSelected;
        _themeDropdown.ItemSelected += OnThemeSelected;
        _displayModeSetting.ResetButton.Pressed += ResetDisplayMode;
        _resolutionSetting.ResetButton.Pressed += ResetResolution;
        _themeSetting.ResetButton.Pressed += ResetTheme;
    }

    public void LoadSettings(ConfigFile defaults, ConfigFile savedSettings)
    {
        _defaultDisplayMode = ReadDisplayMode(defaults, DisplayMode.Borderless);
        int configuredDefaultResolution = ReadResolutionIndex(defaults, 0);
        _defaultResolutionIndex = FindNearestAvailableResolution(configuredDefaultResolution);
        string defaultThemeFile = (string)defaults.GetValue("display", "ui_theme", DefaultThemeFile);
        _defaultThemeIndex = FindThemeIndex(defaultThemeFile);
        if (_defaultThemeIndex < 0)
            _defaultThemeIndex = FindDefaultThemeIndex();

        _displayMode = ReadDisplayMode(savedSettings, _defaultDisplayMode);
        _resolutionIndex = FindNearestAvailableResolution(
            ReadResolutionIndex(savedSettings, configuredDefaultResolution));
        _themeIndex = FindThemeIndex(ReadPreferredTheme(defaults, savedSettings));
        if (_themeIndex < 0)
            _themeIndex = FindDefaultThemeIndex();

        _displayModeDropdown.Select((int)_displayMode);
        _resolutionDropdown.Select(FindResolutionOptionIndex(_resolutionIndex));
        if (_themeIndex >= 0)
            _themeDropdown.Select(_themeIndex);
        else
            _themeDropdown.Disabled = true;

        ApplyDisplayMode();
    }

    public void SaveSettings(ConfigFile config)
    {
        config.SetValue("display", "mode", _displayMode switch
        {
            DisplayMode.Fullscreen => "fullscreen",
            DisplayMode.Borderless => "borderless",
            _ => "windowed"
        });
        Vector2I resolution = Resolutions[_resolutionIndex];
        config.SetValue("display", "resolution", $"{resolution.X}x{resolution.Y}");
        if (config.HasSectionKey("display", "resolution_index"))
            config.EraseSectionKey("display", "resolution_index");
        if (config.HasSectionKey("display", "ui_theme_index"))
            config.EraseSectionKey("display", "ui_theme_index");
        if (_themeIndex >= 0 && _themeIndex < _themes.Count)
            config.SetValue("display", "ui_theme", _themes[_themeIndex].FileName);
    }

    private static DisplayMode ReadDisplayMode(ConfigFile config, DisplayMode fallback)
    {
        if (config.HasSectionKey("display", "mode"))
        {
            string value = config.GetValue("display", "mode").ToString().Trim().ToLowerInvariant();
            switch (value)
            {
                case "fullscreen": return DisplayMode.Fullscreen;
                case "borderless": return DisplayMode.Borderless;
                case "windowed": return DisplayMode.Windowed;
                // Accept the old numeric mode values when loading existing user settings.
                default:
                    if (int.TryParse(value, out int legacyIndex))
                        return (DisplayMode)Mathf.Clamp(legacyIndex, 0, 2);
                    break;
            }
        }

        return fallback;
    }

    private static int ReadResolutionIndex(ConfigFile config, int fallback)
    {
        if (config.HasSectionKey("display", "resolution"))
        {
            string value = config.GetValue("display", "resolution").ToString()
                .Trim().ToLowerInvariant().Replace("×", "x").Replace(" ", "");
            for (int i = 0; i < Resolutions.Length; i++)
            {
                if (value == $"{Resolutions[i].X}x{Resolutions[i].Y}")
                    return i;
            }
        }

        // Accept the old numeric resolution index when loading existing user settings.
        if (config.HasSectionKey("display", "resolution_index") &&
            int.TryParse(config.GetValue("display", "resolution_index").ToString(), out int legacyIndex))
            return Mathf.Clamp(legacyIndex, 0, Resolutions.Length - 1);

        return fallback;
    }

    public void ApplyCurrentTheme()
    {
        if (_themeIndex >= 0 && _themeIndex < _themes.Count)
        {
            Vector2I resolution = _themes[_themeIndex].Resolution;
            string resolutionText = resolution.X >= 3840
                ? $"{resolution.X} x {resolution.Y} (4K)"
                : $"{resolution.X} x {resolution.Y}";
            _activeThemeLabel.Text = $"Active UI theme: {resolutionText}";
            UiThemeChanged?.Invoke(_themes[_themeIndex].Path);
        }
        else
        {
            _activeThemeLabel.Text = "Active UI theme: unavailable";
        }
    }

    private void PopulateThemeDropdown()
    {
        DirAccess directory = DirAccess.Open(ThemeDirectory);
        if (directory == null)
        {
            GD.PushWarning($"Could not open UI theme directory: {ThemeDirectory}");
            return;
        }

        foreach (string file in directory.GetFiles())
        {
            if (!file.EndsWith(".tres", StringComparison.OrdinalIgnoreCase))
                continue;

            string stem = Path.GetFileNameWithoutExtension(file);
            if (!TryParseThemeResolution(stem, out Vector2I resolution))
                continue;

            string path = $"{ThemeDirectory}/{file}";
            if (GD.Load<Theme>(path) == null)
                continue;

            _themes.Add(new ThemeOption(file, path, resolution));
        }

        _themes.Sort((left, right) => left.Resolution.X.CompareTo(right.Resolution.X));
        _themeDropdown.Clear();
        for (int i = 0; i < _themes.Count; i++)
        {
            Vector2I resolution = _themes[i].Resolution;
            string title = resolution.X >= 3840
                ? $"{resolution.X} x {resolution.Y} (4K)"
                : $"{resolution.X} x {resolution.Y}";
            _themeDropdown.AddItem(title, i);
        }
    }

    private void PopulateResolutionDropdown()
    {
        _resolutionDropdown.Clear();
        _resolutionDropdown.Disabled = false;
        _availableResolutionIndices.Clear();

        int screen = DisplayServer.WindowGetCurrentScreen();
        Vector2I screenSize = DisplayServer.ScreenGetSize(screen);
        bool canCheckScreenSize = screenSize.X > 0 && screenSize.Y > 0;

        for (int i = 0; i < Resolutions.Length; i++)
        {
            Vector2I resolution = Resolutions[i];
            if (canCheckScreenSize && (resolution.X > screenSize.X || resolution.Y > screenSize.Y))
                continue;

            _availableResolutionIndices.Add(i);
            _resolutionDropdown.AddItem($"{resolution.X} x {resolution.Y}", i);
        }

        // If the display is smaller than every preset, preserve the current size without offering invalid choices.
        if (_availableResolutionIndices.Count == 0)
        {
            _availableResolutionIndices.Add(0);
            _resolutionDropdown.AddItem("Current display", 0);
            _resolutionDropdown.Disabled = true;
            _resolutionSetting.ResetButton.Disabled = true;
        }
    }

    private void PopulateDisplayModeDropdown()
    {
        _displayModeDropdown.Clear();
        _displayModeDropdown.AddItem("Fullscreen", 0);
        _displayModeDropdown.AddItem("Borderless", 1);
        _displayModeDropdown.AddItem("Windowed", 2);
    }

    private int FindNearestAvailableResolution(int requestedIndex)
    {
        if (_availableResolutionIndices.Contains(requestedIndex))
            return requestedIndex;

        Vector2I requested = Resolutions[requestedIndex];
        int nearestIndex = _availableResolutionIndices[0];
        long nearestDistance = long.MaxValue;
        foreach (int candidateIndex in _availableResolutionIndices)
        {
            Vector2I candidate = Resolutions[candidateIndex];
            long dx = requested.X - candidate.X;
            long dy = requested.Y - candidate.Y;
            long distance = dx * dx + dy * dy;
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestIndex = candidateIndex;
            }
        }

        return nearestIndex;
    }

    private int FindResolutionOptionIndex(int resolutionIndex)
    {
        for (int i = 0; i < _resolutionDropdown.ItemCount; i++)
        {
            if (_resolutionDropdown.GetItemId(i) == resolutionIndex)
                return i;
        }

        return 0;
    }

    private static bool TryParseThemeResolution(string fileStem, out Vector2I resolution)
    {
        resolution = Vector2I.Zero;
        const string prefix = "settings_";
        if (!fileStem.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            return false;

        string[] dimensions = fileStem[prefix.Length..].Split('x');
        if (dimensions.Length != 2 ||
            !int.TryParse(dimensions[0], out int width) ||
            !int.TryParse(dimensions[1], out int height))
            return false;

        resolution = new Vector2I(width, height);
        return width > 0 && height > 0;
    }

    private static string ReadPreferredTheme(ConfigFile defaults, ConfigFile savedSettings)
    {
        if (savedSettings.HasSectionKey("display", "ui_theme"))
            return (string)savedSettings.GetValue("display", "ui_theme", "");

        // Migrate the earlier numeric theme setting when present.
        if (savedSettings.HasSectionKey("display", "ui_theme_index"))
        {
            int index = Mathf.Clamp((int)savedSettings.GetValue("display", "ui_theme_index", 4), 0, Resolutions.Length - 1);
            Vector2I oldResolution = Resolutions[index];
            return $"settings_{oldResolution.X}x{oldResolution.Y}.tres";
        }

        if (defaults.HasSectionKey("display", "ui_theme"))
            return (string)defaults.GetValue("display", "ui_theme", DefaultThemeFile);

        return DefaultThemeFile;
    }

    private int FindThemeIndex(string fileName)
    {
        for (int i = 0; i < _themes.Count; i++)
        {
            if (string.Equals(_themes[i].FileName, fileName, StringComparison.OrdinalIgnoreCase))
                return i;
        }

        return -1;
    }

    private int FindDefaultThemeIndex()
    {
        int defaultIndex = FindThemeIndex(DefaultThemeFile);
        return defaultIndex >= 0 ? defaultIndex : _themes.Count - 1;
    }

    private void OnDisplayModeSelected(long index)
    {
        _displayMode = (DisplayMode)Mathf.Clamp((int)index, 0, 2);
        ApplyDisplayMode();
        SettingsChanged?.Invoke();
    }

    private void OnResolutionSelected(long index)
    {
        _resolutionIndex = _resolutionDropdown.GetItemId((int)index);
        SelectThemeForResolution(Resolutions[_resolutionIndex]);
        ApplyResolution();
        SettingsChanged?.Invoke();
    }

    private void OnThemeSelected(long index)
    {
        if (index < 0 || index >= _themes.Count)
            return;

        _themeIndex = (int)index;
        ApplyCurrentTheme();
        SettingsChanged?.Invoke();
    }

    private void ResetDisplayMode()
    {
        _displayMode = _defaultDisplayMode;
        _displayModeDropdown.Select((int)_displayMode);
        ApplyDisplayMode();
        SettingsChanged?.Invoke();
    }

    private void ResetResolution()
    {
        _resolutionIndex = _defaultResolutionIndex;
        _resolutionDropdown.Select(FindResolutionOptionIndex(_resolutionIndex));
        SelectThemeForResolution(Resolutions[_resolutionIndex]);
        ApplyResolution();
        SettingsChanged?.Invoke();
    }

    private void ResetTheme()
    {
        if (_defaultThemeIndex < 0 || _defaultThemeIndex >= _themes.Count)
            return;

        _themeIndex = _defaultThemeIndex;
        _themeDropdown.Select(_themeIndex);
        ApplyCurrentTheme();
        SettingsChanged?.Invoke();
    }

    private void SelectThemeForResolution(Vector2I resolution)
    {
        if (_themes.Count == 0)
            return;

        int nearestIndex = 0;
        long nearestDistance = long.MaxValue;
        for (int i = 0; i < _themes.Count; i++)
        {
            long dx = resolution.X - _themes[i].Resolution.X;
            long dy = resolution.Y - _themes[i].Resolution.Y;
            long distance = dx * dx + dy * dy;
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestIndex = i;
            }
        }

        _themeIndex = nearestIndex;
        _themeDropdown.Select(_themeIndex);
        ApplyCurrentTheme();
    }

    private void ApplyDisplayMode()
    {
        switch (_displayMode)
        {
            case DisplayMode.Fullscreen:
                DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.Borderless, false);
                DisplayServer.WindowSetMode(DisplayServer.WindowMode.Fullscreen);
                break;
            case DisplayMode.Borderless:
                DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
                DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.Borderless, true);
                break;
            default: // Windowed
                DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
                DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.Borderless, false);
                break;
        }

        ApplyResolution();
    }

    private void ApplyResolution()
    {
        if (_displayMode == DisplayMode.Fullscreen || _resolutionDropdown.Disabled)
            return;

        int screen = DisplayServer.WindowGetCurrentScreen();
        Vector2I screenSize = DisplayServer.ScreenGetSize(screen);
        Vector2I screenPosition = DisplayServer.ScreenGetPosition(screen);
        Window window = GetWindow();
        window.Size = Resolutions[_resolutionIndex];
        if (screenSize.X > 0 && screenSize.Y > 0)
        {
            window.Position = screenPosition + (screenSize - window.Size) / 2;
        }
    }

    private sealed class ThemeOption
    {
        public string FileName { get; }
        public string Path { get; }
        public Vector2I Resolution { get; }

        public ThemeOption(string fileName, string path, Vector2I resolution)
        {
            FileName = fileName;
            Path = path;
            Resolution = resolution;
        }
    }
}
