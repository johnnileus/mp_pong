using Godot;
using System;

public partial class UINetworkMenu : UIBase{

	[Export] private Button _hostButton;
	[Export] private Button _joinButton;
	[Export] private Button _startButton;
	[Export] private Button _backButton;
	[Export] private Control _serverMenu;
	[Export] private Control _players;
    [Export] private PackedScene _gameScene;
    [Export] private PackedScene _lobbyMenu;
	
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready(){
		_hostButton.ButtonUp += OnHostButton;
		_joinButton.ButtonUp += OnJoinButton;
		_startButton.ButtonUp += OnStartButton;
		_backButton.ButtonUp += OnBackButton;
		NetworkHandler.Instance.OnPeersChange += UpdatePlayerList;
		UpdatePlayerList();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta){
		
	}

	public void OnHostButton(){
		NetworkHandler.Instance.Host();
		UIManager.Instance.AddUI(_lobbyMenu);
	}

	public void OnJoinButton(){
		NetworkHandler.Instance.Join("127.0.0.1");
		UIManager.Instance.AddUI(_lobbyMenu);
	}

	public void OnStartButton(){
        Rpc(MethodName.StartGame);
	}

	public void OnBackButton(){
		UIManager.Instance.PopUI();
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

	public override void _ExitTree(){
		NetworkHandler.Instance.OnPeersChange -= UpdatePlayerList;
	}
	
	[Rpc(CallLocal = true, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
	private void StartGame(){
		UIManager.Instance.ClearUI();
		SceneManager.Instance.ChangeScene(_gameScene);
		if (NetworkHandler.Instance.IsHosting) {
			GameManager.Instance.StartGame();
		}
	}
	
}
