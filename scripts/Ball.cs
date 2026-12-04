using Godot;
using System;
using System.Reflection.Metadata.Ecma335;

public partial class Ball : CharacterBody3D
{
	[Export] private float _speed = 3.0f;

	private bool _running;
	
	public void Start(){
		_running = true;
		Velocity = Vector3.Forward.Rotated(Vector3.Up, GD.Randf() * Mathf.Tau) * _speed;
	}

	public override void _PhysicsProcess(double delta) {
		
		if (!Multiplayer.IsServer() || !_running)
			return;

		var collision = MoveAndCollide(Velocity * (float)delta);
		if (collision != null) {
			Bounce(collision);
		}
		
		if (Multiplayer.GetPeers().Length > 0)
			Rpc(MethodName.SyncBall, GlobalPosition);
	}

	private void Bounce(KinematicCollision3D collision){
		
		var collider = collision.GetCollider();
		GD.Print(collider.GetType());
		if (collider is Paddle paddle) {
			if (collision.GetNormal().IsEqualApprox(-paddle.GlobalBasis.Z)) {
				GD.Print($"{collision.GetNormal()} {-paddle.GlobalBasis.Z}");
				
				Velocity = paddle.ParentZone.PaddleBounce(GlobalPosition, Velocity);
				return;
			}
		}
		
		Velocity = Velocity.Bounce(collision.GetNormal());
		
	}

	public void Reset(){
		Position = new Vector3();
		Velocity = Vector3.Forward * _speed; //.Rotated(Vector3.Up, GD.Randf() * Mathf.Tau) * _speed;

	}
	
	[Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable)]
	private void SyncBall(Vector3 pos)
	{
		GlobalPosition = pos;
	}
	
}
