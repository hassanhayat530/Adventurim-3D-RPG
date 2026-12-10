using Godot;

public partial class FPSUI : Control
{
    private Panel _portrait;
    private Panel _border;
    private Panel _healthBar;
    private Panel _manaBar;
    [Export] private Panel _experienceBar;

    private Vector2 _healthBarOriginalScale;
    private Vector2 _manaBarOriginalScale;
    private Vector2 _experienceBarOriginalScale;

    private StyleBoxTexture _portraitStyleBox;
    private StyleBoxTexture _borderStyleBox;

    public override void _Ready()
    {
        _portrait = GetNode<Panel>("Border/Portrait");
        _border = GetNode<Panel>("Border");
        _healthBar = GetNode<Panel>("Health");
        _manaBar = GetNode<Panel>("Mana");

        _healthBarOriginalScale = _healthBar.Scale;
        _manaBarOriginalScale = _manaBar.Scale;
        _experienceBarOriginalScale = _experienceBar.Scale;

        _portraitStyleBox = _portrait.GetThemeStylebox("panel") as StyleBoxTexture;
        _borderStyleBox = _border.GetThemeStylebox("panel") as StyleBoxTexture;
        _portraitStyleBox.Texture = GlobalScript.Instance.Player.Portrait;

        var global = GlobalScript.Instance;
        global.Health.ValueChanged += OnHealthChanged;
        global.Mana.ValueChanged += OnManaChanged;
        global.GameLoaded += OnGameLoaded;

        // Draw the initial state: signals only fire on future changes.
        OnHealthChanged(global.Health.Current, global.Health.Max);
        OnManaChanged(global.Mana.Current, global.Mana.Max);
        UpdateExperienceBar();
    }

	// Unsubscribe from the signals if the node leaves the tree
	// otherwise, the script is kept alive by GlobalScript
    public override void _ExitTree()
    {
        var global = GlobalScript.Instance;
        if (global == null) return;
        global.Health.ValueChanged -= OnHealthChanged;
        global.Mana.ValueChanged -= OnManaChanged;
        global.GameLoaded -= OnGameLoaded;
    }

    private void OnHealthChanged(float current, float max) =>
        SetBarRatio(_healthBar, _healthBarOriginalScale, max <= 0 ? 0 : current / max);

    private void OnManaChanged(float current, float max) =>
        SetBarRatio(_manaBar, _manaBarOriginalScale, max <= 0 ? 0 : current / max);

    private void OnGameLoaded()
    {
        var g = GlobalScript.Instance;
        OnHealthChanged(g.Health.Current, g.Health.Max);
        OnManaChanged(g.Mana.Current, g.Mana.Max);
        UpdateExperienceBar();
    }

    public void UpdateExperienceBar()
    {
        var global = GlobalScript.Instance;
        float ratio = global.NextXPGoal <= 0 ? 0 : (float)global.PlayerXP / global.NextXPGoal;
        SetBarRatio(_experienceBar, _experienceBarOriginalScale, ratio);
    }

    private static void SetBarRatio(Panel bar, Vector2 originalScale, float ratio)
    {
        ratio = Mathf.Clamp(ratio, 0f, 1f);
        bar.Scale = new Vector2(originalScale.X * ratio, originalScale.Y);
    }

    private void adjustBorder(string playerClass)
    {
        // unchanged
    }
}