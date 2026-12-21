using Godot;

public partial class Scenario : Control
{
	[Export] private Label _titleLabel;
	[Export] private RichTextLabel _narrativeLabel;
	[Export] private RichTextLabel _choiceSelectedLabel;
	[Export] private RichTextLabel _resolutionLabel;
	[Export] private VBoxContainer _choicesContainer;
	[Export] private AnimationPlayer _animationPlayer;
	[Export] private RichTextLabel _loadingLabel;
	[Export] private Button _continueButton;

	private LLMService.ScenarioData scenarioData;
	private string _pendingEnemyId;

	public void DisplayScenario(LLMService.ScenarioData scenario)
	{
		GlobalScript.Instance.InScenario = true;
    	Input.MouseMode = Input.MouseModeEnum.Visible;
		_animationPlayer.Play("Open");
		scenarioData = scenario;
		_narrativeLabel.Text = scenarioData.Narrative;
		_titleLabel.Text = scenarioData.Title;

		// free previous choice buttons 
		foreach (Node child in _choicesContainer.GetChildren())
			child.QueueFree();

		for (int i = 0; i < scenarioData.Choices.Count; ++i)
		{
			LLMService.ScenarioChoice choice = scenarioData.Choices[i];

			Button btn = new();
			btn.Text = $"{i + 1}. {choice.Label}";
			btn.SizeFlagsHorizontal = SizeFlags.ShrinkBegin;
			ApplyThemeOverrides(btn);
			btn.Pressed += () => OnChoiceSelected(choice.Id, choice.Label);

			_choicesContainer.AddChild(btn);
		}
	}

	private void ApplyThemeOverrides(Control control)
	{
		control.AddThemeStyleboxOverride("normal", new StyleBoxEmpty());
		control.AddThemeStyleboxOverride("hover", new StyleBoxEmpty());
		control.AddThemeStyleboxOverride("pressed", new StyleBoxEmpty());
		control.AddThemeFontSizeOverride("font_size", 30);
		control.AddThemeColorOverride("font_color", new Color(0.25f, 0f, 0.43f));
		control.AddThemeColorOverride("font_hover_color", new Color(0.71f, 0f, 0.43f));
		control.AddThemeColorOverride("font_pressed_color", new Color(0f, 0f, 0f));
		control.AddThemeColorOverride("font_focus_color", new Color(0.71f, 0f, 0.43f));
		control.AddThemeFontOverride("font", ResourceLoader.Load<Font>("res://fonts/alagard.ttf"));
	}

	private void ShowResolution(LLMService.ScenarioResolution resolution, string choiceLabel)
	{
		_resolutionLabel.Visible = true;
		_resolutionLabel.Text = resolution.ResolutionText;

		_continueButton.Visible = true;
		ApplyThemeOverrides(_continueButton);
		_continueButton.Pressed += Dismiss;
	}

	private async void Dismiss()
	{
		_continueButton.Disabled = true;
		_animationPlayer.PlayBackwards("Open");
		await ToSignal(_animationPlayer, AnimationMixer.SignalName.AnimationFinished);

		GlobalScript.Instance.InScenario = false;
    	Input.MouseMode = Input.MouseModeEnum.Captured;

		if (_pendingEnemyId != null)
			GameEvents.TriggerCombat(_pendingEnemyId);

		QueueFree();
	}

	private async void OnChoiceSelected(string choiceId, string choiceLabel)
	{
		// Disable all buttons to prevent double-clicking and free them to make room for the resolution text.
		foreach (Node child in _choicesContainer.GetChildren())
		{
			if (child is Button b) b.Disabled = true;
			child.QueueFree();
		}

		_choiceSelectedLabel.Visible = true;
		_choiceSelectedLabel.Text = $"You {choiceLabel[0].ToString().ToLower() + choiceLabel.Substring(1)}.";

		_loadingLabel.Visible = true;
		_animationPlayer.Play("Loading");

		LLMService.ScenarioResolution resolution;
		try
		{
			resolution = await GetNode<LLMService>("/root/LLMService")
				.RequestResolution(scenarioData, choiceId);
		}
		catch (System.Exception e)
		{
			GD.PrintErr("Resolution failed: " + e.Message);
			resolution = new LLMService.ScenarioResolution
			{
				ResolutionText = "Nothing comes of it.",
				Effect = new LLMService.ScenarioEffect { Type = "neutral" }
			};
		}
		finally
		{
			_animationPlayer.Stop();
			_loadingLabel.Visible = false;
		}

		ShowResolution(resolution, choiceLabel);
		DispatchEffect(resolution.Effect);
	}

	private void DispatchEffect(LLMService.ScenarioEffect effect)
	{
		PlayerCharacter player = GlobalScript.Instance.Player;

		if (effect.Type == "combat")
		{
			_pendingEnemyId = effect.EnemyId;
			return;
		}

		bool applied = player.ApplyEffect(effect, GlobalScript.Instance.ItemDatabase);

		if (!applied && effect.Type == "item_reward")
			GameEvents.ReportRewardFailed("Your pack is full. You cannot carry any more items.");
	}

	public override void _ExitTree()
	{
		// Ensure that the InScenario flag is reset when the scenario is dismissed,
		// even if the node is removed from the scene tree unexpectedly.
		// Otherwise, every exit route needs to remember to reset the flag, which is error-prone.
		GlobalScript.Instance.InScenario = false;
	}
}
