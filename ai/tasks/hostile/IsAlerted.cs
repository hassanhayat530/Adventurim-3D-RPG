using Godot;

[Tool, GlobalClass]
public partial class IsAlerted : BTCondition
{
    private Senses _senses;

    public override void _Setup() => _senses = Agent.GetNode<Senses>("Senses");

    public override string _GenerateName() => "IsAlerted";

    public override Status _Tick(double delta) =>
        _senses.IsAlerted ? Status.Success : Status.Failure;
}