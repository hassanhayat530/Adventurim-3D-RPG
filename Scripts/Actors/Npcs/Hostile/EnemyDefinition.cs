using System.Collections.Generic;
using Godot;

[GlobalClass]
public partial class EnemyDefinition : Resource
{
	[Export] public string DisplayName;

	// Base Stats
	[Export] public int Constitution { get; set; } = 10;
    [Export] public int Strength { get; set; } = 10;
    [Export] public int Dexterity { get; set; } = 10;
    [Export] public int Intelligence { get; set; } = 10;
    [Export] public int Charisma { get; set; } = 10;
    [Export] public int Speed { get; set; } = 10;

	// Rewards
	[Export] public int XPReward {get; set; } = 100;
	[Export] public ItemSpawn LootSpawn { get; set; }
	[Export] public int MinLootItems { get; set; }
	[Export] public int MaxLootItems { get; set; }

	public void ApplyBaseStats(StatBlock stats)
    {
        stats.Constitution = Constitution;
        stats.Strength = Strength;
        stats.Dexterity = Dexterity;
        stats.Intelligence = Intelligence;
        stats.Charisma = Charisma;
        stats.Speed = Speed;
    }

	public void SpawnInventory(Inventory inventory)
	{
		if (LootSpawn == null) return;      // this enemy drops nothing

		List<InventoryItem> enemyItems = GlobalScript.Instance.GenerateItemSpawn(LootSpawn, MinLootItems, MaxLootItems);

		foreach(var item in enemyItems)
			inventory.Insert(item);
	}
}
