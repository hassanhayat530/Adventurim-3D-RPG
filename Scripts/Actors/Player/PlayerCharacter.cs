using Godot;

[GlobalClass]
public partial class PlayerCharacter : Combatant
{
    [Signal] public delegate void LevelChangedEventHandler(int newLevel);
    [Signal] public delegate void XPChangedEventHandler();

    [Export] public string Name { get; set; } = "Player";
    [Export] public ClassDefinition ClassDef { get; set; }
    public string ClassName => ClassDef?.DisplayName ?? "Soldier";
    [Export] public string Sex { get; set; } = "Male";

    [Export] public int Level { get; set; } = 1;
    [Export] public int XP { get; set; } = 0;
    [Export] public int NextXPGoal { get; set; } = 1000;

    [Export] public Texture2D Portrait { get; set; }
    [Export] public Texture2D PortraitBorder { get; set; }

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

    public void GainXP(int amount)
    {
        XP += amount;
        while (XP >= NextXPGoal) LevelUp();
        EmitSignal(SignalName.XPChanged);
    }
}