using Godot;

public partial class ApiKeySettings : Control
{
    [Export] private LineEdit _keyInput;
    [Export] private Label _status;
	[Export] private Color errorColor = new(1, 0.5f, 0.5f);
	[Export] private Color successColor = new(0.5f, 1, 0.5f);
	[Export] private Color neutralColor = new(1, 1, 1);
	public AnimationPlayer animationPlayer;

    public override void _Ready()
    {
		animationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");

		if (ApiKeyStore.Load() != null)
		{
			_status.AddThemeColorOverride("font_color", successColor);
			_status.Text = "A key is saved.";
		} 
		else
		{
			animationPlayer.Play("Open");
			_status.AddThemeColorOverride("font_color", errorColor);
			_status.Text = "No key saved.";
		}
    }

    private void OnSavePressed()
    {
        string key = _keyInput.Text.Trim();
        if (!key.StartsWith("sk-ant-"))
        {
			_status.AddThemeColorOverride("font_color", errorColor);
            _status.Text = "That doesn't look like an Anthropic key.";
            return;
        }

		if (ApiKeyStore.Save(key) == Error.Ok)
        {
            _status.AddThemeColorOverride("font_color", successColor);
            _status.Text = "Key saved.";
        }
        else
        {
            _status.AddThemeColorOverride("font_color", errorColor);
            _status.Text = "Couldn't save the key.";
        }
        _keyInput.Text = ""; // don't leave it sitting in the UI
    }

    private void OnClearPressed()
    {
        ApiKeyStore.Clear();
        _status.AddThemeColorOverride("font_color", neutralColor);
        _status.Text = "Key removed.";
    }

    private async void OnTestPressed()
    {
        string key = ApiKeyStore.Load();
        if (key == null) 
		{ 
			_status.AddThemeColorOverride("font_color", errorColor);
			_status.Text = "Save a key first.";
			return;
		}

		_status.AddThemeColorOverride("font_color", neutralColor);
        _status.Text = "Checking...";
        var http = new HttpRequest();
        AddChild(http);
        http.Request("https://api.anthropic.com/v1/models",
            ["x-api-key: " + key, "anthropic-version: 2023-06-01"]);

        Variant[] r = await ToSignal(http, HttpRequest.SignalName.RequestCompleted);
        http.QueueFree();

        long code = r[1].AsInt64();
		switch (code)
		{
			case 200:
				_status.AddThemeColorOverride("font_color", successColor);
				_status.Text = "Key works.";
				break;
			case 401:
				_status.AddThemeColorOverride("font_color", errorColor);
				_status.Text = "Key was rejected.";
				break;
			default:
				_status.AddThemeColorOverride("font_color", errorColor);
				_status.Text = $"Couldn't verify (HTTP {code}). Check your network.";
				break;
		}
    }

	private async void OnClosePressed()
	{
		if (ApiKeyStore.Load() == null)
		{
			_status.AddThemeColorOverride("font_color", errorColor);
			_status.Text = "You must save a key first.";
			return;
		}

		animationPlayer.Play("Close");
		await ToSignal(animationPlayer, AnimationPlayer.SignalName.AnimationFinished);
	}

	public async void Open()
	{
		animationPlayer.Play("Open");
		await ToSignal(animationPlayer, AnimationPlayer.SignalName.AnimationFinished);
	}
}