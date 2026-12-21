using Godot;
using System;
using System.Collections.Generic;

public partial class UILobbyMenu : UIBase{
    
    
    
    [Export] private PackedScene _label;
    [Export] private Node _playerList;
    [Export] private Button _readyButton;
    [Export] private Button _quitButton;
    [Export] private Button _startButton;
    
    [Export] private PackedScene _gameScene;
    
    private List<PlayerLabel> _playerLabels = new List<PlayerLabel>();

    public override void _Ready(){

        GameManager.Instance.OnPlayerJoin += id => ReloadPlayerList();
        foreach (var node in _playerList.GetChildren()) {
            node.QueueFree();
        }
        
        _startButton.ButtonUp+= StartGame;
        ReloadPlayerList();
    }

    public void ReloadPlayerList(){
        GD.Print("Reloading player list");
        
        foreach (var playerLabel in _playerLabels) {
            playerLabel.QueueFree();
        }
        _playerLabels.Clear();

        var peers = Multiplayer.GetPeers();
        
        for (int i = 0; i < 8; i++) {
            var label = _label.Instantiate<PlayerLabel>();
            _playerList.AddChild(label);
            _playerLabels.Add(label);
            label.SetName("Player" + i);
        }

        int j = 0;
        GameState state = GameManager.Instance.State;
        foreach (var peer in state.PlayerIDs) {
            _playerLabels[j].SetName(peer.ToString());
            j++;
        }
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
