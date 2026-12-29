using Godot;

/// Drop into a debug room to give the player what character creation normally would.
/// F1: toggle god mode, F2: refill health and mana, F3: restart the room.
[GlobalClass]
public partial class DebugRoom : Node
{
    [Export] public ClassDefinition Class { get; set; }
    [Export] public InventoryItem Weapon { get; set; }
    [Export] public bool GodMode { get; set; } = false;

    private CombatantComponent _combat;

    // Every _EnterTree in a scene runs before any _Ready, so the player
    // is set up before FPSUI and EquipHand read from it.
    public override void _EnterTree()
    {
        PlayerCharacter player = GlobalScript.Instance.Player;
        if (player.ClassDef != null) return;     // already set up, e.g. after a restart
        if (Class == null)
        {
            GD.PushWarning($"{Name}: no Class assigned, the player will have 1 HP");
            return;
        }

        player.SetClass(Class);
        if (Weapon != null) player.Equipment.Set("Weapon", Weapon);
    }

    public override void _Ready()
    {
        _combat = GetTree().GetFirstNodeInGroup("player")
            .GetNode<CombatantComponent>("CombatComponent");
        _combat.Invulnerable = GodMode;
        _combat.Damaged += OnPlayerDamaged;
    }

    private void OnPlayerDamaged(float amount) =>
        GD.Print($"Player took {amount}, HP {_combat.Data.Health.Current}/{_combat.Data.Health.Max}");

    public override void _UnhandledKeyInput(InputEvent @event)
    {
        if (@event is not InputEventKey { Pressed: true, Echo: false } key) return;

        switch (key.Keycode)
        {
            case Key.F1:
                _combat.Invulnerable = !_combat.Invulnerable;
                GD.Print($"God mode: {_combat.Invulnerable}");
                break;

            case Key.F2:
                _combat.Data.FillWells();
                break;

            case Key.F3:
                // Restarting with a panel open would leave its input lock on
                if (GlobalScript.Instance.IsUIBlockingInput()) return;
                _combat.Data.FillWells();        // the player outlives the scene
                GetTree().ReloadCurrentScene();
                break;
        }
    }
}
