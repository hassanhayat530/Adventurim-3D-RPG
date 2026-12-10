using Godot;

[GlobalClass]
public partial class PlayerCharacter : Resource
{
    [Signal] public delegate void LevelChangedEventHandler(int newLevel);

    [Export] public string Name { get; set; } = "Player";
    [Export] public ClassDefinition ClassDef { get; set; }
    public string ClassName => ClassDef?.DisplayName ?? "Soldier";
    [Export] public string Sex { get; set; } = "Male";

    [Export] public int Level { get; set; } = 1;
    [Export] public int XP { get; set; } = 0;
    [Export] public int NextXPGoal { get; set; } = 1000;

    [Export] public Texture2D Portrait { get; set; }
    [Export] public Texture2D PortraitBorder { get; set; }

    [Export] public StatBlock Stats { get; set; } = new();
    [Export] public PointWell Health { get; set; } = new(1, 1);
    [Export] public PointWell Mana { get; set; } = new(1, 1);
    [Export] public EquipmentSet Equipment { get; set; } = new();
    [Export] public Inventory Inventory { get; set; }

    public PlayerCharacter()
    {
        Stats.StatsChanged += RecalculateWells;
    }

    public void SetClass(ClassDefinition def)
    {
        ClassDef = def;
        def.ApplyBaseStats(Stats);
        RecalculateWells();
        FillWells();
        RefreshPortrait();
    }

    public void SetSex(string sex)
    {
        Sex = sex;
        RefreshPortrait();
    }

    public void RefreshPortrait()
    {
        if (ClassDef == null) return;
        Portrait = ClassDef.PortraitFor(Sex);
        PortraitBorder = ClassDef.PortraitBorder;
    }

    private void LevelUp()
    {
        XP -= NextXPGoal;
        NextXPGoal *= 2;
        Level++;
        ClassDef?.ApplyLevelGrowth(Stats);   // wells follow via StatsChanged
        EmitSignal(SignalName.LevelChanged, Level);
    }

    public void RecalculateWells()
    {
        Health.SetMax(Stats.Constitution * 10, keepRatio: false);
        Mana.SetMax(Stats.Intelligence * 10, keepRatio: false);
    }

    public int TotalOf(Attribute a) => Stats.GetTotal(a) + EquipmentBonus(a);

    private int EquipmentBonus(Attribute a)
    {
        int sum = 0;
        foreach (InventoryItem item in Equipment.Slots.Values)
            if (item != null) sum += item.BonusFor(a);
        return sum;
    }

    public void GainXP(int amount)
    {
        XP += amount;
        while (XP >= NextXPGoal) LevelUp();
    }

	public void FillWells()
	{
		Health.SetCurrent(Health.Max);
		Mana.SetCurrent(Mana.Max);
	}
}