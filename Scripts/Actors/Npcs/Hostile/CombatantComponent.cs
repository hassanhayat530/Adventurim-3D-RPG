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
		Definition.ApplyBaseStats(enemyCharacter.Stats);
		enemyCharacter.RecalculateWells();
		enemyCharacter.FillWells();
		Definition.SpawnInventory(enemyCharacter.Inventory);
		Data = enemyCharacter;
	}
    public override void _Process(double delta)
	{
		if (!GlobalScript.Instance.InInventory) Data.Stats.Tick(delta);
	}

    public void TakeDamage(float amount)
	{
		if (!Data.IsAlive) return;

		Data.Health.Reduce(amount);
		EmitSignal(SignalName.Damaged, amount);

		if (Data.Health.Current <= 0) EmitSignal("Died");
	}
}
