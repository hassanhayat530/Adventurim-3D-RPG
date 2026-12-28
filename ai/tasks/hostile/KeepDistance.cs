using Godot;

[Tool, GlobalClass]
public partial class KeepDistance : BTAction
{
    [Export] public float MinDistance = 6f;     // closer than this: retreat
    [Export] public float MaxDistance = 11f;    // farther than this: approach
    [Export] public float MoveSpeed = 3.5f;
    [Export] public float RetreatStep = 4f;

    private HostileMovement _body;
    private Senses _senses;

    public override void _Setup()
    {
        _body = (HostileMovement)Agent;
        _senses = Agent.GetNode<Senses>("Senses");
    }

    public override string _GenerateName() => "KeepDistance";

    public override void _Enter() => _body.FaceMovement = false;   // we face the player, not the path

    public override void _Exit()
    {
        _body.Target = null;
        _body.Stop(); 
        _body.FaceMovement = true;
    }

    public override Status _Tick(double delta)
    {
        if (!_senses.IsAlerted || _senses.Player == null)
            return Status.Failure;

        Vector3 playerPos = _senses.Player.GlobalPosition;
        float dist = _body.GlobalPosition.DistanceTo(playerPos);

        _body.Speed = MoveSpeed;
        _body.FaceToward(playerPos, (float)delta);   // always face the player

        if (dist < MinDistance)
        {
            _body.Target = null;
            if (!_body.HasTarget || _body.Result == HostileMovement.MoveResult.Arrived)
                _body.MoveAwayFrom(playerPos, RetreatStep);   // cornered: just stands and casts
        }
        else if (dist > MaxDistance)
        {
            _body.Target = _senses.Player;
            if (!_body.HasTarget) _body.SetTarget(playerPos);
        }
        else
        {
            _body.Target = null;
            _body.Stop();
        }

        return Status.Running;
    }
}