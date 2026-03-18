using Godot;
using System;

public partial class TitleMenu : Node2D
{
    [Export] PackedScene startLevel;

    void StartGame()
    {
        GetTree().ChangeSceneToPacked(startLevel);
    }
}
