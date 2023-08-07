using Godot;
using System;

public partial class EnemyPlaceholder : CharacterBody2D
{

    public override void _Ready()
    {
        //GetNode<Area2D>("AttackHitbox").GetNode<CollisionShape2D>("Hammer").SetDeferred("Disabled", true);
        GetNode<Area2D>("AttackHitbox").Monitoring = false;
        GetNode<AnimationPlayer>("AnimationPlayer").Play("Idle");
    }

    public override void _PhysicsProcess(double delta)
	{

	}


    private void _on_PlayerDetect_body_entered(Node other)
    {
        if(other.Name == "Player")
        {
            GetNode<AnimationPlayer>("AnimationPlayer").Play("Attack");
        }
    }

    private void _on_PlayerDetect_body_exited(Node other)
    {
        if (other.Name == "Player")
        {

        }
    }

    private void _on_HitBox_body_entered(Node other)
    {
        if (other.Name == "Player")
        {
            GD.Print("HIT!!");
        }
    }


    private void DisableHitbox()
    {
        GetNode<Area2D>("AttackHitbox").Monitoring = false;
        GetNode<AnimationPlayer>("AnimationPlayer").Play("Idle");
    }

    private void EnableHitbox()
    {
        GetNode<Area2D>("AttackHitbox").Monitoring = true;
    }
}
