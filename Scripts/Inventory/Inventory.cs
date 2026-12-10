using Godot;
using System;
using System.ComponentModel;
using System.Linq;

[GlobalClass]
public partial class Inventory : Resource
{
    [Export] public InventorySlot[] Slots { get; set; }
    [Signal] public delegate void UpdateEventHandler();

    public bool Insert(InventoryItem item, int amount = 1)
    {
        if (item == null) return false;

        // Find slots that already have this item
        var itemSlots = Slots.Where(slot => slot.item == item).ToArray();

        if (itemSlots.Length > 0)
        {
            itemSlots[0].amount += amount;
            EmitSignal(SignalName.Update);
            return true;
        }

        // Find empty slots
        var emptySlots = Slots.Where(slot => slot.item == null).ToArray();
        if (emptySlots.Length == 0) return false;      // inventory full

        emptySlots[0].item = item;
        emptySlots[0].amount = amount;
        EmitSignal(SignalName.Update);
        return true;
    }

    public bool RemoveAt(int index, int amount = 1)
    {
        if (index < 0 || index >= Slots.Length) return false;
        InventorySlot slot = Slots[index];
        if (slot.item == null || slot.amount < amount) return false;

        slot.amount -= amount;
        if (slot.amount <= 0)
        {
            slot.item = null;
            slot.amount = 0;
        }

        EmitSignal(SignalName.Update);
        return true;
    }

    public bool Remove(InventoryItem item, int amount = 1)
    {
        if (item == null || CountOf(item) < amount) return false;

        int remaining = amount;
        foreach (InventorySlot slot in Slots)
        {
            if (slot.item != item) continue;

            int taken = Mathf.Min(slot.amount, remaining);
            slot.amount -= taken;
            remaining -= taken;
            if (slot.amount <= 0) { slot.item = null; slot.amount = 0; }
            if (remaining == 0) break;
        }

        EmitSignal(SignalName.Update);
        return true;
    }

    public int CountOf(InventoryItem item)
    {
        int total = 0;
        foreach (InventorySlot slot in Slots)
            if (slot.item == item) total += slot.amount;
        return total;
    }
}
