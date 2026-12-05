using Godot;

[Tool, GlobalClass]
public partial class AlertReaction : BTAction
{
    [Export] public string Animation = "alert";

    private HostileMovement _body;
    private Senses _senses;
    private Animator _animator;
    private bool _skip;

    public override void _Setup()
    {
        _body = (HostileMovement)Agent;
        _senses = Agent.GetNode<Senses>("Senses");
        _animator = Agent.GetNode<Animator>("Animator");
    }

    public override string _GenerateName() => "AlertReaction";

    public override void _Enter()
    {
        _skip = Blackboard.HasVar("reacted") && Blackboard.GetVar("reacted").AsBool();
        if (_skip) return;

        Blackboard.SetVar("reacted", true);
        _body.Target = null;
        _body.Stop();
        _animator.PlayAction(Animation);
    }

    public override Status _Tick(double delta)
    {
        if (_skip) return Status.Success;
        if (_senses.Player == null) return Status.Failure;

        _body.FaceToward(_senses.Player.GlobalPosition, (float)delta);
        return _animator.ActionPlaying ? Status.Running : Status.Success;
    }
}