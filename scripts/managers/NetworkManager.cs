using Godot;
using System;

public partial class NetworkManager : Node
{
    #region Singleton
    public static NetworkManager Instance {private set; get;}
    public override void _EnterTree() => Instance = this;
    #endregion
    
    private const int Port = 7777;

    [Export] private int _maxClients = 8;

    [Signal] public delegate void OnPeersChangeEventHandler();
    
    
    public override void _Ready() {
        Multiplayer.PeerConnected += id => EmitSignal(SignalName.OnPeersChange);
        Multiplayer.PeerDisconnected += id => EmitSignal(SignalName.OnPeersChange);
        Multiplayer.ConnectedToServer += () => EmitSignal(SignalName.OnPeersChange);
        Multiplayer.ConnectionFailed += () => GD.PrintErr("Connection failed");
    }

    private void OnPeerConnected(long id){ //when a client connects to this server
        if (!Multiplayer.IsServer()) return;
        EmitSignal(SignalName.OnPeersChange);
    }

    private void OnConnectedToServer(){  // when this client connects to server
    }

    public void Host(){
        var peer = new ENetMultiplayerPeer();
        peer.CreateServer(Port, maxClients: _maxClients);
        Multiplayer.MultiplayerPeer = peer;
        Logger.Info("Host server started");
    }

    public void Join(string address) {
        var peer = new ENetMultiplayerPeer();
        peer.CreateClient(address, Port);
        Multiplayer.MultiplayerPeer = peer;
        Logger.Info("Joined server " + address + " with ID: " + peer.GetUniqueId());
    }
}
