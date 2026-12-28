using Godot;

public partial class Animator : Node
{
    [Export] private HostileMovement _body;
    [Export] private AnimationPlayer _anim;
    [Export] public string IdleAnim = "Idle_2";
    [Export] public string WalkAnim = "Walk_2";
    [Export] public string RunAnim = "Walk_1";
    [Export] public float RunThreshold = 3.5f;
    
    public bool ActionPlaying { get; private set; }
    private string _action = "";
    private float _smoothSpeed;

    public override void _Ready() => _anim.AnimationFinished += OnAnimationFinished;

    public void PlayAction(string name)
    {
        if (!_anim.HasAnimation(name))
        {
            GD.PushWarning($"SkeletonAnimator: no animation '{name}'");
            return;
        }
        _action = name;
        ActionPlaying = true;
        _anim.Play(name, 0.1);
    }

    private void OnAnimationFinished(StringName animName)
    {
        if (ActionPlaying && animName.ToString() == _action)
            ActionPlaying = false;
    }

    public override void _Process(double delta)
    {
        if (ActionPlaying) return;

        float speed = new Vector2(_body.Velocity.X, _body.Velocity.Z).Length();
        _smoothSpeed = Mathf.Lerp(_smoothSpeed, speed, 1f - Mathf.Exp(-10f * (float)delta));

        string wanted = _smoothSpeed < 0.3f ? IdleAnim
                    : _smoothSpeed < RunThreshold ? WalkAnim
                    : RunAnim;

        if (_anim.CurrentAnimation != wanted)
            _anim.Play(wanted, 0.2);
    }
}