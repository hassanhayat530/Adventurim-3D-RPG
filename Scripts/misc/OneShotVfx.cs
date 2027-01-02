using Godot;

// Root of an effect that plays once as soon as it's added to the scene, then frees itself.
// Every GpuParticles3D child needs One Shot on.
public partial class OneShotVfx : Node3D
{
    [Export] public Light3D Flash { get; set; }   // optional
    [Export] public float FlashTime { get; set; } = 0.15f;

    private int _playing;

    public override void _Ready()
    {
        foreach (Node child in GetChildren())
        {
            if (child is not GpuParticles3D particles) continue;
            if (!particles.OneShot)
            {
                GD.PushWarning($"{Name}/{particles.Name}: One Shot is off, so it isn't played");
                continue;
            }

            _playing++;
            particles.Finished += OnFinished;
            particles.Restart();
        }

        if (Flash != null)
            CreateTween().TweenProperty(Flash, "light_energy", 0f, FlashTime);

        if (_playing == 0) QueueFree();
    }

    private void OnFinished()
    {
        if (--_playing == 0) QueueFree();
    }
}
