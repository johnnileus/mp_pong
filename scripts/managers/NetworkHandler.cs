using Godot;
using System;

public partial class NetworkHandler : Node
{
    #region Singleton
    public static NetworkHandler Instance {private set; get;}
    public override void _EnterTree() => Instance = this;
    #endregion
    
    private const int Port = 7777;

    [Export] private int _maxClients = 8;

    [Signal] public delegate void OnPeersChangeEventHandler();

    public bool IsHosting => // is connected, is the server, and is not offline
        Multiplayer.MultiplayerPeer is not OfflineMultiplayerPeer // offline peer is default
        && Multiplayer.MultiplayerPeer.GetConnectionStatus() == MultiplayerPeer.ConnectionStatus.Connected
        && Multiplayer.IsServer();
    
    
    public override void _Ready() {
        Multiplayer.PeerConnected += id => EmitSignal(SignalName.OnPeersChange);
        Multiplayer.PeerDisconnected += id => EmitSignal(SignalName.OnPeersChange);
        Multiplayer.ConnectedToServer += () => EmitSignal(SignalName.OnPeersChange);
        Multiplayer.ConnectionFailed += () => Logger.Error("Connection failed");
    }

    private void OnConnectedToServer(){  // when this client connects to server
    }

    public void Host(){
        var current = Multiplayer.MultiplayerPeer;
        
        var peer = new ENetMultiplayerPeer();
        peer.CreateServer(Port, maxClients: _maxClients);
        Multiplayer.MultiplayerPeer = peer;
        Logger.Info("Host server started");
    }

    public void Join(string address) {
        var current = Multiplayer.MultiplayerPeer;
        
        if (current != null && current is not OfflineMultiplayerPeer) {
            var status = current.GetConnectionStatus();
            if (status == MultiplayerPeer.ConnectionStatus.Connected) {
                Logger.Info("Already connected");
                return;
            }
            if (status == MultiplayerPeer.ConnectionStatus.Connecting) {
                Logger.Info("Connection already in progress");
                return;
            }
            current.Close();
        }

        
        var peer = new ENetMultiplayerPeer();
        peer.CreateClient(address, Port);
        Multiplayer.MultiplayerPeer = peer;
        Logger.Info("Joined server " + address + " with ID: " + peer.GetUniqueId());
    }

    public void Quit() {
        var current = Multiplayer.MultiplayerPeer;
        current.Close();
        Multiplayer.MultiplayerPeer = new OfflineMultiplayerPeer();
        Logger.Info("Quit server");
    }
}
