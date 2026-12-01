using Godot;
using System;

public partial class PlayerGoal : Area3D
{
    [Signal] public delegate void BallEnteredEventHandler(Ball ball);
    
    public override void _Ready() {
        BodyEntered += OnBodyEntered;
    }
    
    private void OnBodyEntered(Node3D body) {
        if (!Multiplayer.IsServer()) return;   // only the server decides scoring
        if (body is Ball ball) {
            EmitSignal(SignalName.BallEntered, ball);
        }
   
    }
}

