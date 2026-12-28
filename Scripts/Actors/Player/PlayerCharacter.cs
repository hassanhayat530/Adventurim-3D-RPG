using Godot;

[GlobalClass]
public partial class PlayerCharacter : Combatant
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
}