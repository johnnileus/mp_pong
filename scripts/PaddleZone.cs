using Godot;
using System;

public partial class PaddleZone : Node3D{

	[Export] public bool Active;
	
	[Export] private Node3D _left;
	[Export] private Node3D _right;
	[Export] private float _speed;
	[Export] private float _paddleSize;

	[Export] private PackedScene _aliveModel;
	[Export] private PackedScene _deadModel;
	

	[Export] private float _maxBounceOffset = 45f;
	private float _pos; // 0 - 1

	public int PlayerID;

	[Export] private Paddle _paddle;
	[Export] private PlayerGoal _goalCollider;

	private Node3D _paddleZoneModel;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready(){
		
		
		
		GameManager.Instance.PlayerLost += OnPlayerLost;

		_paddleZoneModel = _aliveModel.Instantiate<Node3D>();
		AddChild(_paddleZoneModel);
		
		_pos = .5f;
		UpdatePaddlePosition();
		_goalCollider.BallEntered += BallEnteredGoal;
		_paddle.ParentZone = this;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta){
		DebugDraw3D.DrawLine(GlobalPosition, GlobalPosition + GlobalBasis.X * 10);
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
	
	public Vector3 PaddleBounce(Vector3 ballPos, Vector3 Velocity){

		Vector3 offset = ballPos - _paddle.GlobalPosition;
		float displacement = Mathf.Clamp(offset.Dot(GlobalBasis.X) / (_paddleSize / 2), -1, 1);

		float scale = Velocity.Normalized().Dot(GlobalBasis.Z);
		Vector3 result = Velocity.Bounce(GlobalBasis.Z).Rotated(Vector3.Up, Mathf.DegToRad(-displacement * _maxBounceOffset * scale));

		return result;
	}
	
	private void UpdatePaddlePosition(){
		_paddle.GlobalPosition = _left.GlobalPosition.Lerp(_right.GlobalPosition, _pos);
	}
	
	private void BallEnteredGoal(Ball ball){
		GameManager.Instance.OnGoalConceded(PlayerID, ball);
	}

	private void OnPlayerLost(int id){

		GD.Print($"{id} {PlayerID} {Multiplayer.GetUniqueId()}");
		if (id == PlayerID) {
			Rpc(MethodName.RemovePaddle);
		}
	}
	
	[Rpc(MultiplayerApi.RpcMode.AnyPeer, CallLocal = true, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
	private void RemovePaddle(){
		_paddleZoneModel.QueueFree();
		_paddleZoneModel = _deadModel.Instantiate<Node3D>();
		AddChild(_paddleZoneModel);
		Active = false;

	}
	
	[Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable)]
	private void SyncPos(float pos)
	{
		_pos = pos;
		UpdatePaddlePosition();
	}
	
}
