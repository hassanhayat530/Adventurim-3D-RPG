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
}