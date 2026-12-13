using Godot;
using System;

public partial class Menu : Control
{
    public SettingsMenu SettingsMenu { get; private set; }

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        SettingsMenu = GetNode<SettingsMenu>("SettingsMenu");
        SettingsMenu.UiThemeChanged += _On_UiThemeChanged;
    }

    public void _on_settings_button_up(){
        SettingsMenu.Show();
    }

    void _On_UiThemeChanged(Theme theme, float scale)
    {
        Theme = theme;
    }
//  // Called every frame. 'delta' is the elapsed time since the previous frame.
//  public override void _Process(float delta)
//  {
//      
//  }
}
