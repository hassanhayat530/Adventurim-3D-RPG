using Godot;

[GlobalClass]
public partial class ScenarioContext : Resource
{
    [Export(PropertyHint.MultilineText)]
    public string Setting { get; set; } = "a tense encounter while exploring a decrepit dungeon";

    /// Specific things to weave in: props, inhabitants, smells, sounds.
    [Export(PropertyHint.MultilineText)]
    public string Details { get; set; } = "";

    /// e.g. "grim and quiet", "frantic", "darkly comic"
    [Export] public string Tone { get; set; } = "";

    [Export(PropertyHint.Range, "2,4")] public int MinChoices { get; set; } = 2;
    [Export(PropertyHint.Range, "2,4")] public int MaxChoices { get; set; } = 4;

    /// Optional per-location fallback, used when the API call fails.
    [Export] public string FallbackTitle { get; set; } = "An Empty Passage";
    [Export(PropertyHint.MultilineText)]
    public string FallbackNarrative { get; set; } = "The corridor ahead is still. Dust hangs in the air, and nothing stirs in the dark.";
}