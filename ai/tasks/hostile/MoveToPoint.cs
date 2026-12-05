using Godot;

[Tool, GlobalClass]
public partial class MoveToPoint : BTAction
{
    [Export] public float MoveSpeed = 2f;

    private HostileMovement _body;

    public override void _Setup() => _body = (HostileMovement)Agent;

    public override string _GenerateName() => "MoveToPoint";

    public override void _Enter()
    {
        _body.Speed = MoveSpeed;
        _body.SetTarget(Blackboard.GetVar("roam_point").AsVector3());
    }

    public override void _Exit() => _body.Stop();

    public override Status _Tick(double delta) => _body.Result switch
    {
        HostileMovement.MoveResult.Arrived => Status.Success,
        HostileMovement.MoveResult.Stuck   => Status.Failure,
        _                                  => Status.Running,
    };
}