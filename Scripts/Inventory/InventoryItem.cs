using Godot;
using Microsoft.VisualBasic;
using System;

[GlobalClass]
public partial class InventoryItem : Resource
{
    [Export] public string Name { get; set; } = "";
    [Export] public string Type { get; set; } = "";
    [Export] public string WeaponType { get; set; } = "";
    [Export] public string ArmorType { get; set; } = "";
    [Export] public int SpeedDebuff { get; set; } = 0;
    [Export] public string ConsumableType { get; set; } = "";
    [Export] public int Effect { get; set; } = 0;
    [Export] public int Value { get; set; } = 0;
    [Export] public int SpawnChance { get; set; } = 0;
    [Export] public Texture2D Texture { get; set; }
    [Export] public PackedScene Scene { get; set; }

    [Export] public int BonusConstitution { get; set; }
    [Export] public int BonusStrength { get; set; }
    [Export] public int BonusDexterity { get; set; }
    [Export] public int BonusIntelligence { get; set; }
    [Export] public int BonusCharisma { get; set; }
    [Export] public int BonusSpeed { get; set; }

    public InventoryItem() { }

    public int BonusFor(Attribute a) => a switch
    {
        Attribute.Constitution => BonusConstitution,
        Attribute.Strength => BonusStrength,
        Attribute.Dexterity => BonusDexterity,
        Attribute.Intelligence => BonusIntelligence,
        Attribute.Charisma => BonusCharisma,
        _ => BonusSpeed
    };
}