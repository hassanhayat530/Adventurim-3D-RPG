using Godot;

[Tool, GlobalClass]
public partial class ChasePlayer : BTAction
{
    [Export] public float ChaseSpeed = 5f;
    [Export] public float StopDistance = 1.8f;
    [Export] public float ResumeMargin = 0.5f;

    private bool _holding;
    private HostileMovement _body;
    private Senses _senses;

    public override void _Enter() => _holding = false;

    public override void _Setup()
    {
        _body = (HostileMovement)Agent;
        _senses = Agent.GetNode<Senses>("Senses");
    }

    public override string _GenerateName() => "ChasePlayer";

    public override void _Exit()
    {
        _body.Target = null;
        _body.Stop();
    }

    public override Status _Tick(double delta)
    {
        if (!_senses.IsAlerted || _senses.Player == null)
            return Status.Failure;

        Vector3 playerPos = _senses.Player.GlobalPosition;
        float dist = _body.GlobalPosition.DistanceTo(playerPos);

        if (_holding)
        {
            if (dist > StopDistance + ResumeMargin) _holding = false;
        }
        else if (dist <= StopDistance)
        {
            _holding = true;
        }

        if (_holding)
        {
            _body.Target = null;   // stop the repath timer from pulling us forward
            _body.Stop();
            _body.FaceToward(playerPos, (float)delta);
            return Status.Running;
        }

        _body.Speed = ChaseSpeed;
        _body.Target = _senses.Player;
        if (!_body.HasTarget)
            _body.SetTarget(playerPos);

        return Status.Running;
    }
}