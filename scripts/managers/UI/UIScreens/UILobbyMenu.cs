using Godot;
using System;
using System.Collections.Generic;

public partial class UILobbyMenu : UIBase {



    [Export] private PackedScene _label;
    [Export] private Node _playerList;
    [Export] private Button _readyButton;
    [Export] private Button _quitButton;
    [Export] private Button _startButton;

    [Export] private PackedScene _gameScene;

    private List<PlayerLabel> _playerLabels = new List<PlayerLabel>();

    public override void _Ready() {

        GameManager.Instance.PlayerListChanged += ReloadPlayerList;
        GameManager.Instance.SessionEnd += OnSessionEnd;
        foreach (var node in _playerList.GetChildren()) {
            node.QueueFree();
        }

        _startButton.ButtonUp += OnStartButton;
        _quitButton.ButtonUp += QuitLobby;
        _readyButton.ButtonUp += OnReadyButton;
        ReloadPlayerList();
    }

    public void ReloadPlayerList() {
        GameState state = GameManager.Instance.State;

        GD.Print($"Reloading player list {Multiplayer.GetUniqueId()} {state.PlayerIDs.Count}");

        foreach (var playerLabel in _playerLabels) {
            playerLabel.QueueFree();
        }

        _playerLabels.Clear();

        for (int i = 0; i < 8; i++) {
            var label = _label.Instantiate<PlayerLabel>();
            _playerList.AddChild(label);
            _playerLabels.Add(label);
            label.SetName("Player" + i);
        }

        int j = 0;
        foreach (var peer in state.PlayerIDs) {
            _playerLabels[j].SetName(peer.ToString());
            _playerLabels[j].SetReady(state.Ready.TryGetValue(peer, out bool ready) && ready);
            j++;
        }
    }

    private void QuitLobby() {
        GameManager.Instance.QuitServer();
    }

    public void OnStartButton(){
        if (GameManager.Instance.IsHosting) {
            Rpc(MethodName.StartGame);
        
        }
    }

    private void OnReadyButton(){
        GameManager.Instance.SetReady(true);
    }
    
    //move this to gamemanager
    [Rpc(CallLocal = true, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void StartGame() {
        UIManager.Instance.ClearUI();
        SceneManager.Instance.ChangeScene(_gameScene);
        if (GameManager.Instance.IsHosting) {
            GameManager.Instance.StartGame();
        }
    }

    public override void _ExitTree(){
        GameManager.Instance.PlayerListChanged -= ReloadPlayerList;
        GameManager.Instance.SessionEnd -= OnSessionEnd;
    }

    private void OnSessionEnd() {
        
        UIManager.Instance.PopUI();
        QueueFree();
    }
    
}
