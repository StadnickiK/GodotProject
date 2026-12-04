using Godot;
using System;

public partial class MultiplayerMenu : Control
{

	public Button PlayButton { get; set; }

    public Button CloseButton { get; set; }

    public Header Header { get; set; }

	public MultiplayerTabs MultiplayerTabs { get; set; }

	public BuildingInterface BuildingInterface { get; set; }

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		PlayButton = GetNode<Button>("VBoxContainer/Play Controls/Play");
        Header = GetNode<Header>("VBoxContainer/Header");
		CloseButton = Header.HButton;
		CloseButton.ButtonUp += _on_HButton_Up;
        BuildingInterface = GetNode<BuildingInterface>("BuildingInterface");
		MultiplayerTabs = GetNode<MultiplayerTabs>("VBoxContainer/Tabs");
		MultiplayerTabs.CustomLANBattle.PlayerContainerControler.BuildingInterface = BuildingInterface;
	}

	void _on_HButton_Up()
	{
		Hide();
	}

	public void Initialize()
	{
		
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
