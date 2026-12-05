using Godot;

public partial class Senses : Node
{
    [Export] private HostileMovement _body;
    [Export] private Area3D _detectionArea;
    [Export] public float ViewAngle = 100f;
    [Export] public float LoseDistance = 20f;
    [Export(PropertyHint.Layers3DPhysics)] public uint SightBlockMask = 1;

    public Node3D Player { get; private set; }
    public bool IsAlerted { get; private set; }

    public override void _Ready()
    {
        _detectionArea.BodyEntered += b => 
        { 
            if (b.IsInGroup("player"))
            {
                Player = b;
                GD.Print($"Obtained player node: {Player.Name}");
            } 
        };
        _detectionArea.BodyExited += b =>
        {
            if (b == Player && !IsAlerted) Player = null;
        };
    }

    public override void _PhysicsProcess(double delta)
    {
        if (!IsAlerted)
        {
            if (CanSeePlayer()) IsAlerted = true;
        }
        else if (Player == null || _body.GlobalPosition.DistanceTo(Player.GlobalPosition) > LoseDistance)
        {
            IsAlerted = false;
            Player = null;
        }
    }

    private bool CanSeePlayer()
    {
        if (Player == null) return false;

		// Setting points. Global Position is usually at the body's feet.
		// So lift point 1 to skeleton's eye level and point 2 to player's chest level.
        Vector3 eye = _body.GlobalPosition + Vector3.Up * 1.5f;
        Vector3 chest = Player.GlobalPosition + Vector3.Up * 1.0f;

        // Field-of-view check (model faces +Z)
		// Get vector pointing from skeleton to player and then flatten it
		// because we only check if the skeleton faces the right way (not up or down)
        Vector3 flat = Player.GlobalPosition - _body.GlobalPosition;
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