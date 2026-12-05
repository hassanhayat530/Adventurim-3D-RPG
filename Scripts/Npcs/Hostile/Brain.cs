using Godot;

public partial class Brain : Node
{
    private enum State { Idle, Roam, Chase }

    [Export] private HostileMovement _body;
    [Export] private Area3D _detectionArea;   // sphere around the skeleton

    [Export] public float RoamRadius = 10f;
    [Export] public float RoamSpeed = 2f;
    [Export] public float ChaseSpeed = 5f;
    [Export] public Vector2 IdleTimeRange = new(2f, 5f);
    [Export] public float ViewAngle = 100f;      // total FOV in degrees
    [Export] public float LoseDistance = 20f;    // give up the chase beyond this
    [Export(PropertyHint.Layers3DPhysics)] public uint SightBlockMask = 1; // walls/level layer

    private State _state;
    private Vector3 _home;
    private float _idleLeft;
    private Node3D _player;
    private readonly RandomNumberGenerator _rng = new();

    public override void _Ready()
    {
        _rng.Randomize();
        _home = _body.GlobalPosition;

        _detectionArea.BodyEntered += b => { if (b.IsInGroup("player")) _player = b; };
        _detectionArea.BodyExited += b =>
        {
            if (b == _player && _state != State.Chase) _player = null;
        };

        EnterIdle();
    }

    public override void _PhysicsProcess(double delta)
    {
        switch (_state)
        {
            case State.Idle:
                if (CanSeePlayer()) { EnterChase(); break; }
                _idleLeft -= (float)delta;
                if (_idleLeft <= 0f) EnterRoam();
                break;

            case State.Roam:
                if (CanSeePlayer()) { EnterChase(); break; }
                if (!_body.HasTarget) EnterIdle();   // arrived
                break;

            case State.Chase:
                if (_player == null || _body.GlobalPosition.DistanceTo(_player.GlobalPosition) > LoseDistance)
                {
                    _player = null;
                    _home = _body.GlobalPosition;    // roam around where it lost you
                    EnterIdle();
                }
                break;
        }
    }

    private void EnterIdle()
    {
        _state = State.Idle;
        _body.Stop();
        _idleLeft = _rng.RandfRange(IdleTimeRange.X, IdleTimeRange.Y);
    }

    private void EnterRoam()
    {
        _state = State.Roam;

        float angle = _rng.RandfRange(0f, Mathf.Tau);
        float dist = _rng.RandfRange(RoamRadius * 0.3f, RoamRadius);
        Vector3 candidate = _home + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * dist;

        // Snap to the navmesh so we never target a wall or collidable object
        Vector3 point = NavigationServer3D.MapGetClosestPoint(
            _body.GetWorld3D().NavigationMap, candidate);

        _body.Speed = RoamSpeed;
        _body.SetTarget(point);
    }

    private void EnterChase()
    {
        _state = State.Chase;
        _body.Speed = ChaseSpeed;
        _body.Target = _player;   // repath timer now follows the player
    }

    private bool CanSeePlayer()
    {
        if (_player == null) return false;

		// Setting points. Global Position is usually at the body's feet.
		// So lift point 1 to skeleton's eye level and point 2 to player's chest level.
        Vector3 eye = _body.GlobalPosition + Vector3.Up * 1.5f;
        Vector3 chest = _player.GlobalPosition + Vector3.Up * 1.0f;

        // Field-of-view check (model faces +Z)
		// Get vector pointing from skeleton to player and then flatten it
		// because we only check if the skeleton faces the right way (not up or down)
        Vector3 flat = _player.GlobalPosition - _body.GlobalPosition;
        flat.Y = 0f;
        if (flat.LengthSquared() > 0.001f) // if not standing on the same spot
        {
			// GlobalBasis.Z is the direction the skeleton's local Z axis points in the world.
			// Normalized() shrinks the vector to length 1, so only its direction matters, not the distance
			// AngleTo returns the angle between "where I'm looking" and "where the player is", in radians.
			// We then convert the angle to degrees using RadToDeg
            float angle = Mathf.RadToDeg(_body.GlobalBasis.Z.AngleTo(flat.Normalized()));
            if (angle > ViewAngle * 0.5f) return false;
        }

        // Line-of-sight check: anything on the mask between us blocks the view
        var query = PhysicsRayQueryParameters3D.Create(eye, chest, SightBlockMask); // sets a beam with a collision mask (3rd arg)
        query.Exclude = [_body.GetRid()]; // ignore skeleton's own collider
        return _body.GetWorld3D().DirectSpaceState.IntersectRay(query).Count == 0; // return if ray/beam hits nothing
    }
}