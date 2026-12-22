using Godot;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

public partial class LLMService : Node
{
    private const string ApiUrl = "https://api.anthropic.com/v1/messages";
    private const string Model = "claude-sonnet-4-6";

    private const string ScenarioSchema = @"
        Respond with ONLY a raw JSON object, no markdown code fences, no explanation text before or after it.
        The JSON must exactly match this shape:
        {
        ""title"": ""short title of the scenario (2-4 words)"",
        ""narrative"": ""2-4 sentences of scene description"",
        ""choices"": [
            {""id"": ""short_snake_case_id"", ""label"": ""short button text""}
        ]
        }";

    // --------------------------------------------- Data types ------------------------------------------------

    public struct ScenarioChoice
    {
        public string Id;
        public string Label;
    }

    public struct ScenarioData
    {
        public string Title;
        public string Narrative;
        public List<ScenarioChoice> Choices;
        public ScenarioContext Context;
    }

    public struct ScenarioEffect
    {
        public string Type;
        public string EnemyId;
        public string ItemId;
        public string Stat;
        public int Amount;
        public float DurationSeconds;
        public string EffectName;
    }

    public struct ScenarioResolution
    {
        public string ResolutionText;
        public ScenarioEffect Effect;
    }

    // --------------------------------------------- Shared transport -------------------------------------------

    /// <summary>
    /// Sends one prompt to the API and returns the model's reply text, already stripped
    /// of any markdown fences. Creates its own HttpRequest node so concurrent calls
    /// cannot collide, and frees it even when parsing throws.
    /// </summary>
    private async Task<string> PostToApi(string prompt, int maxTokens)
    {
        string apiKey = GetApiKey();
        if (string.IsNullOrEmpty(apiKey))
            throw new Exception("No API key set");

        var bodyDict = new Godot.Collections.Dictionary
        {
            { "model", Model },
            { "max_tokens", maxTokens },
            { "messages", new Godot.Collections.Array
                {
                    new Godot.Collections.Dictionary
                    {
                        { "role", "user" },
                        { "content", prompt }
                    }
                }
            }
        };

        string[] headers =
        [
            "Content-Type: application/json",
            "x-api-key: " + apiKey,
            "anthropic-version: 2023-06-01"
        ];

        HttpRequest http = new();
        AddChild(http);
        try
        {
            Error err = http.Request(ApiUrl, headers, HttpClient.Method.Post, Json.Stringify(bodyDict));
            if (err != Error.Ok)
                throw new Exception("Request failed to start: " + err);

            Variant[] result = await ToSignal(http, HttpRequest.SignalName.RequestCompleted);

            long responseCode = result[1].AsInt64();
            string responseText = Encoding.UTF8.GetString(result[3].AsByteArray());

            if (responseCode != 200)
                throw new Exception("API error (" + responseCode + "): " + responseText);

            return ExtractText(responseText);
        }
        finally
        {
            http.QueueFree();
        }
    }

    /// <summary>
    /// Builds a scenario prompt using the ScenarioContext parameter that
    /// contains the setting, details, tone and number of choices to
    /// include in the generated scenario.
    /// </summary>
    /// <param name="ctx"> The ScenarioContext object </param>
    /// <returns></returns>
    private static string BuildScenarioPrompt(ScenarioContext ctx)
    {
        var sb = new StringBuilder();
        sb.AppendLine("You are generating a short interactive scenario for a fantasy RPG.");
        sb.AppendLine("Setting: " + ctx.Setting);

        if (!string.IsNullOrWhiteSpace(ctx.Details))
            sb.AppendLine("Details to weave in: " + ctx.Details);
        if (!string.IsNullOrWhiteSpace(ctx.Tone))
            sb.AppendLine("Tone: " + ctx.Tone);

        sb.AppendLine(ScenarioSchema);
        sb.AppendLine($"Include {ctx.MinChoices} to {ctx.MaxChoices} choices, each with a distinct tone (aggressive, diplomatic, cautious, curious, etc).");

        return sb.ToString();
    }

