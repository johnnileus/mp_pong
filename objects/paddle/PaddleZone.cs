using Godot;

public partial class PaddleZone : Node3D{

    [Export] public bool Active;

    [Export] private Node3D _left;
    [Export] private Node3D _right;
    [Export] private float _paddleSize;
    
    [Export] private float _maxBounceOffset = 45f;
    [Export] private float _maxSpeed = 1f;
    [Export] private float _acceleration = 16f;
    [Export] private float _deceleration = 20f; 

    private float _pos = .5f;
    private float _vel;

    public int PlayerID;
    
    [Export] private PackedScene _aliveModel;
    [Export] private PackedScene _deadModel;
    [Export] private Paddle _paddle;
    [Export] private PlayerGoal _goalCollider;
    [Export] private Node3D _cameraNode;

    public Transform3D CameraTransform;

    private Node3D _paddleZoneModel;

    // Called when the node enters the scene tree for the first time.
    public override void _Ready(){

       GameManager.Instance.PlayerLost += OnPlayerLost;
       CameraTransform = _cameraNode.Transform;
       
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
       if (!Active) return;
       if (IsMultiplayerAuthority()) {
          float input = Input.GetAxis("player_left", "player_right");
          float rate = Mathf.IsZeroApprox(input) ? _deceleration : _acceleration;
          _vel = Mathf.MoveToward(_vel, input * _maxSpeed, rate * (float)delta);

          float next = _pos + _vel * (float)delta;
          _pos = Mathf.Clamp(next, 0, 1);
          if (_pos != next) _vel = 0f;

          if (Multiplayer.GetPeers().Length == 0) return;
          
          Rpc(MethodName.SyncPos, _pos);
       }
       else {
          
       }
  
       UpdatePaddlePosition();

    }

    public Vector3 PaddleBounce(Vector3 ballPos, Vector3 velocity){
       Vector3 offset = ballPos - _paddle.GlobalPosition;
       float displacement = Mathf.Clamp(offset.Dot(GlobalBasis.X) / (_paddleSize / 2), -1, 1);

       float scale = velocity.Normalized().Dot(GlobalBasis.Z);
       Vector3 result = velocity.Bounce(GlobalBasis.Z).Rotated(Vector3.Up, Mathf.DegToRad(-displacement * _maxBounceOffset * scale));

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