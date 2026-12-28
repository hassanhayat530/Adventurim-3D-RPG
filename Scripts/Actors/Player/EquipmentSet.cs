using Godot;

[GlobalClass]
public partial class EquipmentSet : Resource
{
    [Signal] public delegate void EquipmentChangedEventHandler(string slotType);

    [Export] public Godot.Collections.Dictionary<string, InventoryItem> Slots { get; set; } = new()
    {
        {"Head", null}, {"Chest", null}, {"Legs", null}, {"Hands", null},
        {"Weapon", null}, {"Ring1", null}, {"Ring2", null}
    };

    public InventoryItem Get(string slotType) =>
        Slots.TryGetValue(slotType, out var item) ? item : null;

    public void Set(string slotType, InventoryItem item)
    {
        if (!Slots.ContainsKey(slotType))
        {
            GD.PrintErr("Unknown equipment slot: " + slotType);
            return;
        }
        if (Slots[slotType] == item) return;     // no unneeded signals
        Slots[slotType] = item;
        EmitSignal(SignalName.EquipmentChanged, slotType);
    }

    public void Clear(string slotType) => Set(slotType, null);

    /// Unequips an item from whichever slot holds it. Returns the slot, or null.
    public string Unequip(InventoryItem item)
    {
        foreach (var kvp in Slots)
        {
            if (kvp.Value == item)
            {
                Set(kvp.Key, null);
                return kvp.Key;
            }
        }
        return null;
    }

    public bool IsEquipped(InventoryItem item)
    {
        foreach (var item2 in Slots.Values)
            if (item2 == item) return true;
        return false;
    }
}