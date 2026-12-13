using System.Collections.Generic;
using System;
using System.Text;
using Godot;

/// <summary>Builds the Key Bindings tab from keybindings.cfg and applies saved overrides.</summary>
public partial class KeyBindingsSettings : VBoxContainer
{

    private sealed class KeyBindingDefinition
    {
        public string ActionName { get; }
        public string DisplayName { get; }
        public string GroupName { get; }
        public List<Key> DefaultKeys { get; }

        public KeyBindingDefinition(string actionName, string displayName, string groupName, List<Key> defaultKeys)
        {
            ActionName = actionName;
            DisplayName = displayName;
            GroupName = groupName;
            DefaultKeys = defaultKeys;
        }
    }

    private const string DefaultsPath = "res://config/keybindings.cfg";
    private readonly List<KeyBindingDefinition> _definitions = new();
    private VBoxContainer _bindingsList = null!;

    public event Action? SettingsChanged;

    public override void _EnterTree()
    {
        LoadDefinitions();
        foreach (KeyBindingDefinition definition in _definitions)
            AddDefaultBindings(definition);
    }

    public override void _Ready()
    {
        _bindingsList = GetNode<VBoxContainer>("BindingsList");
        BuildRows();
    }

    public void LoadSettings(ConfigFile config)
    {
        foreach (KeyBindingDefinition definition in _definitions)
        {
            var bindings = new List<Key>();
            if (config.HasSectionKey("keybindings", definition.ActionName))
            {
                string savedKeys = (string)config.GetValue("keybindings", definition.ActionName, "");
                foreach (string value in savedKeys.Split(',', System.StringSplitOptions.RemoveEmptyEntries))
                {
                    if (int.TryParse(value, out int keyCode) && (Key)keyCode != Key.None && bindings.Count < 2)
                        bindings.Add((Key)keyCode);
                }
            }
            else
                bindings.AddRange(definition.DefaultKeys);

            var action = new StringName(definition.ActionName);
            var oldKeyEvents = new List<InputEventKey>();
            foreach (InputEvent inputEvent in InputMap.ActionGetEvents(action))
            {
                if (inputEvent is InputEventKey keyEvent && keyEvent.PhysicalKeycode != Key.None)
                    oldKeyEvents.Add(keyEvent);
            }

            foreach (InputEventKey keyEvent in oldKeyEvents)
                InputMap.ActionEraseEvent(action, keyEvent);

            foreach (Key key in bindings)
                InputMap.ActionAddEvent(action, new InputEventKey { PhysicalKeycode = key });
        }

        RefreshBindingButtons();
    }

    public void SaveSettings(ConfigFile config)
    {
        foreach (KeyBindingDefinition definition in _definitions)
        {
            var physicalKeys = new List<string>();
            foreach (InputEvent inputEvent in InputMap.ActionGetEvents(new StringName(definition.ActionName)))
            {
                if (inputEvent is InputEventKey keyEvent && keyEvent.PhysicalKeycode != Key.None && physicalKeys.Count < 2)
                    physicalKeys.Add(((int)keyEvent.PhysicalKeycode).ToString());
            }

            config.SetValue("keybindings", definition.ActionName, string.Join(",", physicalKeys));
        }
    }

    private void LoadDefinitions()
    {
        FileAccess defaultsFile = FileAccess.Open(DefaultsPath, FileAccess.ModeFlags.Read);
        if (defaultsFile == null)
        {
            GD.PushWarning($"Could not open keybindings config: {DefaultsPath}");
            return;
        }

        string source = defaultsFile.GetAsText();
        defaultsFile.Close();

        var defaults = new ConfigFile();
        string cleanedSource = StripHashComments(source);
        Error error = defaults.Parse(cleanedSource);
        if (error != Error.Ok)
        {
            GD.PushWarning($"Could not parse keybindings config: {error}");
            return;
        }

        string currentGroup = "General";
        foreach (string actionName in GetSectionNamesInOrder(cleanedSource))
        {
            if (TryReadGroupSection(actionName, out string groupName))
            {
                currentGroup = groupName;
                continue;
            }

            string displayName = (string)defaults.GetValue(actionName, "name", actionName);
            var keys = new List<Key>();
            for (int i = 1; i <= 2; i++)
            {
                string keyName = (string)defaults.GetValue(actionName, $"value_{i}", "");
                if (string.IsNullOrWhiteSpace(keyName))
                    continue;

                Key key = OS.FindKeycodeFromString(keyName);
                if (key != Key.None)
                    keys.Add(key);
            }

            _definitions.Add(new KeyBindingDefinition(actionName, displayName, currentGroup, keys));
        }
    }

