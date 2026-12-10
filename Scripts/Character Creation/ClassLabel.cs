using Godot;
using System;
using System.Collections.Generic;

public partial class ClassLabel : Label
{
    [Export] private Label constitutionValue;
    [Export] private Label strengthValue;
    [Export] private Label dexterityValue;
    [Export] private Label intelligenceValue;
    [Export] private Label charismaValue;
    [Export] private Label speedValue;

    [Export] private ClassDefinition[] _classes;

    private int _currClassIndex;
    private Label _classNode;
    private Label[] _attributeLabels;

    public override void _Ready()
    {
        _classNode = GetNode<Label>("Class");
        _attributeLabels = [constitutionValue, strengthValue, dexterityValue,
                            intelligenceValue, charismaValue, speedValue];
        _currClassIndex = 0;
        ApplyCurrentClass();
    }

    private void ApplyCurrentClass()
    {
        ClassDefinition def = _classes[_currClassIndex];
        _classNode.Text = def.DisplayName;

        GlobalScript.Instance.Player.SetClass(def);

        StatBlock s = GlobalScript.Instance.Player.Stats;
        _attributeLabels[0].Text = s.Constitution.ToString();
        _attributeLabels[1].Text = s.Strength.ToString();
        _attributeLabels[2].Text = s.Dexterity.ToString();
        _attributeLabels[3].Text = s.Intelligence.ToString();
        _attributeLabels[4].Text = s.Charisma.ToString();
        _attributeLabels[5].Text = s.Speed.ToString();
    }

    private void OnRightArrowPressed()
    {
        if (_currClassIndex < _classes.Length - 1) { _currClassIndex++; ApplyCurrentClass(); }
    }

    private void OnLeftArrowPressed()
    {
        if (_currClassIndex > 0) { _currClassIndex--; ApplyCurrentClass(); }
    }

    public ClassDefinition GetCurrentClass() => _classes[_currClassIndex];
}
