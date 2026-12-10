using Godot;
using System;
using System.Collections.Generic;

public partial class SaveGame : Resource
{
    [Export] public PlayerCharacter Player { get; set; }
    [Export] public Vector3 PlayerTownPosition { get; set; }
    [Export] public Vector3 PlayerTownRotation { get; set; }
    [Export] public int Day { get; set; }
    [Export] public bool IsNight { get; set; }
}
