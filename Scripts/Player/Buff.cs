using Godot;

[GlobalClass]
public partial class Buff : Resource
{
    [Export] public string DisplayName { get; set; } = "Buff";
    [Export] public Attribute Stat { get; set; }
    [Export] public int Amount { get; set; }
    [Export] public float Duration { get; set; } = 10f;         // total, for UI
    [Export] public float RemainingSeconds { get; set; } = 10f;

    public bool IsExpired => RemainingSeconds <= 0f;
    public float RemainingRatio => Duration <= 0 ? 0 : RemainingSeconds / Duration;
}