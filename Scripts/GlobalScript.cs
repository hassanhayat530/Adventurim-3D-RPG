using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

public partial class GlobalScript : Node
{
    public static GlobalScript Instance { get; private set; }

    // ------------------------------------------- Player-specific fields ----------------------------------------------
    public PlayerCharacter Player { get; set; } = new PlayerCharacter();

    public float PlayerSellingRatio;
    public float PlayerBuyingRatio;


    // ---------------------------------------- Game Enviorment specific fields --------------------------------------
    public int Day { get; set; } = 1;
    public bool isNight { get; set; } = true;

    public bool DayChanged { get; set; } = false;
    public Inventory MerchantInventory = GD.Load<Inventory>("res://Resources/Inventory/StoreInventory.tres");
    public ItemSpawn MerchantLowLevelSpawn = GD.Load <ItemSpawn>("res://Resources/Inventory/ItemSpawns/LowLevelMerchantItems.tres");

    public bool InInventory { get; set; } = false;
    public bool InScenario { get; set; } = false;

    public Godot.Vector3 PlayerTownPosition { get; set; } = new Godot.Vector3(3.9f, 1f, 39.8f);
    public Godot.Vector3 PlayerTownRotation { get; set; } = new Godot.Vector3(0f, 0f, 0f);
    public ItemDatabase ItemDatabase = GD.Load<ItemDatabase>("res://Resources/Databases/LowTierItemDatabase.tres");
    public EnemyDatabase EnemyDatabase = GD.Load<EnemyDatabase>("res://Resources/Databases/LowTierEnemyDatabase.tres");

    [Signal] public delegate void GameLoadedEventHandler();

    // --------------------------------------------Methods--------------------------------------------------------------
    public override void _Ready()
    {
        List<InventoryItem> merchantItems = GenerateItemSpawn(MerchantLowLevelSpawn, 4, 6);
        for (int i = 0; i < merchantItems.Count; ++i)
        {
            MerchantInventory.Insert(merchantItems[i]);
        }
    }

    // Called when script enters the tree
    public override void _EnterTree()
    {
        if (Instance != null)
        {
            QueueFree();
            return;
        }
        Instance = this;
        Player.Inventory ??= GD.Load<Inventory>("res://Resources/Inventory/PlayerInventory.tres");
    }

    public override void _Process(double delta)
    {
        if (!InInventory) Player.Stats.Tick(delta);
    }

    // Takes InventoryItems kept in an ItemSpawn resource and returns a list of required InventoryItems based on spawn chance of each.
    public List<InventoryItem> GenerateItemSpawn(ItemSpawn itemSpawn, int minItems, int maxItems)
    {
        List<InventoryItem> selectedItems = [];
        List<InventoryItem> availableItems = itemSpawn.items.ToList();
        int numItems = GD.RandRange(minItems, maxItems);

        for (int i = 0; i < numItems; ++i)
        {
            if (availableItems.Count == 0)
            {
                break;
            }

            // Get total chance to use for weight distibution of individual items
            float totalChance = 0;
            foreach (InventoryItem item in availableItems)
            {
                totalChance += item.SpawnChance;
            }

            // Generate a random value between 0 and totalChance
            float randomValue = (float)GD.RandRange(0, totalChance);

            // Find which item corresponds to the random value
            // Create a cumulative item chance line
            float cumulativeChance = 0;
            InventoryItem selectedItem = null;

            // Select item present on the approapriate position on the cumulative chance line
            // Items with a bigger spawn chance will occupy more space on the cumulative chance line
            foreach (InventoryItem item in availableItems)
            {
                cumulativeChance += item.SpawnChance;
                if (randomValue <= cumulativeChance)
                {
                    selectedItem = item;
                    break;
                }
            }

            if (selectedItem != null)
            {
                selectedItems.Add(selectedItem);
                availableItems.Remove(selectedItem);
            }
        }

        return selectedItems;
    }

    public void SaveGame(string saveName = "savegame.tres")
    {
        Player.Stats.ClearBuffs();

        // Create a new save game resource
        var saveGame = new SaveGame();
        
        // Copy data from GlobalScript to saveGame
        saveGame.Player = Player;
        saveGame.Day = Day;
        saveGame.IsNight = isNight;
        saveGame.PlayerTownPosition = PlayerTownPosition;
        saveGame.PlayerTownRotation = PlayerTownRotation;
        
        // Save the resource
        string savePath = $"user://{saveName}";
        Error error = ResourceSaver.Save(saveGame, savePath);
        
        if (error == Error.Ok)
        {
            GD.Print($"Game saved successfully to {savePath}");
        }
        else
        {
            GD.PrintErr($"Failed to save game: {error}");
        }
    }

    public void LoadGame(string saveName = "savegame.tres")
    {
        string savePath = $"user://{saveName}";
        
        // Check if save file exists
        if (!FileAccess.FileExists(savePath))
        {
            GD.PrintErr($"Save file not found: {savePath}");
            return;
        }
        
        // Load the save game resource
        var saveGame = GD.Load<SaveGame>(savePath);
        
        if (saveGame == null)
        {
            GD.PrintErr("Failed to load save game");
            return;
        }
        
        // Restore data from saveGame to GlobalScript
        if (saveGame.Player != null)
        {
            Player = saveGame.Player;
            Player.Stats.StatsChanged += Player.RecalculateWells;
        }
        Day = saveGame.Day;
        isNight = saveGame.IsNight;
        PlayerTownPosition = saveGame.PlayerTownPosition;
        PlayerTownRotation = saveGame.PlayerTownRotation;
        
        EmitSignal(SignalName.GameLoaded);
        GD.Print("Game loaded successfully");
    }

    /// Called from GDScript (the FPS controller addon), so this must be a method, not a property.
    public bool IsUIBlockingInput()
    {
        return InInventory || InScenario;
    }
}
