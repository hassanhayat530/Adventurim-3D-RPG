using Godot;
using System.Collections.Generic;

[GlobalClass]
public partial class StatBlock : Resource
{
    [Signal] public delegate void StatsChangedEventHandler();

    [Export] public int Constitution { get; set; } = 10;
    [Export] public int Strength { get; set; } = 15;
    [Export] public int Dexterity { get; set; } = 25;
    [Export] public int Intelligence { get; set; } = 10;
    [Export] public int Charisma { get; set; } = 20;
    [Export] public int Speed { get; set; } = 25;

    [Export] public Godot.Collections.Array<Buff> Buffs { get; set; } = new();

    public int GetBase(Attribute a) => a switch
    {
        Attribute.Constitution => Constitution,
        Attribute.Strength => Strength,
        Attribute.Dexterity => Dexterity,
        Attribute.Intelligence => Intelligence,
        Attribute.Charisma => Charisma,
        _ => Speed
    };

    private void SetBase(Attribute a, int value)
    {
        switch (a)
        {
            case Attribute.Constitution: Constitution = value; break;
            case Attribute.Strength: Strength = value; break;
            case Attribute.Dexterity: Dexterity = value; break;
            case Attribute.Intelligence: Intelligence = value; break;
            case Attribute.Charisma: Charisma = value; break;
            default: Speed = value; break;
        }
    }

    public void AddBase(Attribute a, int amount)
    {
        SetBase(a, Mathf.Max(0, GetBase(a) + amount));
        EmitSignal(SignalName.StatsChanged);
    }

    public int GetTotal(Attribute a)
    {
        int total = GetBase(a);
        foreach (Buff b in Buffs)
            if (b != null && b.Stat == a)
                total += b.Amount;
        return Mathf.Max(0, total);
    }

	public void ApplyBuff(Buff buff)
	{
		foreach (Buff existing in Buffs)
		{
			if (existing.DisplayName == buff.DisplayName && existing.Stat == buff.Stat)
			{
				// Refresh rather than stack. Change this if I later implement stacking
				existing.RemainingSeconds = Mathf.Max(existing.RemainingSeconds, buff.RemainingSeconds);
				return;
			}
		}
		Buffs.Add(buff);
		EmitSignal(SignalName.StatsChanged);
	}

	public void Tick(double delta)
	{
		if (Buffs.Count == 0) return;      // cheap early-out, this runs every frame

		bool removedAny = false;
		for (int i = Buffs.Count - 1; i >= 0; --i)
		{
			Buffs[i].RemainingSeconds -= (float)delta;
			if (Buffs[i].IsExpired)
			{
				Buffs.RemoveAt(i);
				removedAny = true;
			}
		}
		if (removedAny) EmitSignal(SignalName.StatsChanged);
	}

    public IEnumerable<Buff> ActiveBuffs => Buffs;

    public void ClearBuffs()
    {
        if (Buffs.Count == 0) return;
        Buffs.Clear();
        EmitSignal(SignalName.StatsChanged);
    }
}