using Godot;

[GlobalClass]
public partial class Combatant : Resource
{
    [Export] public StatBlock Stats { get; set; } = new();
    [Export] public PointWell Health { get; set; } = new(1, 1);
    [Export] public PointWell Mana { get; set; } = new(1, 1);
	[Export] public Inventory Inventory { get; set; }
    [Export] public EquipmentSet Equipment { get; set; } = new();

    public void RecalculateWells()
    {
        Health.SetMax(Stats.Constitution * 10, keepRatio: false);
        Mana.SetMax(Stats.Intelligence * 10, keepRatio: false);
    }

	public void FillWells()
	{
		Health.SetCurrent(Health.Max);
		Mana.SetCurrent(Mana.Max);
	}
    public int TotalOf(Attribute a) => Stats.GetTotal(a) + EquipmentBonus(a);

	private int EquipmentBonus(Attribute a)
    {
        int sum = 0;
        foreach (InventoryItem item in Equipment.Slots.Values)
            if (item != null) sum += item.BonusFor(a);
        return sum;
    }
    public bool ApplyEffect(LLMService.ScenarioEffect effect, ItemDatabase items)
    {
        switch (effect.Type)
        {
            case "stat_reward":
            case "stat_penalty":
                if (!System.Enum.TryParse(effect.Stat, true, out Attribute attr))
                {
                    GD.PrintErr("Unknown stat from scenario: " + effect.Stat);
                    return false;
                }

                int magnitude = Mathf.Clamp(effect.Amount, 1, 5);
                int signed = effect.Type == "stat_penalty" ? -magnitude : magnitude;
                float duration = Mathf.Clamp(effect.DurationSeconds, 30f, 300f);

                Stats.ApplyBuff(new Buff
                {
                    DisplayName = effect.EffectName ?? (signed < 0 ? "Weakened" : "Empowered"),
                    Stat = attr,
                    Amount = signed,
                    Duration = duration,
                    RemainingSeconds = duration
                });
                return true;

            case "item_reward":
                InventoryItem item = items.Get(effect.ItemId);
                if (item == null) return false;
                return Inventory.Insert(item);      // false when the bag is full

            case "combat":
            case "neutral":
                return true;                         // combat is dispatched by the caller

            default:
                GD.PrintErr("Unknown effect type: " + effect.Type);
                return false;
        }
    }
    public bool IsAlive => Health.Current > 0;
}
