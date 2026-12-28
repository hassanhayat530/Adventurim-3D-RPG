using Godot;

[GlobalClass]
public partial class CombatantComponent : Node
{
    [Signal] public delegate void DamagedEventHandler(float amount);
    [Signal] public delegate void DiedEventHandler();

    [Export] public EnemyDefinition Definition { get; set; }   // null for the player

    public Combatant Data { get; private set; }

    public override void _Ready()
	{
		if (Definition == null)
		{
			Data = GlobalScript.Instance.Player;
			return;
		}

		EnemyCharacter enemyCharacter = new();
		enemyCharacter.FillWells();
		Definition.ApplyBaseStats(enemyCharacter.Stats);
		Definition.SpawnInventory(enemyCharacter.Inventory);
	}
    public override void _Process(double delta) { Data.Stats.Tick(delta); }

    public void TakeDamage(float amount) { }
}
