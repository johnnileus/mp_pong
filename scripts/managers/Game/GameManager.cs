using System;
using System.Collections.Generic;
using Godot;

public partial class GameManager : Node3D
{
    
    #region Singleton

    public static GameManager Instance {private set; get;}
    public override void _EnterTree() => Instance = this;

    #endregion

    [Export] private float _tickRate = 30;
    private float _tickDelta;
    
    [Export] private float _radius;
    
    [Export] private PackedScene _paddleScene;
    [Export] private PackedScene _ballScene;

    public GameState State;
    private double _accumTime;
    private int _curTick;
    
    private List<Paddle> _paddles = new List<Paddle>();

    public override void _Ready(){
        _tickDelta = 1 / _tickRate;
    }

    public void StartGame() {
        if (!NetworkHandler.Instance.IsHosting) { Logger.Info("Not hosting server"); return; }

        int[] peers = Multiplayer.GetPeers();
        if (peers.Length == 0) { Logger.Info("No players connected"); return; }
        
        State = new GameState();
        State.TimeStarted = Time.GetTicksMsec();
        SyncState();
        var ids = new int[peers.Length + 1];
        ids[0] = 1;
        peers.CopyTo(ids, 1);

        Rpc(MethodName.SpawnObjects, ids);
    }

    public override void _Process(double delta){

        if (State == null) return;
        
        
        if (NetworkHandler.Instance.IsHosting) {
            _accumTime += delta;
            //change to run accumulated ticks
            if (_accumTime >= _tickDelta) {
                _accumTime -= _tickDelta;
                ServerTick();
                _curTick++;
            }
        }
        else {
            GD.Print($"Client {Multiplayer.MultiplayerPeer.GetUniqueId()} {State.CurrentTick}");

        }

    }

    public void ServerTick(){

        State.TimePassed = Time.GetTicksMsec() - State.TimeStarted;
        State.CurrentTick = _curTick;
        SyncState();
    }

    private void SyncState(){
        
        byte[] data = System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(State);
        Rpc(MethodName.SendState, data);
    }
    
    [Rpc(TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void SendState(byte[] data){
        GameState state = System.Text.Json.JsonSerializer.Deserialize<GameState>(data);
        if (state != null) State = state;
        
    }

    [Rpc(CallLocal = true, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void SpawnObjects(int[] ids) {
        Vector3 fwd = new Vector3(0, 0, _radius);
        float degDiff = 2 * Single.Pi / ids.Length;

        for (int i = 0; i < ids.Length; i++) {
            var paddle = _paddleScene.Instantiate<Paddle>();
            paddle.Name = $"Paddle_{ids[i]}";
            paddle.Position = fwd.Rotated(Vector3.Up, i * degDiff);
            paddle.SetMultiplayerAuthority(ids[i]);
            AddChild(paddle);
            paddle.LookAt(Vector3.Zero); 
            paddle.Active = true;
        }
        
        Ball ball = _ballScene.Instantiate<Ball>();
        AddChild(ball);
        ball.Position = new Vector3();
        ball.Start();

    }
    
}