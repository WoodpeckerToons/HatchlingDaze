using Godot;
using System;

public partial class EnemyPlaceholder : CharacterBody2D
{
    private Node player;
    private bool disarmed;
    [Export] private string weaponDropName;

    public override void _Ready()
    {
        //GetNode<Area2D>("AttackHitbox").GetNode<CollisionShape2D>("Hammer").SetDeferred("Disabled", true);
        GetNode<Area2D>("AttackHitbox").Monitoring = false;
        GetNode<AnimationPlayer>("AnimationPlayer").Play("Idle");
    }

    public override void _PhysicsProcess(double delta)
	{
        if(player != null && !disarmed)
        {
            GetNode<AnimationPlayer>("AnimationPlayer").Play("Attack");
        }

	}


    private void _on_PlayerDetect_body_entered(Node other)
    {
        if(other.Name == "Player")
        {
            player = other;
        }
    }

    private void _on_PlayerDetect_body_exited(Node other)
    {
        if (other.Name == "Player")
        {
            player = null;
        }
    }

    private void _on_HitBox_body_entered(Node other)
    {
        if (other.Name == "Player")
        {
            other.Call("Hit");
        }
    }


    private void DisableHitbox()
    {
        GetNode<Area2D>("AttackHitbox").Monitoring = false;
        if (disarmed)
        {
            GetNode<AnimationPlayer>("AnimationPlayer").Play("Idle_2");
        }
        else
        {
            GetNode<AnimationPlayer>("AnimationPlayer").Play("Idle");
        }
    }

    private void EnableHitbox()
    {
        GetNode<Area2D>("AttackHitbox").Monitoring = true;
    }

    private void Attack()
    {
        if (player == null) return;

        /*if (player.GetNode<CharacterBody2D>(".").Position.X > Position.X)
        {
            Scale = new Vector2(-1, 1);
        }
        else if(player.GetNode<CharacterBody2D>(".").Position.X < Position.X)
        {
            Scale = new Vector2(1, 1);
        }*/
    }

    private void Hit(Node body)
    {
        GD.Print($"{Name} has been hit!!!");
        if (disarmed)
        {
            GetNode<AnimationPlayer>("AnimationPlayer").Play("Idle_2");
        }
        else
        {
            GetNode<AnimationPlayer>("AnimationPlayer").Play("Idle");
        }


        if (!disarmed)
        {
            if (body.GetNode<CharacterBody2D>(".").Position.X > Position.X && Scale.X == 1)
            {
                CallDeferred("SpawnWeapon");
            }
            else if (body.GetNode<CharacterBody2D>(".").Position.X < Position.X && Scale.X == -1)
            {
                CallDeferred("SpawnWeapon");
            }
            GetNode<AnimationPlayer>("AnimationPlayer").Play("Idle_2");
        }
    }

    private void SpawnWeapon()
    {
        PackedScene weapon = ResourceLoader.Load<PackedScene>("res://Scenes/Weapons/weapon_drop.tscn");
        Node newWeapon = (Node)weapon.Instantiate();

        newWeapon.Set("weaponName", weaponDropName);
        GetTree().Root.GetChild(0).AddChild(newWeapon);
        newWeapon.GetNode<CharacterBody2D>(".").Position = new Vector2(Position.X + 20 * -Scale.X, Position.Y - 40f);
        disarmed = true;
    }
}
