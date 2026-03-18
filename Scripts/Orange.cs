using Godot;
using System;

public partial class Orange : RigidBody2D
{
    static readonly string[] idleAnimations = { "idle", "blink", "wink", "hand" };
    OrangeState currentState = OrangeState.Idle;
    double timer;
    AnimatedSprite2D sprite;

    public override void _Ready()
    {
        AddToGroup("can_ignite");
        BodyEntered += OnBodyEntered;
        sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        sprite.AnimationFinished += OnAnimationFinished;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (currentState == OrangeState.Idle)
        {
            if (timer >= 1 && !sprite.IsPlaying())
            {
                int idleAnimationIndex = (int)(GD.Randi() % idleAnimations.Length);
                sprite.Play(idleAnimations[idleAnimationIndex]);
                timer = 0;
            }
        }

        if (currentState == OrangeState.Idle || currentState == OrangeState.Fear)
        {
            if (Position.Y > 1000)
            {
                SetState(OrangeState.Leave);
            }
        }

        if (currentState == OrangeState.Infect)
        {
            if (timer >= 3)
            {
                GetTree().ReloadCurrentScene();
            }
        }

        if (currentState == OrangeState.Leave)
        {
            if (timer >= 1)
            {
                GetTree().ReloadCurrentScene();
            }
        }

        timer += delta;
    }

    void OnEnterState(OrangeState state)
    {
        if (state == OrangeState.Fear)
        {
            GetNode<AudioStreamPlayer>("FearSound").Play();
            sprite.Play("fear_begin");
        }
        else if (state == OrangeState.Leave)
        {
            GetNode<AudioStreamPlayer>("LeaveSound").Play();
            LevelController.instance.lose = true;
        }
        else if (state == OrangeState.Win)
        {
            sprite.Play("fear_end");
        }
        else if (state == OrangeState.Infect)
        {
            GetNode<AudioStreamPlayer>("InfectSound").Play();
            sprite.Play("lose_infect");
            LevelController.instance.lose = true;
        }
    }

    void OnAnimationFinished()
    {
        if (idleAnimations.Contains(sprite.Animation))
        {
            ResetIdleAnimation();
        }
        else if (sprite.Animation == "fear_begin")
        {
            sprite.Play("fear");
        }
        else if (sprite.Animation == "fear_end")
        {
            GetNode<AudioStreamPlayer>("SweatSound").Play();
            sprite.Play("win_sweat");
        }
        else if (sprite.Animation == "win_sweat")
        {
            SetState(OrangeState.Idle);
            ResetIdleAnimation();
        }
    }

    void ResetIdleAnimation()
    {
        sprite.Animation = "idle";
        sprite.Frame = 0;
        sprite.Stop();
        timer = 0;
    }

    public void SetState(OrangeState state)
    {
        if (currentState != state)
        {
            currentState = state;
            timer = 0;
            OnEnterState(state);
        }
    }

    void OnBodyEntered(Node body)
    {
        if (body is SpikeBall)
        {
            SetState(OrangeState.Infect);
        }
    }
}

public enum OrangeState
{
    Idle,
    Fear,
    Infect,
    Win,
    Leave,
}