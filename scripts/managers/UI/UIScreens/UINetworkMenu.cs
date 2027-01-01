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
		// GameManager.Instance.PeerConnected += id => UpdatePlayerList;
		// GameManager.Instance.PeerDisconnected += UpdatePlayerList;
		GameManager.Instance.ConnectedToServer += LoadLobbyUI;
		
		
		// UpdatePlayerList();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta){
		
	}

	public void OnHostButton(){
		if (NetworkHandler.Instance.Host()) {
			LoadLobbyUI();
		}
	}

	public void OnJoinButton(){
		NetworkHandler.Instance.Join("127.0.0.1");
	}

	private void LoadLobbyUI(){
		UIManager.Instance.AddUI(_lobbyMenu);
	}

	public void OnStartButton(){
        Rpc(MethodName.StartGame);
	}

	public void OnBackButton(){
		UIManager.Instance.PopUI();
	}
	
	// public void UpdatePlayerList(){
	// 	foreach (var child in _players.GetChildren()) {
	// 		_players.RemoveChild(child);
	// 		child.QueueFree();
	// 	}
	//
	// 	int[] peers = NetworkHandler.Instance.Multiplayer.GetPeers();
	//
	// 	foreach (var peer in peers) {
	// 		Label lbl =  new Label();
	// 		lbl.Text = peer.ToString();
	// 		_players.AddChild(lbl);
	// 	}
	// }
	//
	// public override void _ExitTree(){
	// 	GameManager.Instance.PlayerListChanged -= UpdatePlayerList;
	// }
	
	[Rpc(CallLocal = true, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
	private void StartGame(){
		UIManager.Instance.ClearUI();
		SceneManager.Instance.ChangeScene(_gameScene);
		if (GameManager.Instance.IsHosting) {
			GameManager.Instance.StartGame();
		}
	}
	
}
