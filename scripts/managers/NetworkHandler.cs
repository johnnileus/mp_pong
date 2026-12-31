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



    
    

    public override void _Ready() {
        Multiplayer.ConnectionFailed += () => Logger.Error("Connection failed");
    }

    private void OnConnectedToServer(){  // when this client connects to server
    }

    public bool Host(){
        var current = Multiplayer.MultiplayerPeer;

        if (current != null && current is not OfflineMultiplayerPeer) {
            var status = current.GetConnectionStatus();
            if (status == MultiplayerPeer.ConnectionStatus.Connected) {
                Logger.Warn("Already connected");
                return false;
            }
            if (status == MultiplayerPeer.ConnectionStatus.Connecting) {
                Logger.Warn("Currently connecting");
                return false;
            }
        }
        
        var peer = new ENetMultiplayerPeer();
        var res = peer.CreateServer(Port, maxClients: _maxClients);
        if (res == Error.Ok) {
            Multiplayer.MultiplayerPeer = peer;
            Logger.Info("Host server started");
            return true;
        } 
        
        if (res == Error.AlreadyInUse) {
            Logger.Warn("Could not host: ENetMultiplayerPeer instance already has an open connection");
            return false;
        } if (res == Error.CantCreate) {
            Logger.Warn("Could not host: Server could not be created");
            return false;
        }
        Logger.Warn("Could not host: Server couldn't be created for mystical reasons");
        return false;
    }

    public bool Join(string address) {
        var current = Multiplayer.MultiplayerPeer;
        
        if (current != null && current is not OfflineMultiplayerPeer) {
            var status = current.GetConnectionStatus();
            if (status == MultiplayerPeer.ConnectionStatus.Connected) {
                Logger.Info("Already connected");
                return false;
            }
            if (status == MultiplayerPeer.ConnectionStatus.Connecting) {
                Logger.Info("Connection already in progress");
                return false;
            }
            current.Close();
        }
        
        var peer = new ENetMultiplayerPeer();
        var res = peer.CreateClient(address, Port);
        if (res == Error.Ok) {
            Multiplayer.MultiplayerPeer = peer;
            Logger.Info($"Connecting to server {address} with ID {peer.GetUniqueId()}");
            return true;
        } 
        
        if (res == Error.AlreadyInUse) {
            Logger.Warn("Could not join: ENetMultiplayerPeer instance already has an open connection");
            return false;
        }
        if (res == Error.CantCreate) {
            Logger.Warn("Could not create client");
            return false;
        }
        Logger.Warn("Could not join server for mystical reasons");
        return false;
    }

    public void Quit() {
        var current = Multiplayer.MultiplayerPeer;
        current.Close();
        Multiplayer.MultiplayerPeer = new OfflineMultiplayerPeer();
        Logger.Info("Quit server");
    }
}
