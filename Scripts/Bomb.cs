using Godot;
using System;

public partial class Bomb : RigidBody2D
{
    bool ignited;
    AnimatedSprite2D sprite;
    AnimatedSprite2D boom;
    Area2D explosionArea;
    [Export] float explosionForce = 300;

    public override void _Ready()
    {
        sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        boom = GetNode<AnimatedSprite2D>("Boom");
        explosionArea = GetNode<Area2D>("ExplosionArea");
        BodyEntered += OnBodyEntered;
        sprite.AnimationFinished += Explode;
        boom.AnimationFinished += HideBoom;
    }

    void OnBodyEntered(Node body)
    {
        if (!ignited)
        {
            if (body.IsInGroup("can_ignite"))
            {
                sprite.Play("ignite");
                ignited = true;
            }
        }
    }

    void Explode()
    {
        var bodies = explosionArea.GetOverlappingBodies();

        foreach (var body in bodies)
        {
            if (body is RigidBody2D b && b != this)
            {
                var direction = b.GlobalPosition - GlobalPosition;
                b.ApplyCentralImpulse(direction.Normalized() * explosionForce);
            }

            if (body is Orange o)
            {
                o.SetState(OrangeState.Infect);
            }
        }

        GetNode<AudioStreamPlayer>("AudioStreamPlayer").Play();

        sprite.Visible = false;
        boom.Visible = true;
        boom.Play();

        CollisionLayer = 0;
        CollisionMask = 0;
    }

    void HideBoom()
    {
        boom.Visible = false;
    }
}
