using Godot;
using System;
using System.Linq;

public partial class ConnectionContainer : VBoxContainer
{
	public LineEdit HostAdress { get; set; }

	public LineEdit DisplayName { get; set; }

	public SpinBox Port { get; set; }

	public Button JoinButton { get; set; }

	public delegate Error JoinGameEventHandler(int port, string address);

	public event JoinGameEventHandler JoinGame;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		HostAdress = GetNode<LineEdit>("HBoxContainer/HostLineEdit");
		Port = GetNode<SpinBox>("HBoxContainer/PortLineEdit");
		JoinButton = GetNode<Button>("JoinButton");
		DisplayName = GetNode<LineEdit>("DisplayNameContainer/DisplayNameEdit");
	}

	public bool ValidateIPv4(string ipString)
	{
		if (String.IsNullOrWhiteSpace(ipString))
		{
			return false;
		}

		string[] splitValues = ipString.Split('.');
		if (splitValues.Length != 4)
		{
			return false;
		}

		byte tempForParsing;
		foreach (var r in splitValues)
		{
			var result = byte.TryParse(r, out tempForParsing);
			if(!result) return false;
		}

		return true;
	}

	public void _on_join_button_button_up()
	{
		if(!ValidateIPv4(HostAdress.Text))
			return;	
		
		JoinGame?.Invoke((int)Port.Value, HostAdress.Text);
	}
}
