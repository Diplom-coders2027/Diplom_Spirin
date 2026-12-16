using Godot;
using System;

public partial class Cmove : CharacterBody2D
{
	[Export] public float Speed { get; set; } = 200f;
    

    public override void _PhysicsProcess(double delta)
    {
        Vector2 inputDir = Input.GetVector("move_left", "move_right", "move_up", "move_down");
        
       
        Velocity = inputDir * Speed; 

        MoveAndSlide();
    }
}
