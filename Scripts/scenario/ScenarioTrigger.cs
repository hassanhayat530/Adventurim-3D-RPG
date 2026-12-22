using Godot;

public partial class ScenarioTrigger : Area3D
{
    [Export] private ScenarioContext _context;
    [Export] private bool _oneShot = true;
    private bool _fired;

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }

    private async void OnBodyEntered(Node3D body)
    {
        if (_fired && _oneShot) return;
        if (!body.IsInGroup("player")) return;

        GD.Print("Player entered a scenario trigger");
        _fired = true;
        SetDeferred(Area3D.PropertyName.Monitoring, false);

        await GetNode<LLMService>("/root/LLMService").TriggerScenario(GetTree().Root, _context);
    }
}