    /// <summary>
    /// Unwraps the API's envelope: the reply we want sits at content[0].text.
    /// </summary>
    private string ExtractText(string responseText)
    {
        Json outerJson = new();
        if (outerJson.Parse(responseText) != Error.Ok)
            throw new Exception("Outer JSON parse failed: " + outerJson.GetErrorMessage());

        Godot.Collections.Dictionary root = outerJson.Data.AsGodotDictionary();

        // A truncated reply is incomplete JSON, so say so plainly rather than
        // letting it surface later as a confusing "malformed" error.
        if (root["stop_reason"].AsString() == "max_tokens")
            throw new Exception("Response truncated at max_tokens. raise the limit.");

        string rawText = root["content"].AsGodotArray()[0].AsGodotDictionary()["text"].AsString();
        return CleanJsonResponse(rawText);
    }

    /// <summary>
    /// Strips ```json ... ``` fences the model sometimes adds despite being told not to.
    /// </summary>
    private string CleanJsonResponse(string raw)
    {
        string trimmed = raw.Trim();
        if (trimmed.StartsWith("```"))
        {
            int firstNewline = trimmed.IndexOf('\n');
            trimmed = trimmed.Substring(firstNewline + 1);
            int lastFence = trimmed.LastIndexOf("```");
            if (lastFence >= 0)
                trimmed = trimmed.Substring(0, lastFence);
        }
        return trimmed.Trim();
    }

    private string GetApiKey()
    {
        return ApiKeyStore.Load();
    }

    // -------------------------------------------- Scenario generation --------------------------------------------

    public async Task<ScenarioData> RequestScenario(ScenarioContext context = null)
    {
        context ??= new ScenarioContext();  // field defaults = the generic dungeon brief
        string cleanedText = await PostToApi(BuildScenarioPrompt(context), 500);

        Json scenarioJson = new();
        if (scenarioJson.Parse(cleanedText) != Error.Ok)
            throw new Exception("Scenario JSON malformed: "
                + scenarioJson.GetErrorMessage() + " | Raw: " + cleanedText);

        Godot.Collections.Dictionary scenarioDict = scenarioJson.Data.AsGodotDictionary();

        ScenarioData scenario = new()
        {
            Title = scenarioDict["title"].AsString(),
            Narrative = scenarioDict["narrative"].AsString(),
            Choices = new List<ScenarioChoice>()
        };

        foreach (Variant choiceVariant in scenarioDict["choices"].AsGodotArray())
        {
            Godot.Collections.Dictionary choiceDict = choiceVariant.AsGodotDictionary();
            scenario.Choices.Add(new ScenarioChoice
            {
                Id = choiceDict["id"].AsString(),
                Label = choiceDict["label"].AsString()
            });
        }

        scenario.Context = context;
        return scenario;
    }

    // -------------------------------------------- Choice resolution ----------------------------------------------

