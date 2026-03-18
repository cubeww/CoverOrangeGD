using Godot;
using System;

public partial class SpikeBall : RigidBody2D
{
    double timer;
    AnimatedSprite2D sprite;
    bool disappearing;

    public override void _Ready()
    {
        sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        sprite.AnimationFinished += QueueFree;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (!disappearing)
        {
            if (timer >= 3)
            {
                sprite.Play();
                disappearing = true;
            }
        }

        timer += delta;
    }
}
