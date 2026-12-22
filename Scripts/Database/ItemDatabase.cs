using Godot;

[GlobalClass]
public partial class ItemDatabase : Resource
{
    [Export] public Godot.Collections.Dictionary<string, InventoryItem> Items { get; set; } = new();

    public InventoryItem Get(string id)
    {
        if (id != null && Items.TryGetValue(id, out var item)) return item;
        GD.PrintErr("Unknown item id from scenario: " + id);
        return null;
    }

    public Godot.Collections.Array<string> KnownIds()
    {
        var ids = new Godot.Collections.Array<string>();
        foreach (string key in Items.Keys) ids.Add(key);
        return ids;
    }

    public bool Has(string id) => id != null && Items.ContainsKey(id);
}