    private static List<string> GetSectionNamesInOrder(string source)
    {
        var sections = new List<string>();
        foreach (string line in source.Split('\n'))
        {
            string trimmed = line.Trim();
            if (trimmed.Length > 2 && trimmed[0] == '[' && trimmed[^1] == ']')
                sections.Add(trimmed[1..^1].Trim());
        }

        return sections;
    }

    private static bool TryReadGroupSection(string sectionName, out string groupName)
    {
        const string prefix = "group:";
        if (sectionName.StartsWith(prefix, System.StringComparison.OrdinalIgnoreCase))
        {
            groupName = sectionName[prefix.Length..].Trim();
            return !string.IsNullOrWhiteSpace(groupName);
        }

        groupName = "";
        return false;
    }

    private static string StripHashComments(string source)
    {
        var result = new StringBuilder(source.Length);
        bool insideQuotes = false;
        bool escaped = false;

        for (int i = 0; i < source.Length; i++)
        {
            char current = source[i];
            if (current == '#' && !insideQuotes)
            {
                while (i < source.Length && source[i] != '\n')
                    i++;

                if (i < source.Length)
                    result.Append('\n');

                insideQuotes = false;
                escaped = false;
                continue;
            }

            result.Append(current);
            if (insideQuotes)
            {
                if (escaped)
                    escaped = false;
                else if (current == '\\')
                    escaped = true;
                else if (current == '"')
                    insideQuotes = false;
            }
            else if (current == '"')
            {
                insideQuotes = true;
            }
        }

        return result.ToString();
    }

    private static void AddDefaultBindings(KeyBindingDefinition definition)
    {
        var action = new StringName(definition.ActionName);
        if (!InputMap.HasAction(action))
            InputMap.AddAction(action);

        foreach (Key key in definition.DefaultKeys)
        {
            bool alreadyBound = false;
            foreach (InputEvent inputEvent in InputMap.ActionGetEvents(action))
            {
                if (inputEvent is InputEventKey keyEvent && keyEvent.PhysicalKeycode == key)
                {
                    alreadyBound = true;
                    break;
                }
            }

            if (!alreadyBound)
                InputMap.ActionAddEvent(action, new InputEventKey { PhysicalKeycode = key });
        }
    }

    private void BuildRows()
    {
        var groupLists = new Dictionary<string, VBoxContainer>(System.StringComparer.OrdinalIgnoreCase);
        foreach (KeyBindingDefinition definition in _definitions)
        {
            string groupName = string.IsNullOrWhiteSpace(definition.GroupName)
                ? "General"
                : definition.GroupName;

            if (!groupLists.TryGetValue(groupName, out VBoxContainer groupList))
            {
                var header = new Button
                {
                    Text = $"▼ {groupName}",
                    ToggleMode = true,
                    ButtonPressed = true,
                    SizeFlagsHorizontal = SizeFlags.ExpandFill
                };
                var newGroupList = new VBoxContainer();
                newGroupList.AddThemeConstantOverride("separation", 8);
                header.Toggled += expanded =>
                {
                    newGroupList.Visible = expanded;
                    header.Text = $"{(expanded ? "▼" : "▶")} {groupName}";
                };
                _bindingsList.AddChild(header);
                _bindingsList.AddChild(newGroupList);
                groupList = newGroupList;
                groupLists.Add(groupName, groupList);
            }

            var row = new HBoxContainer();
            groupList.AddChild(row);

            var label = new Label
            {
                Text = definition.DisplayName,
                SizeFlagsHorizontal = SizeFlags.ExpandFill
            };
            row.AddChild(label);

            for (int i = 0; i < definition.DefaultKeys.Count && i < 2; i++)
            {
                var button = new KeybindingButton
                {
                    ActionName = definition.ActionName,
                    BindingIndex = i,
                    CustomMinimumSize = new Vector2(70, 0)
                };
                button.BindingChanged += () => SettingsChanged?.Invoke();
                row.AddChild(button);

                int bindingIndex = i;
                var resetButton = new Button
                {
                    Text = "Reset",
                    CustomMinimumSize = new Vector2(56, 0),
                    TooltipText = $"Reset {definition.DisplayName} key to its default"
                };
                resetButton.Pressed += () => button.ResetToDefault(definition.DefaultKeys[bindingIndex]);
                row.AddChild(resetButton);
            }
        }
    }

    private void RefreshBindingButtons()
    {
        foreach (Node node in FindChildren("*", "", true, false))
        {
            if (node is KeybindingButton button)
                button.CancelRebind();
        }
    }
}
