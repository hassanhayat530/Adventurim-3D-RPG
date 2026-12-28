using Godot;

[Tool, GlobalClass]
public partial class CastSpell : BTAction
{
    [Export] public string Animation = "cast";
    [Export] public PackedScene Projectile;
    [Export] public float ReleaseTime = 0.5f;    // seconds into the animation
    [Export] public NodePath MuzzlePath = "Muzzle";

    private HostileMovement _body;
    private Senses _senses;
    private Animator _animator;
    private Node3D _muzzle;
    private double _elapsed;
    private bool _released;

    public override void _Setup()
    {
        _body = (HostileMovement)Agent;
        _senses = Agent.GetNode<Senses>("Senses");
        _animator = Agent.GetNode<Animator>("Animator");
        _muzzle = Agent.GetNode<Node3D>(MuzzlePath);
    }

    public override string _GenerateName() => "CastSpell";

    public override void _Enter()
    {
        _elapsed = 0;
        _released = false;
        _body.Target = null;
        _body.Stop();
        _animator.PlayAction(Animation);
    }

    public override Status _Tick(double delta)
    {
        Node3D player = _senses.Player;
        if (player == null) return Status.Failure;

        _elapsed += delta;
        _body.FaceToward(player.GlobalPosition, (float)delta);

        if (!_released && _elapsed >= ReleaseTime)
        {
            _released = true;
            Fire(player);
        }

        return _animator.ActionPlaying ? Status.Running : Status.Success;
    }

    private void Fire(Node3D player)
    {
        if (Projectile == null) return;

        var bolt = Projectile.Instantiate<Projectile>();
        _body.GetTree().CurrentScene.AddChild(bolt);   // not a child of the wraith
        bolt.GlobalPosition = _muzzle.GlobalPosition;
        bolt.Launch((_senses.AimPoint.GlobalPosition - _muzzle.GlobalPosition).Normalized(), _body);
    }
}