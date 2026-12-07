using Godot;
using System;
using System.Reflection.Metadata.Ecma335;

public partial class Ball : CharacterBody3D
{
	[Export] private float _baseSpeed = 2f;
	[Export] private float _rampScale = 10f; // higher = slower

	private float _speedOffset = 0f;

	private ulong _startMsec;
	public float CurrentSpeed => _baseSpeed * (1f + Mathf.Log(ElapsedSeconds / _rampScale + 1f));
	private float ElapsedSeconds => (Time.GetTicksMsec() - _startMsec) / 1000f;
	
	private bool _running;
	
	public void Start(){
		_running = true;
		Launch();
		// Velocity = Vector3.Forward.Rotated(Vector3.Up, GD.Randf() * Mathf.Tau) * CurrentSpeed;
	}
	
	public void Reset(){
		Position = new Vector3();
		Launch();
	}

	private void Launch(){
		_speedOffset = 0f;
		_startMsec = Time.GetTicksMsec();
		Velocity = Vector3.Forward * CalculateSpeed();
	}
	
	public override void _PhysicsProcess(double delta) {
		
		if (!Multiplayer.IsServer() || !_running)
			return;

		var collision = MoveAndCollide(Velocity * (float)delta);
		if (collision != null) {
			Bounce(collision);
			Velocity = new Vector3(Velocity.X, 0, Velocity.Z).Normalized() * CurrentSpeed;
		}
		
		if (Multiplayer.GetPeers().Length > 0)
			Rpc(MethodName.SyncBall, GlobalPosition);
	}

	private void Bounce(KinematicCollision3D collision){
		
		var collider = collision.GetCollider();
		if (collider is Paddle paddle) {
			if (collision.GetNormal().IsEqualApprox(-paddle.GlobalBasis.Z)) {
				
				Velocity = paddle.ParentZone.PaddleBounce(GlobalPosition, Velocity);
				return;
			}
		}
		GD.Print(collider.GetType().Name);
		Velocity = Velocity.Bounce(collision.GetNormal());

	}

	private float CalculateSpeed(){
		_speedOffset = Mathf.Log((Time.GetTicksMsec() - _startMsec) / (1000f * _rampScale) + 1);
		
		return _baseSpeed * (1 + _speedOffset);
		
	}

	
	[Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable)]
	private void SyncBall(Vector3 pos)
	{
		GlobalPosition = pos;
	}
	
}
