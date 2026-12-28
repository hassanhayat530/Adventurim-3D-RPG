using Godot;

public partial class Projectile : Area3D
{
    [Export] public float Speed = 14f;
    [Export] public float Damage = 8f;
    [Export] public float Lifetime = 5f;

    private Vector3 _direction;
    private Node3D _shooter;

    public void Launch(Vector3 direction, Node3D shooter)
    {
        _direction = direction;
        _shooter = shooter;
    }

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
        GetTree().CreateTimer(Lifetime).Timeout += QueueFree;
    }

    public override void _PhysicsProcess(double delta)
        => GlobalPosition += _direction * Speed * (float)delta;

    private void OnBodyEntered(Node3D body)
    {
        if (body == _shooter) return;   // spawns inside the caster's collider

        if (body.IsInGroup("player") && body.HasMethod("TakeDamage"))
            body.Call("TakeDamage", Damage);

        QueueFree();   // also despawns on collidable objects (on layer 1)
    }
}