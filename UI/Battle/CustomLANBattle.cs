using Godot;
using System;

public partial class CustomLANBattle : MarginContainer
{
    public Button HostButton { get; private set; }

    public Button CancelButton { get; private set; }

    public PlayerContainerControler PlayerContainerControler { get; private set; }

    public ConnectionContainer ConnectionContainer { get; private set; }

    public Label IpLabel { get; set; }

    public override void _Ready()
    {
        base._Ready();
        HostButton = GetNode<Button>("VBoxContainer/Host");
        CancelButton = GetNode<Button>("VBoxContainer/Cancel");
        PlayerContainerControler = GetNode<PlayerContainerControler>("VBoxContainer/PlayerContainerControler");
        IpLabel = GetNode<Label>("VBoxContainer/PlayerContainerControler/IpLabel");
        ConnectionContainer = GetNode<ConnectionContainer>("VBoxContainer/ConnectionContainer");
        EnetLobby.Instance.ConnectLANBattle(this);
        ConnectionContainer.JoinGame += (int port, string address) => {_on_host_button_up(); return Error.Ok; };
    }

    void _on_host_button_up()
    {
        HostButton.Hide();
        ConnectionContainer.Hide();
        CancelButton.Show();
        PlayerContainerControler.Show();
    }

    void _on_cancel_button_up()
    {
        HostButton.Show();
        ConnectionContainer.Show();
        CancelButton.Hide();
        PlayerContainerControler.Hide();
    }

}
