using Godot;

[Tool, GlobalClass]
public partial class InAttackRange : BTCondition
{
    [Export] public float Range = 2f;

    private Node3D _body;
    private Senses _senses;

    public override void _Setup()
    {
        _body = (Node3D)Agent;
        _senses = Agent.GetNode<Senses>("Senses");
    }

    public override string _GenerateName() => $"InAttackRange ({Range})";

    public override Status _Tick(double delta)
    {
        if (_senses.Player == null) return Status.Failure;
        return _body.GlobalPosition.DistanceTo(_senses.Player.GlobalPosition) <= Range
            ? Status.Success : Status.Failure;
    }
}