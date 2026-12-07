using Godot;
using System;

public partial class NetworkMenu : Control{

	[Export] private Button _hostButton;
	[Export] private Button _joinButton;
	[Export] private Button _startButton;
	[Export] private Control _serverMenu;
	[Export] private Control _players;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready(){
		_hostButton.ButtonUp += OnHostButton;
		_joinButton.ButtonUp += OnJoinButton;
		_startButton.ButtonUp += OnStartButton;
		NetworkHandler.Instance.OnPeersChange += UpdatePlayerList;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta){
		
	}

	public void OnHostButton(){
		NetworkHandler.Instance.Host();
	}

	public void OnJoinButton(){
		NetworkHandler.Instance.Join("127.0.0.1");
	}

	public void OnStartButton(){
		GameManager.Instance.StartGame();
		_serverMenu.Hide();

	}

	public void PrintScoreList(){
		
	}
	
	public void UpdatePlayerList(){
		foreach (var child in _players.GetChildren()) {
			_players.RemoveChild(child);
			child.QueueFree();
		}

		int[] peers = NetworkHandler.Instance.Multiplayer.GetPeers();

		foreach (var peer in peers) {
			Label lbl =  new Label();
			lbl.Text = peer.ToString();
			_players.AddChild(lbl);
		}

	}
	
}
