using Godot;

public partial class Portrait : Panel
{
    [Export] private ClassLabel classLabel;
    [Export] private Label sexLabel;

    private StyleBoxTexture styleBox;
    private ClassDefinition _lastClass;
    private string _lastSex;

	public override void _Ready()
	{
		styleBox = GetThemeStylebox("panel") as StyleBoxTexture;
		PivotOffset = Size / 2;
		CallDeferred(nameof(Refresh));
	}

    public override void _Process(double delta)
    {
        // Only react when something actually changed.
        if (classLabel.GetCurrentClass() == _lastClass && sexLabel.Text == _lastSex) return;
        Refresh();
    }

    private void Refresh()
    {
        ClassDefinition def = classLabel?.GetCurrentClass();
        if (def == null) return;

        _lastClass = def;
        _lastSex = sexLabel.Text;

        PlayerCharacter player = GlobalScript.Instance.Player;
        player.SetSex(sexLabel.Text);        // also refreshes the portrait on the player

        styleBox.Texture = player.Portrait;
    }
}