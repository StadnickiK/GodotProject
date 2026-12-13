using Godot;

/// <summary>Reusable labeled dropdown with an adjacent per-setting reset button.</summary>
public partial class SettingsDropdown : VBoxContainer
{
    [Export] public string LabelText { get; set; } = "Setting";

    public OptionButton Dropdown => GetNode<OptionButton>("Row/Dropdown");
    public Button ResetButton => GetNode<Button>("Row/ResetButton");

    public override void _Ready()
    {
        GetNode<Label>("Label").Text = LabelText;
    }
}
