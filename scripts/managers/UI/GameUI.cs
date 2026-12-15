using Godot;
using System;

public partial class GameUI : Control{

	[Export] private Control _players;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready(){
		GameManager.Instance.GameStarted += UpdateScores;
		GameManager.Instance.GoalConceded += UpdateScores;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private void UpdateScores(){
		Rpc(MethodName.UpdateClientScores);
	}
	
	[Rpc(CallLocal = true, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
	private void UpdateClientScores(){
		var peers = Multiplayer.GetPeers();
		
		foreach (var child in _players.GetChildren()) {
			_players.RemoveChild(child);
			child.QueueFree();
		}

		var lives = GameManager.Instance.State.Lives;
		foreach (var plr in lives) {
			Label lbl =  new Label();
			lbl.Text = $"{plr.Key} {plr.Value}";
			
			_players.AddChild(lbl);
		}
	}
	
}
