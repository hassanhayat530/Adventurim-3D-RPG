using System;
using Godot;

[GlobalClass]
public partial class CombatantComponent : Node
{
    [Signal] public delegate void DamagedEventHandler(float amount);
    [Signal] public delegate void DiedEventHandler();

    [Export] public EnemyDefinition Definition { get; set; }   // null for the player
	[Export] public bool TakesDebugDamage { get; set; } = false;
	[Export] public bool Invulnerable { get; set; } = false;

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
		if (Invulnerable || !Data.IsAlive) return;

		Data.Health.Reduce(amount);
		EmitSignal(SignalName.Damaged, amount);

		if (Data.Health.Current <= 0) EmitSignal("Died");
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (TakesDebugDamage && @event.IsActionPressed("debug_damage"))
		{
			TakeDamage(10);
			GD.Print($"{GetParent().Name}: {Data.Health.Current}");
		}
	}
}
