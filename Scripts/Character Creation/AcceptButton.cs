using Godot;
using System;

public partial class AcceptButton : Label
{
	[Export] private LineEdit name;
	private SceneTransitionBasic sceneTransition;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
    {
		sceneTransition = GetNode<SceneTransitionBasic>("SceneTransition");
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private void OnButtonPressed()
	{
		if (name.Text.Length > 0)
		{
			var player = GlobalScript.Instance.Player;

			player.Name = name.Text;
			player.FillWells();
			player.Mana.SetCurrent(player.Mana.Max - 50);   // debug

			GD.Print("Max Mana: " + player.Mana.Max);
			GD.Print("Mana: " + player.Mana.Current);

			GlobalScript.Instance.DayChanged = true;
			sceneTransition.changeScene("res://Scenes/Town.tscn", true);
		}
	}
}
