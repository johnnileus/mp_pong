using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

public partial class GameManager : Node
{
    
    #region Singleton

    public static GameManager Instance {private set; get;}
    public override void _EnterTree() => Instance = this;

    #endregion

    [Export] private float _tickRate = 30;
    [Export] private int _startingLives = 3;
    private float _tickDelta;

    private float _playerZoneWidth = 5f;
    
    [Export] private PackedScene _playerZoneScene;
    [Export] private PackedScene _ballScene;

    
    public GameState State;
    private double _accumTime;
    private int _curTick;
    
    private List<PaddleZone> _paddles = new List<PaddleZone>();
    
    public bool IsHosting => // is connected, is the server, and is not offline
        Multiplayer.MultiplayerPeer is not OfflineMultiplayerPeer // offline peer is default
        && Multiplayer.MultiplayerPeer.GetConnectionStatus() == MultiplayerPeer.ConnectionStatus.Connected
        && Multiplayer.IsServer();
    
    //ConnectedToServer - Emitted when this MultiplayerAPI's multiplayer_peer successfully connected to a server. Only emitted on clients.
    //ConnectionFailed - Emitted when this MultiplayerAPI's multiplayer_peer successfully connected to a server. Only emitted on clients.
    //PeerConnected(id) - Emitted when connected with any new peer. Emitted on clients and server, client receives a 1 when connecting to server.
    //PeerDisconnected(id) - Disconnected from any peer.
    //ServerDisconnected - Disconnected from server - only clients
    [Signal] public delegate void ConnectedToServerEventHandler();
    [Signal] public delegate void ConnectionFailedEventHandler();
    [Signal] public delegate void PeerConnectedEventHandler(int id);
    [Signal] public delegate void PeerDisconnectedEventHandler(int id);
    [Signal] public delegate void ServerDisconnectedEventHandler();
    
    [Signal] public delegate void PlayerListChangedEventHandler();
    [Signal] public delegate void OnStateSyncedEventHandler();
    [Signal] public delegate void SessionEndEventHandler();
    
    
    [Signal] public delegate void GameStartedEventHandler();
    [Signal] public delegate void GoalConcededEventHandler(); //ball hits player's goal
    [Signal] public delegate void PlayerLostEventHandler(int id); //player goes to 0 lives

    
    public override void _Ready(){

        //signals
        Multiplayer.ConnectedToServer += EmitSignalConnectedToServer;
        Multiplayer.ConnectionFailed += EmitSignalConnectionFailed;
        Multiplayer.PeerConnected += id => EmitSignalPeerConnected((int) id);
        Multiplayer.PeerDisconnected += id => EmitSignalPeerDisconnected((int) id);
        
        //functions
        Multiplayer.PeerConnected += id => OnPlayerJoined((int)id);
        Multiplayer.PeerDisconnected += id => OnPlayerLeft((int)id);
        Multiplayer.ServerDisconnected += QuitServer; 
        Multiplayer.ConnectionFailed += QuitServer;

        
        _tickDelta = 1 / _tickRate;
        ResetState();

    }

    private void OnConnectedToServer(){
        EmitSignalConnectedToServer();
    }

    private void OnConnectionFailed(){
        EmitSignalConnectionFailed();
    }

    private void OnPeerConnected(int id){
        EmitSignalPeerConnected(id);
    }

    private void OnPeerDisconnected(int id){
        EmitSignalPeerDisconnected(id);
    }

    private void OnServerDisconnected(){
        EmitSignalServerDisconnected();
    }
    
    public void StartGame() {
        if (!IsHosting) { Logger.Info("Not hosting server"); return; }

        int[] peers = Multiplayer.GetPeers();
        if (peers.Length == 0) { Logger.Info("No players connected"); return; }
        
        GD.Print($"StartGame on instance {GetInstanceId()} peer {Multiplayer.GetUniqueId()}");

        SyncState();
        var ids = new int[peers.Length + 1];
        ids[0] = 1;
        peers.CopyTo(ids, 1);

        EmitSignalGameStarted();
        
        Rpc(MethodName.SpawnObjects, ids);
    }

