using Godot;
using System.Collections.Generic;

[GlobalClass]
public partial class PropSlot : Node3D
{
    /// Chance this slot is occupied at all. The weights then decide by what.
    [Export(PropertyHint.Range, "0,1")] public float FillChance { get; set; } = 1f;

    /// For slots outside generated rooms, where nothing calls Decide().
    [Export] public bool DecideOnReady { get; set; } = false;

    private bool _decided;

    public override void _Ready()
    {
        foreach (Node child in GetChildren())
            if (child is Node3D n) n.Visible = false;

        if (DecideOnReady) Decide();
    }

    public void Decide()
    {
        if (_decided) return;
        _decided = true;

        var candidates = new List<PropCandidate>();
        foreach (Node child in GetChildren())
            if (child is PropCandidate c && c.Weight > 0f)
                candidates.Add(c);

        PropCandidate winner = null;
        if (candidates.Count > 0 && GD.Randf() < FillChance)
            winner = PickWeighted(candidates);

        foreach (PropCandidate c in candidates)
        {
            if (c == winner) c.Visible = true;
            else c.QueueFree();
        }
    }

    private static PropCandidate PickWeighted(List<PropCandidate> candidates)
    {
        float total = 0f;
        foreach (PropCandidate c in candidates) total += c.Weight;

        float roll = GD.Randf() * total;
        float cumulative = 0f;
        foreach (PropCandidate c in candidates)
        {
            cumulative += c.Weight;
            if (roll <= cumulative) return c;
        }
        return candidates[^1];
    }
}