using System;
using System.Collections.Generic;
using Godot;

public partial class GameManager : Node3D
{
    
    #region Singleton

    public static GameManager Instance {private set; get;}
    public override void _EnterTree() => Instance = this;

    #endregion

    [Export] private float _radius;
    
    [Export] private PackedScene _paddleObject;

    private List<Paddle> _paddles = new List<Paddle>();
    
    public void StartGame() {
        if (!NetworkManager.Instance.IsHosting) { Logger.Info("Not hosting server"); return; }

        int[] peers = Multiplayer.GetPeers();
        if (peers.Length == 0) { Logger.Info("No players connected"); return; }
        
        var ids = new int[peers.Length + 1];
        ids[0] = 1;
        peers.CopyTo(ids, 1);

        Rpc(MethodName.SpawnPaddles, ids); 
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, CallLocal = true,
        TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void SpawnPaddles(int[] ids) {
        Vector3 fwd = new Vector3(0, 0, _radius);
        float degDiff = 2 * Single.Pi / ids.Length;

        for (int i = 0; i < ids.Length; i++) {
            var paddle = _paddleObject.Instantiate<Paddle>();
            paddle.Name = $"Paddle_{ids[i]}";
            paddle.Position = fwd.Rotated(Vector3.Up, i * degDiff);
            paddle.SetMultiplayerAuthority(ids[i]);
            AddChild(paddle);
            paddle.LookAt(Vector3.Zero); 
            paddle.Active = true;
        }
    }
    
}