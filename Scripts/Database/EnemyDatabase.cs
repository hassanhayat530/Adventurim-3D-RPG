using Godot;

[GlobalClass]
public partial class EnemyDatabase : Resource
{
    [Export] public Godot.Collections.Dictionary<string, PackedScene> Enemies { get; set; } = new();

    public PackedScene Get(string id)
    {
        if (id != null && Enemies.TryGetValue(id, out var enemy)) return enemy;
        GD.PrintErr("Unknown enemy id from scenario: " + id);
        return null;
    }

    public Godot.Collections.Array<string> KnownIds()
    {
        var ids = new Godot.Collections.Array<string>();
        foreach (string key in Enemies.Keys) ids.Add(key);
        return ids;
    }

    public bool Has(string id) => id != null && Enemies.ContainsKey(id);
}