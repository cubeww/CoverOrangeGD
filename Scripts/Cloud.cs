using Godot;
using System;

public partial class Cloud : AnimatedSprite2D
{
    [Export] PackedScene spikeBallScene;
    Timer spawnSpikeBallTimer;

    public override void _Ready()
    {
        spawnSpikeBallTimer = new Timer();
        spawnSpikeBallTimer.WaitTime = 0.33;
        spawnSpikeBallTimer.OneShot = false;
        spawnSpikeBallTimer.Timeout += SpawnSpikeBall;
        spawnSpikeBallTimer.Autostart = true;
        AddChild(spawnSpikeBallTimer);
    }

    public override void _PhysicsProcess(double delta)
    {
        Position += new Vector2(200, 0) * (float)delta;

        if (Position.X >= 1750)
        {
            QueueFree();
        }
    }

    void SpawnSpikeBall()
    {
        SpikeBall spikeBall;
        spikeBall = spikeBallScene.Instantiate<SpikeBall>();
        spikeBall.GlobalPosition = GlobalPosition;
        GetParent().AddChild(spikeBall);
        GetParent().MoveChild(spikeBall, GetIndex());

        spikeBall = spikeBallScene.Instantiate<SpikeBall>();
        spikeBall.GlobalPosition = GlobalPosition + new Vector2(64, 0);
        GetParent().AddChild(spikeBall);
        GetParent().MoveChild(spikeBall, GetIndex());

        spikeBall = spikeBallScene.Instantiate<SpikeBall>();
        spikeBall.GlobalPosition = GlobalPosition + new Vector2(-64, 0);
        GetParent().AddChild(spikeBall);
        GetParent().MoveChild(spikeBall, GetIndex());
    }
}
