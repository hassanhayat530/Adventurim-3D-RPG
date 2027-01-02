using Godot;

public partial class Weapon : Node3D
{
    [Export] public AnimationPlayer animationPlayer { get; set; }
    [Export] public float Damage { get; set; } = 10f;
    [Export] public float SpeedScale = 1.3f;
    [Export] public PackedScene HitVfx { get; set; }
    [Export] public PackedScene SlashVfx { get; set; }

    private const float ChargeHoldTime = 0.3f;
    private const float StrikeTime = 0.42f;  // point in "Attack" where the blade is extended
    private const float BladeReach = 0.65f;  // metres from camera to blade tip at StrikeTime
    private const float Penetration = 0.5f;  // metres the tip goes past the middle of the enemy
    private const float MaxReachScale = 5.5f;
    private const float StrikeYaw = 0.15f;   // radians, turns the blade in towards the crosshair
    private const float StrikePitch = -0.5f;  // radians, brings the blade down into the body
    private const float RetractSpeed = 8f;   // 1 / seconds to return to rest
    private const float VfxDrop = 0.4f;      // metres below the contact point, which is level with the eyes

    private bool sheathed = true;
    private bool charging = false;   // button held, attack wind-up in progress
    private bool attacking = false;  // release animation in progress

    private ShapeCast3D _attackCast;
    private HostileMovement _target;
    private Vector3 _hitPoint;       // contact point, in the target's local space
    private float _reachScale = 1f;  // scale that puts the blade tip through the target, 1 when there is none
    private float _reach;            // 0 = at rest, 1 = fully extended
    private bool _struck;

    private bool Busy => animationPlayer.IsPlaying() || charging || attacking;

    public override void _Ready()
    {
        _attackCast = GetNode<ShapeCast3D>("../../AttackCast");

        animationPlayer.SpeedScale = SpeedScale;
        animationPlayer.PlayBackwards("Sheathe");
    }

    public override void _Process(double delta)
    {
        UpdateReach((float)delta);

        // Hold the wind-up pose once the charge point is reached
        if (charging
            && animationPlayer.IsPlaying()
            && animationPlayer.CurrentAnimation == "Attack"
            && animationPlayer.CurrentAnimationPosition >= ChargeHoldTime)
        {
            animationPlayer.Pause();
        }

        if (Input.IsActionJustPressed("sheathe") && !Busy)
        {
            sheathed = !sheathed;
            if (sheathed)
                animationPlayer.PlayBackwards("Sheathe");
            else
                animationPlayer.Play("Sheathe");
        }

        if (Input.IsActionJustPressed("attack"))
        {
            PlayChargeAnimation();
        }
        if (Input.IsActionJustReleased("attack"))
        {
            PlayReleaseAnimation();
        }
    }

    // The weapon's origin is the camera, so scaling it keeps its size on screen
    // but pushes the blade deeper into the world, and into the enemy.
    private void UpdateReach(float delta)
    {
        if (attacking && animationPlayer.IsPlaying())
        {
            float time = (float)animationPlayer.CurrentAnimationPosition;
            _reach = _target == null ? 0f : Mathf.SmoothStep(ChargeHoldTime, StrikeTime, time);
            if (time >= StrikeTime) Strike();
        }
        else
        {
            _reach = Mathf.MoveToward(_reach, 0f, RetractSpeed * delta);
        }

        Rotation = new Vector3(StrikePitch, StrikeYaw, 0f) * _reach;
        Scale = Vector3.One * Mathf.Lerp(1f, _reachScale, _reach);
    }

    public void PlayChargeAnimation()
    {
        if (sheathed || Busy) return;

        charging = true;
        animationPlayer.Play("Attack");
    }

    public async void PlayReleaseAnimation()
    {
        if (!charging) return;

        charging = false;
        attacking = true;
        BeginStrike();

        // Resumes from the paused position (or continues if not yet paused)
        animationPlayer.Play("Attack");
        await ToSignal(animationPlayer, AnimationPlayer.SignalName.AnimationFinished);
        Strike();   // in case a slow frame skipped the strike window

        animationPlayer.Play("RESET");
        attacking = false;
    }

    // Only extend the reach when an enemy is in front, so the blade stays out of walls
    private void BeginStrike()
    {
        _struck = false;
        _reachScale = 1f;
        _target = FindTarget();
        if (_target == null) return;

        Vector3 toTarget = _target.GlobalPosition - _attackCast.GlobalPosition;
        toTarget.Y = 0;
        _reachScale = Mathf.Clamp((toTarget.Length() + Penetration) / BladeReach, 1f, MaxReachScale);
    }

    private HostileMovement FindTarget()
    {
        _attackCast.ForceShapecastUpdate();
        for (int i = 0; i < _attackCast.GetCollisionCount(); i++)
        {
            if (_attackCast.GetCollider(i) is HostileMovement enemy)
            {
                _hitPoint = enemy.ToLocal(_attackCast.GetCollisionPoint(i));
                return enemy;
            }
        }
        return null;
    }

    private void Strike()
    {
        if (_struck) return;
        _struck = true;

        if (!IsInstanceValid(_target)) return;

        SpawnVfx(HitVfx);
        SpawnVfx(SlashVfx);
        _target.GetNode<CombatantComponent>("CombatantComponent").TakeDamage(Damage);
    }

    private void SpawnVfx(PackedScene vfxScene)
    {
        if (vfxScene == null)
        {
            GD.PushWarning($"{Name}: a hit or slash vfx scene is not assigned, so it isn't spawned");
            return;
        } 

        // Plays and frees itself, see OneShotVfx
        var vfx = vfxScene.Instantiate<Node3D>();
        _target.AddChild(vfx);
        vfx.GlobalPosition = _target.ToGlobal(_hitPoint) + Vector3.Down * VfxDrop;
        vfx.LookAt(GlobalPosition);   // -Z towards the camera, so sparks fly off the body
    }
}
