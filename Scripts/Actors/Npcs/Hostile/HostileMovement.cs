using Godot;

public partial class HostileMovement : CharacterBody3D
{
    [Export] private NavigationAgent3D _navigationAgent;
    [Export] public float Speed = 5.0f;
    [Export] public float TurnSpeed = 8.0f;
    [Export] private Timer _repathTimer;
    [Export] private BTPlayer _btPlayer;
    [Export] private CollisionShape3D collider;
    [Export] private CombatantComponent _combComp;
    [Export] public Node3D Target;
    [Export] public bool UseGravity = true;
    [Export] public bool FaceMovement = true;   // false: the AI controls facing
    [Export] public bool TakesDebugDamage = false;

    private bool _hasTarget;
    private float _stuckTime;

    public enum MoveResult { Idle, Moving, Arrived, Stuck }
    public MoveResult Result { get; private set; } = MoveResult.Idle;
    public bool HasTarget => _hasTarget;

    public override void _Ready()
    {
        _combComp.TakesDebugDamage = TakesDebugDamage;
        _combComp.Died += OnDeath;

        _repathTimer.Timeout += OnRepathTimeout;
    }

    private void OnRepathTimeout()
    {
        if (Target != null)
            SetTarget(Target.GlobalPosition);
    }

    public void SetTarget(Vector3 position)
    {
        _navigationAgent.TargetPosition = position;
        _hasTarget = true;
        Result = MoveResult.Moving;
        _stuckTime = 0f;
    }

    public void FaceToward(Vector3 position, float dt)
    {
        Vector3 dir = position - GlobalPosition;
        dir.Y = 0;
        if (dir.LengthSquared() < 0.001f) return;

        float yaw = Mathf.LerpAngle(Rotation.Y, Mathf.Atan2(dir.X, dir.Z), TurnSpeed * dt);
        Rotation = new Vector3(Rotation.X, yaw, Rotation.Z);
    }


    // Retreat: pick a point directly away from 'from'. False when cornered.
    public bool MoveAwayFrom(Vector3 from, float distance)
    {
        Vector3 dir = GlobalPosition - from;
        dir.Y = 0;
        if (dir.LengthSquared() < 0.001f) dir = GlobalBasis.Z;
        dir = dir.Normalized();

        Rid map = GetWorld3D().NavigationMap;
        Vector3 point = NavigationServer3D.MapGetClosestPoint(map, GlobalPosition + dir * distance);

        if (point.DistanceTo(GlobalPosition) < 0.5f) return false;   // nowhere to go
        SetTarget(point);
        return true;
    }

    public void Stop()
    {
        _hasTarget = false;
        Result = MoveResult.Idle;
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        Vector3 velocity = Velocity;
        bool moving = false;

        if (_hasTarget && !_navigationAgent.IsNavigationFinished())
        {
            moving = true;
            Vector3 dir = _navigationAgent.GetNextPathPosition() - GlobalPosition;
            dir.Y = 0;
            dir = dir.Normalized();

            velocity.X = dir.X * Speed;
            velocity.Z = dir.Z * Speed;

            if (dir != Vector3.Zero && FaceMovement)
            {
                float targetYaw = Mathf.Atan2(dir.X, dir.Z);
                float yaw = Mathf.LerpAngle(Rotation.Y, targetYaw, TurnSpeed * dt);
                Rotation = new Vector3(Rotation.X, yaw, Rotation.Z);
            }

            if (UseGravity && !IsOnFloor())
                velocity += GetGravity() * dt;
        }
        else
        {
            if (_hasTarget) Result = MoveResult.Arrived;
            _hasTarget = false;
            velocity.X = 0;
            velocity.Z = 0;
        }

        if (!IsOnFloor())
            velocity += GetGravity() * dt;

        Velocity = velocity;
        MoveAndSlide();

        if (moving)
        {
            float actual = new Vector2(Velocity.X, Velocity.Z).Length();
            _stuckTime = actual < Speed * 0.2f ? _stuckTime + dt : 0f;

            if (_stuckTime > 0.6f)
            {
                _hasTarget = false;
                Result = MoveResult.Stuck;
            }
        }
    }

    private void OnDeath()
    {
        Stop();
        _btPlayer.Active = false;
        SetPhysicsProcess(false);
        collider.Disabled = true;

        GlobalScript.Instance.Player.GainXP(_combComp.Definition.XPReward);
    }
}