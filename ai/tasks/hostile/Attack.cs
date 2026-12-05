using Godot;

[Tool, GlobalClass]
public partial class Attack : BTAction
{
    [Export] public string[] Animations = { "attack" };
    [Export] public float HitTime = 0.4f;    // seconds into the swing when damage lands
    [Export] public float HitRange = 2.5f;
    [Export] public float Damage = 10f;

    private HostileMovement _body;
    private Senses _senses;
    private Animator _animator;
    private readonly RandomNumberGenerator _rng = new();
    private double _elapsed;
    private bool _hitDone;

    public override void _Setup()
    {
        _body = (HostileMovement)Agent;
        _senses = Agent.GetNode<Senses>("Senses");
        _animator = Agent.GetNode<Animator>("Animator");
        _rng.Randomize();
    }

    public override string _GenerateName() => "Attack";

    public override void _Enter()
    {
        _elapsed = 0;
        _hitDone = false;
        _body.Target = null;
        _body.Stop();

        if (Animations.Length > 0)
            _animator.PlayAction(Animations[_rng.RandiRange(0, Animations.Length - 1)]);
    }

    public override Status _Tick(double delta)
    {
        Node3D player = _senses.Player;
        if (player == null) return Status.Failure;

        _elapsed += delta;

        if (!_hitDone)
        {
            _body.FaceToward(player.GlobalPosition, (float)delta);   // track during wind-up only

            if (_elapsed >= HitTime)
            {
                _hitDone = true;
                if (_body.GlobalPosition.DistanceTo(player.GlobalPosition) <= HitRange
                    && player.HasMethod("TakeDamage"))
                    player.Call("TakeDamage", Damage);
            }
        }

        return _animator.ActionPlaying ? Status.Running : Status.Success;
    }
}