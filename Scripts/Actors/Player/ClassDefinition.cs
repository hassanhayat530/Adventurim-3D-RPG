using Godot;

[GlobalClass]
public partial class ClassDefinition : Resource
{
    [Export] public string DisplayName { get; set; } = "Soldier";

    [Export] public int Constitution { get; set; } = 10;
    [Export] public int Strength { get; set; } = 10;
    [Export] public int Dexterity { get; set; } = 10;
    [Export] public int Intelligence { get; set; } = 10;
    [Export] public int Charisma { get; set; } = 10;
    [Export] public int Speed { get; set; } = 10;

    [Export] public Texture2D MalePortrait { get; set; }
    [Export] public Texture2D FemalePortrait { get; set; }
    [Export] public Texture2D PortraitBorder { get; set; }

    public Texture2D PortraitFor(string sex) =>
        sex == "Female" ? FemalePortrait : MalePortrait;

    // Per-level growth (for now)
    [Export] public int ConstitutionPerLevel { get; set; } = 2;
    [Export] public int StrengthPerLevel { get; set; } = 2;
    [Export] public int DexterityPerLevel { get; set; } = 2;
    [Export] public int IntelligencePerLevel { get; set; } = 2;
    [Export] public int CharismaPerLevel { get; set; } = 2;
    [Export] public int SpeedPerLevel { get; set; } = 2;

    public void ApplyBaseStats(StatBlock stats)
    {
        stats.Constitution = Constitution;
        stats.Strength = Strength;
        stats.Dexterity = Dexterity;
        stats.Intelligence = Intelligence;
        stats.Charisma = Charisma;
        stats.Speed = Speed;
    }

    public void ApplyLevelGrowth(StatBlock stats)
    {
        stats.AddBase(Attribute.Constitution, ConstitutionPerLevel);
        stats.AddBase(Attribute.Strength, StrengthPerLevel);
        stats.AddBase(Attribute.Dexterity, DexterityPerLevel);
        stats.AddBase(Attribute.Intelligence, IntelligencePerLevel);
        stats.AddBase(Attribute.Charisma, CharismaPerLevel);
        stats.AddBase(Attribute.Speed, SpeedPerLevel);
    }
}