using Godot;

[Tool, GlobalClass]
public partial class InAttackRange : BTCondition
{
    [Export] public float MinRange = 0f;
    [Export] public float Range = 2f;
    [Export] public bool RequireLineOfSight = false;

    private Node3D _body;
    private Senses _senses;

    public override void _Setup()
    {
        _body = (Node3D)Agent;
        _senses = Agent.GetNode<Senses>("Senses");
    }

    public override string _GenerateName() => $"InAttackRange ({MinRange}-{Range})";

    public override Status _Tick(double delta)
    {
        if (_senses.Player == null) return Status.Failure;

        float dist = _body.GlobalPosition.DistanceTo(_senses.Player.GlobalPosition);
        if (dist < MinRange || dist > Range) return Status.Failure;
        if (RequireLineOfSight && !_senses.HasLineOfSight()) return Status.Failure;

        return Status.Success;
    }
}