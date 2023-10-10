using Godot;
using System;

public partial class pattycake_springboard : StaticBody2D
{
    public Node player;
    private bool playerOnHead;
    private bool disapear;
    private bool squish;
    private bool onSpawn = true;
    [Export] private AudioStream sound;
    [Export] private AudioStream squishpSound;
    [Export] private AudioStreamPlayer audioPlayer;

    public override void _PhysicsProcess(double delta)
    {
        if(player != null)
        {
            if (!playerOnHead && player.GetNode<CharacterBody2D>(".").IsOnFloor())
            {
                GetNode<AnimationPlayer>("AnimationPlayer").Play("smoke");
                disapear = true;
                playerOnHead = true;
            }
            if (onSpawn)
            {
                if (player.GetNode<Sprite2D>("Sprite2D").FlipH)
                {
                    GetNode<Sprite2D>("Pattycake").FlipH = true;
                    GetNode<Sprite2D>("PattycakeTail").FlipH = true;
                    GetNode<Sprite2D>("PattycakeTail").Position = new Vector2(23f, GetNode<Sprite2D>("PattycakeTail").Position.Y);
                }
                onSpawn = false;
            }


            if(squish)
            {
                if (!(bool)player.Get("groundPound") && !(bool)player.Get("sitting"))
                {
                    GD.Print("Jump");
                    player.Set("springJump", true);
                    squish = false;
                }

            }
        }
    }
    private void _on_PlayerDetect_body_entered(Node other)
    {
        if (other.Name == "Player" && !disapear)
        {
            if(player == null)
            {
                player = other;
            }

            playerOnHead = true;
            if (!(bool)other.Get("groundPound"))
            {
                audioPlayer.Stream = sound;
                audioPlayer.Play();
            }
            GetNode<AnimationPlayer>("AnimationPlayer").Play("Idle");
        }
    }
    private void _on_PlayerDetect_body_exited(Node other)
    {
        if (other.Name == "Player" && !disapear)
        {
            playerOnHead = false;
            CallDeferred("EnableCollision");
            GetNode<AnimationPlayer>("AnimationPlayer").Play("Idle_2");
        }
    }
    private void Squish(Node body)
    {
        if(body.Name == "Player")
        {
            if ((bool)body.Get("groundPound"))
            {
                CallDeferred("DisableCollision");
                body.Set("groundPoundHit", true);
                body.Set("groundPoundEnemyHit", true);
                body.Call("PlaySound", squishpSound);
                GetNode<AnimationPlayer>("AnimationPlayer").Play("Squish");
                squish = true;
            }
        }
    }
    private void DisableCollision()
    {
        GetNode<CollisionShape2D>("StompHitboxBody/StompHitbox").Disabled = true;
    }
    private void EnableCollision()
    {
        GetNode<CollisionShape2D>("StompHitboxBody/StompHitbox").Disabled = false;
    }
    private void OnSmokeDone()
    {
        player.Set("pattySpringSpawned", false);
        QueueFree();
    }
}
