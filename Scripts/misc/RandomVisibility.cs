using Godot;

[GlobalClass]
public partial class RandomVisibility : Node3D
{
    [Export(PropertyHint.Range, "0,1")]
    public float spawnChance { get; set; } = 0.5f;

    [Export] public Godot.Collections.Array<RandomVisibility> conflictingObjects { get; set; } = new();

    // Set true for props outside generated rooms, where nothing calls Decide().
    [Export] public bool decideOnReady { get; set; } = false;

    private bool _decided;
    private bool _suppressed;

    public override void _Ready()
    {
        Visible = false;              // stay hidden until the decision is made
        if (decideOnReady) Decide();
    }

    public void Decide()
    {
        if (_decided) return;
        _decided = true;

        if (_suppressed)
        {
            QueueFree();
            return;
        }

        if (GD.Randf() >= spawnChance)
        {
            QueueFree();
            return;
        }

        Visible = true;

        foreach (RandomVisibility other in conflictingObjects)
        {
            if (other == null || !IsInstanceValid(other)) continue;
            other.Suppress();
        }
    }

    private void Suppress()
    {
        _suppressed = true;
        if (_decided) QueueFree();
    }
}