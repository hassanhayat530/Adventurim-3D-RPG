using Godot;

public partial class Scenario : Control
{
	[Export] private Label _titleLabel;
	[Export] private RichTextLabel _narrativeLabel;
	[Export] private RichTextLabel _choiceSelectedLabel;
	[Export] private RichTextLabel _resolutionLabel;
	[Export] private VBoxContainer _choicesContainer;
	[Export] private AnimationPlayer _animationPlayer;

	private LLMService.ScenarioData scenarioData;

	public void DisplayScenario(LLMService.ScenarioData scenario)
	{
		_animationPlayer.Play("Open");
		scenarioData = scenario;
		_narrativeLabel.Text = scenarioData.Narrative;
		_titleLabel.Text = scenarioData.Title;

		foreach (Node child in _choicesContainer.GetChildren())
			child.QueueFree();

		for (int i = 0; i < scenarioData.Choices.Count; ++i)
		{
			LLMService.ScenarioChoice choice = scenarioData.Choices[i];

			Button btn = new();
			btn.Text = $"{i + 1}. {choice.Label}";
			btn.SizeFlagsHorizontal = SizeFlags.ShrinkBegin;
			btn.AddThemeStyleboxOverride("normal", new StyleBoxEmpty());
			btn.AddThemeStyleboxOverride("hover", new StyleBoxEmpty());
			btn.AddThemeStyleboxOverride("pressed", new StyleBoxEmpty());
			btn.AddThemeFontSizeOverride("font_size", 30);
			btn.AddThemeColorOverride("font_color", new Color(0.25f, 0f, 0.43f));
			btn.AddThemeColorOverride("font_hover_color", new Color(0.71f, 0f, 0.43f));
			btn.AddThemeColorOverride("font_pressed_color", new Color(0f, 0f, 0f));
			btn.AddThemeColorOverride("font_focus_color", new Color(0.71f, 0f, 0.43f));
			btn.AddThemeFontOverride("font", ResourceLoader.Load<Font>("res://fonts/alagard.ttf"));
			btn.Pressed += () => OnChoiceSelected(choice.Id);

			_choicesContainer.AddChild(btn);
		}
	}

	private async void OnChoiceSelected(string choiceId)
	{
		foreach (Node child in _choicesContainer.GetChildren())
			if (child is Button b) b.Disabled = true;      // stop double-clicks during the call

		LLMService.ScenarioResolution resolution;
		try
		{
			resolution = await GetNode<LLMService>("/root/LLMService")
				.RequestResolution(scenarioData, choiceId);
		}
		catch (System.Exception e)
		{
			GD.PrintErr("Resolution failed: " + e.Message);
			_narrativeLabel.Text = "Nothing comes of it.";
			return;
		}

		_narrativeLabel.Text = resolution.ResolutionText;
		DispatchEffect(resolution.Effect);
	}

	private void DispatchEffect(LLMService.ScenarioEffect effect)
	{
		PlayerCharacter player = GlobalScript.Instance.Player;

		if (effect.Type == "combat")
		{
			GameEvents.Instance.EmitSignal(
				GameEvents.SignalName.CombatTriggered, effect.EnemyId);
			QueueFree();                                   // close the scenario UI
			return;
		}

		bool applied = player.ApplyEffect(effect, GlobalScript.Instance.ItemDatabase);

		if (!applied && effect.Type == "item_reward")
			GameEvents.Instance.EmitSignal(
				GameEvents.SignalName.RewardFailed, "Your pack is full.");
	}
}
