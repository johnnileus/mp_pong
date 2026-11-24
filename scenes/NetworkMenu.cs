using Godot;
using System;

public partial class NetworkMenu : Control{

	[Export] private Button _hostButton;
	[Export] private Button _joinButton;
	[Export] private Button _startButton;
	[Export] private Control players;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready(){
		_hostButton.ButtonUp += OnHostButton;
		_joinButton.ButtonUp += OnJoinButton;
		NetworkManager.Instance.OnPeersChange += UpdatePlayerList;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void OnHostButton(){
		NetworkManager.Instance.Host();
	}

	public void OnJoinButton(){
		NetworkManager.Instance.Join("127.0.0.1");
	}

	public void OnStartButton(){
		int plrCount = NetworkManager.Instance.Multiplayer.GetPeers().Length;
		for (int i = 0; i < plrCount; i++) {
			
		}
	}

	public void UpdatePlayerList(){
		foreach (var child in players.GetChildren()) {
			players.RemoveChild(child);
			child.QueueFree();
		}

		int[] peers = NetworkManager.Instance.Multiplayer.GetPeers();

		foreach (var peer in peers) {
			Label lbl =  new Label();
			lbl.Text = peer.ToString();
			players.AddChild(lbl);
		}

	}
	
}