    public override void _Process(double delta){
        
        
        if (State == null) return;
        
        if (IsHosting) {
            _accumTime += delta;
            //change to run accumulated ticks
            if (_accumTime >= _tickDelta) {
                _accumTime -= _tickDelta;
                ServerTick();
                _curTick++;
            }
        }
        else { 
            ClientTick();
        }

    }

    public void ClientTick(){
        
    }
    
    public void ServerTick(){

        State.TimePassed = Time.GetTicksMsec() - State.TimeStarted;
        State.CurrentTick = _curTick;
        SyncState();
    }

    public void OnPlayerJoined(int id){
        GD.Print($"GameManager, player joined with {id}");
        
        if (!IsHosting) return;
        State.PlayerIDs.Add(id);
        State.Lives[id] = 3;
        SyncState();
        EmitSignalPlayerListChanged();
    }

    public void OnPlayerLeft(int id){
        
        
        GD.Print($"GameManager, player left with {id}");
        if (!IsHosting) return;
        State.PlayerIDs.Remove(id);
        SyncState();
        EmitSignalPlayerListChanged();
    }
    
    public void OnGoalConceded(int id, Ball ball){
        State.Lives[id] -= 1;
        if (State.Lives[id] <= 0) {
            EmitSignalPlayerLost(id);
        }
        SyncState();
        EmitSignalGoalConceded();

        ball.Reset();
    }

    public void QuitServer() {
        NetworkHandler.Instance.Quit();
        ResetState();
        EmitSignalSessionEnd();
    }

    private void ResetState() {
        State = new GameState();
        State.PlayerIDs = new List<int> { 1 };
        State.Lives[1] = _startingLives;
    }
    
    private void SyncState(){
        byte[] data = System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(State);
        Rpc(MethodName.SendState, data);
        EmitSignalOnStateSynced();
    }
    
    [Rpc(TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void SendState(byte[] data){
        GameState state = System.Text.Json.JsonSerializer.Deserialize<GameState>(data);
        if (state == null) return;
        
        bool changed = !State.PlayerIDs.SequenceEqual(state.PlayerIDs);
        State = state;
        
        if (changed) EmitSignalPlayerListChanged();
    }
 
    [Rpc(CallLocal = true, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void SpawnObjects(int[] ids){
        int plrCount = ids.Length;
        float radius;
        if (plrCount < 3) radius = 5f;
        else radius = _playerZoneWidth / (2f * MathF.Tan(MathF.PI / ids.Length));
        Vector3 fwd = new Vector3(0, 0, radius);
        float degDiff = 2 * Single.Pi / ids.Length;

        for (int i = 0; i < ids.Length; i++) {
            var id = ids[i];

            var paddle = _playerZoneScene.Instantiate<PaddleZone>();
            paddle.Name = $"Paddle_{ids[i]}";
            paddle.Position = fwd.Rotated(Vector3.Up, i * degDiff);
            paddle.SetMultiplayerAuthority(ids[i]);
            AddChild(paddle);
            paddle.LookAt(Vector3.Zero);
            paddle.PlayerID = ids[i];
            paddle.Active = true;
            GD.Print($"ASD {ids[i]} {Multiplayer.MultiplayerPeer.GetUniqueId() }");
            if (ids[i] == Multiplayer.MultiplayerPeer.GetUniqueId()) {
                GD.Print("aa");
                var camera = new Camera3D();
                paddle.AddChild(camera);
                camera.Transform = paddle.CameraTransform;
            }
            
        }


        
        Ball ball = _ballScene.Instantiate<Ball>(); 
        AddChild(ball);
        ball.Name = $"Ball_1";
        ball.Position = new Vector3();
        ball.Start();
        
        
        // Ball ball2 = _ballScene.Instantiate<Ball>();
        // AddChild(ball2);
        // ball.Name = $"Ball_2";
        
        // ball2.Position = new Vector3();
        // ball2.Start();

    }
    
    
}