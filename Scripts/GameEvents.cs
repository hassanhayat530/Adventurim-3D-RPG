using Godot;

public partial class GameEvents : Node
{
    public static GameEvents Instance { get; private set; }

    [Signal] public delegate void CombatTriggeredEventHandler(string enemyId);
    [Signal] public delegate void ItemGrantedEventHandler(InventoryItem item, int quantity);
    [Signal] public delegate void RewardFailedEventHandler(string reason);

    public override void _EnterTree()
    {
        if (Instance != null) { QueueFree(); return; }
        Instance = this;
    }

    public override void _ExitTree()
    {
        if (Instance == this) Instance = null;
    }

    public static void TriggerCombat(string enemyId)
    {
        if (Instance == null)
        {
            GD.PrintErr("GameEvents autoload missing — combat not triggered: " + enemyId);
            return;
        }
        Instance.EmitSignal(SignalName.CombatTriggered, enemyId);
    }

    public static void ReportRewardFailed(string reason)
    {
        if (Instance == null)
        {
            GD.PrintErr("GameEvents autoload missing — " + reason);
            return;
        }
        Instance.EmitSignal(SignalName.RewardFailed, reason);
    }
}