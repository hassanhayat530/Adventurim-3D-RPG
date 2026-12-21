using Godot;

[GlobalClass]
public partial class PropCandidate : Node3D
{
    [Export(PropertyHint.Range, "0,100")] public float Weight { get; set; } = 1f;
}