using Godot;
using System;

public partial class Rotate : RigidBody2D
{
    public override void _PhysicsProcess(double delta)
    {
        AngularVelocity = 0.75f;
    }
}
