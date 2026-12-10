using Godot;

public partial class MainMenu : Control
{
    private SceneTransitionBasic _sceneTransition;
    private ApiKeySettings _apiKeySettings;

    public override void _Ready()
    {
        _sceneTransition = GetNode<SceneTransitionBasic>("SceneTransition");
        _apiKeySettings = GetNode<ApiKeySettings>("ApiKeySettings");
    }

    private async void OnStartPressed()
    {
        _sceneTransition.changeScene("res://Scenes/CharacterCreation.tscn");
    }

    private void OnContinuePressed()
    {
        GlobalScript.Instance.LoadGame();
        _sceneTransition.changeScene("res://Scenes/townDay.tscn");
    }

    private void OnSettingsPressed()
    {
        _apiKeySettings.Open();
    }

    private void OnExitPressed()
    {
        GetTree().Quit();
    }

    private async void OnScenarioGenerationPressed()
    {
        await GetNode<LLMService>("/root/LLMService").TriggerScenario(GetTree().Root);
    }
    
}