using Godot;
using System;

public partial class PaddleZone : Node3D{

	[Export] public bool Active;
	
	[Export] private Node3D _left;
	[Export] private Node3D _right;
	[Export] private float _speed;
	[Export] private float _paddleSize;

	[Export] private float _maxBounceAngle;
	private float _pos; // 0 - 1
	private bool _wasMoving;

	public int playerID;

	[Export] private Paddle _paddle;
	[Export] private PlayerGoal _goalCollider;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready(){
		_pos = .5f;
		UpdatePaddlePosition();
		_goalCollider.BallEntered += OnGoalConceded;
		_paddle.ParentZone = this;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta){
		
		if (!Active || !IsMultiplayerAuthority())
			return;

		
		float dir = Input.GetAxis("player_left", "player_right");
		bool moving = !Mathf.IsZeroApprox(dir);
		if (moving)
			_pos = Mathf.Clamp(_pos + dir * _speed * (float)delta, 0, 1);
		UpdatePaddlePosition();
		
		
		if (Multiplayer.GetPeers().Length == 0)
			return;
		
		if (moving) {
			Rpc(MethodName.SyncPos, _pos);                 // unreliable, every tick while moving
		}
	}

	// change this, caps at max bounce angle no matter what, and bounces off the sides wrong
	public Vector3 PaddleBounce(Vector3 ballPos, float speed){
		Vector3 localPos = ToLocal(ballPos);
		float offset = Mathf.Clamp(localPos.X / (_paddleSize / 2f), -1f, 1f);
		
		float angle = Mathf.DegToRad(offset * _maxBounceAngle);
		Vector3 normal = -GlobalTransform.Basis.Z;
		Vector3 dir = normal.Rotated(Vector3.Up, -angle);
		GD.Print($"{angle} {dir} {normal}");
		return dir.Normalized() * speed;
	}
	
	private void UpdatePaddlePosition(){
		_paddle.GlobalPosition = _left.GlobalPosition.Lerp(_right.GlobalPosition, _pos);
	}
	
	
	private void OnGoalConceded(Ball ball){
		GameManager.Instance.OnGoalConceded(playerID, ball);
	}
	
	[Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable)]
	private void SyncPos(float pos)
	{
		_pos = pos;
		UpdatePaddlePosition();
	}
	
}