    public async Task<ScenarioResolution> RequestResolution(ScenarioData originalScenario, string chosenChoiceId)
    {
        ScenarioChoice chosen = originalScenario.Choices.Find(c => c.Id == chosenChoiceId);
        if (chosen.Label == null)
            throw new Exception("Unknown choice id: " + chosenChoiceId);

        // Giving the model the real ids keeps it picking from actual game content
        // instead of inventing some. ApplyEffect still validates whatever comes back.
        string itemIds = string.Join(", ", GlobalScript.Instance.ItemDatabase.KnownIds());
        string enemyIds = string.Join(", ", GlobalScript.Instance.EnemyDatabase.KnownIds());

        string prompt = @"
        You are resolving the outcome of a player's choice in a fantasy RPG scenario.

        Original scenario: " + originalScenario.Narrative + @"
        Player chose: """ + chosen.Label + @"""";

        if (originalScenario.Context != null && !string.IsNullOrWhiteSpace(originalScenario.Context.Tone))
            prompt += "\nKeep the tone: " + originalScenario.Context.Tone;

        prompt += @"
        Respond with ONLY a raw JSON object, no markdown code fences, no explanation text before or after it.
        The JSON must exactly match this shape:
        {
          ""resolution_text"": ""1-2 sentences describing what happens as a result"",
          ""effect"": {
            ""type"": ""one of: combat, item_reward, stat_penalty, stat_reward, neutral"",
            ""enemy_id"": ""if type is combat, EXACTLY one of: " + enemyIds + @". Otherwise null"",
            ""item_id"": ""if type is item_reward, EXACTLY one of: " + itemIds + @". Otherwise null"",
            ""stat"": ""if type is stat_penalty or stat_reward, EXACTLY one of: Constitution, Strength, Dexterity, Intelligence, Charisma, Speed. Otherwise null"",
            ""amount"": ""an integer from 1 to 5 if type is a stat change, otherwise 0"",
            ""duration_seconds"": ""how long the stat change lasts, an integer from 30 to 300"",
            ""effect_name"": ""a short display name for a temporary effect, e.g. 'Bruised Shoulder'. Null otherwise""
          }
        }
        ";

        string cleanedText = await PostToApi(prompt, 500);

        Json resolutionJson = new();
        if (resolutionJson.Parse(cleanedText) != Error.Ok)
            throw new Exception("Resolution JSON malformed: "
                + resolutionJson.GetErrorMessage() + " | Raw: " + cleanedText);

        Godot.Collections.Dictionary resolutionDict = resolutionJson.Data.AsGodotDictionary();
        Godot.Collections.Dictionary effectDict = resolutionDict["effect"].AsGodotDictionary();

        return new ScenarioResolution
        {
            ResolutionText = resolutionDict["resolution_text"].AsString(),
            Effect = new ScenarioEffect
            {
                Type = effectDict["type"].AsString(),
                EnemyId = AsStringOrNull(effectDict["enemy_id"]),
                ItemId = AsStringOrNull(effectDict["item_id"]),
                Stat = AsStringOrNull(effectDict["stat"]),
                Amount = effectDict["amount"].AsInt32(),
                DurationSeconds = effectDict["duration_seconds"].AsSingle(),
                EffectName = AsStringOrNull(effectDict["effect_name"])
            }
        };
    }

    /// <summary>
    /// JSON null parses to a nil Variant, whose AsString() gives "" rather than null.
    /// Callers check these fields against null, so convert explicitly.
    /// </summary>
    private static string AsStringOrNull(Variant value)
    {
        return value.VariantType == Variant.Type.Nil ? null : value.AsString();
    }

    // ------------------------------------------------ Orchestration ----------------------------------------------

    public async Task TriggerScenario(Node parent, ScenarioContext context = null,
                                    string scenarioScenePath = "res://Scenes/Scenario.tscn")
    {
        context ??= new ScenarioContext();

        ScenarioData scenario;
        try
        {
            scenario = await RequestScenario(context);
            if (scenario.Choices.Count == 0)
                throw new Exception("Scenario returned no choices");
        }
        catch (Exception e)
        {
            GD.PrintErr("Scenario request failed, using fallback: " + e.Message);
            scenario = GetFallbackScenario(context);
        }

        var scenarioScene = (PackedScene)ResourceLoader.Load(scenarioScenePath);
        var instance = scenarioScene.Instantiate<Scenario>();

        // Must be in the tree before DisplayScenario uses the AnimationPlayer.
        parent.AddChild(instance);
        instance.DisplayScenario(scenario);
    }

    public ScenarioData GetFallbackScenario(ScenarioContext context = null)
    {
        context ??= new ScenarioContext();
        return new ScenarioData
        {
            Title = context.FallbackTitle,
            Narrative = context.FallbackNarrative,
            Context = context,
            Choices = new List<ScenarioChoice> { new() { Id = "continue", Label = "Press on" } }
        };
    }
} 