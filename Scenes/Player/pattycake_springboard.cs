using Godot;
using System;
using System.Collections.Generic;

public partial class pattycake_springboard : StaticBody2D
{
    public Node player;
    private bool playerOnHead;
    [Export]private bool pattyOnHead;
    private bool disapear;
    private bool squish;
    private bool stack;
    private bool laugh;
    private bool onSpawn = true;
    [Export] private AudioStream sound;
    [Export] private AudioStream squishpSound;
    [Export] private AudioStreamPlayer audioPlayer;

    public override void _PhysicsProcess(double delta)
    {
        if (player != null)
        {

            if (stack)
            {
                CallDeferred("DisableCollision");
                GetNode<AnimationPlayer>("AnimationPlayer").Play("Squish");
            }

            if (!playerOnHead && !stack && !squish && !pattyOnHead && player.GetNode<CharacterBody2D>(".").IsOnFloor())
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
                    GetNode<Sprite2D>("Pattycake").Position = new Vector2(7, GetNode<Sprite2D>("Pattycake").Position.Y);
                    GetNode<Sprite2D>("PattycakeTail").FlipH = true;
                    GetNode<Sprite2D>("PattycakeTail").Position = new Vector2(23f, GetNode<Sprite2D>("PattycakeTail").Position.Y);
                }
                onSpawn = false;
            }


            if (squish && !pattyOnHead)
            {
                if (!(bool)player.Get("groundPound"))
                {
                    if ((bool)player.Get("sitting"))
                    {
                        if(player.GetNode<CharacterBody2D>(".").Position.X != Position.X)
                        {
                            if (player.GetNode<Sprite2D>("Sprite2D").FlipH)
                            {
                                player.GetNode<CharacterBody2D>(".").Position = new Vector2(Position.X + 5, player.GetNode<CharacterBody2D>(".").Position.Y);
                            }
                            else
                            {
                                player.GetNode<CharacterBody2D>(".").Position = new Vector2(Position.X - 5, player.GetNode<CharacterBody2D>(".").Position.Y);
                            }
                        }
                        //AnimationPlayer playerAnim = (AnimationPlayer)player.Get("animationPlayer");
                        //playerAnim.Play("SpringJump");
                        //GetNode<AnimationPlayer>("AnimationPlayer").Play("SpringJump");
                    }
                    else
                    {
                        player.Set("springJump", true);
                        squish = false;
                    }
                }

            }
        }
        if(GetNode<Area2D>("PattyOnHeadDetect").HasOverlappingAreas() && !pattyOnHead)
        {
            pattyOnHead = true;
        }else if (!GetNode<Area2D>("PattyOnHeadDetect").HasOverlappingAreas() && pattyOnHead)
        {
            pattyOnHead = false;
        }
        //pattyOnHead = GetNode<Area2D>("PattyOnHeadDetect").HasOverlappingBodies();
    }
    private void _on_PlayerDetect_body_entered(Node other)
    {
        if (other.Name == "Player" && !disapear && !pattyOnHead && !squish)
        {
            if(player == null)
            {
                player = other;

                if ((bool)other.Get("cheatyertle"))
                {
                    other.Call("AddToPattyStack", GetNode<Node>("."));
                }
            }

            
            if (!(bool)other.Get("groundPound") && !stack)
            {
                audioPlayer.Stream = sound;
                audioPlayer.Play();
            }
            GetNode<AnimationPlayer>("AnimationPlayer").Play("Idle");
        }
    }
    private void _on_PlayerDetect_body_exited(Node other)
    {
        if (other.Name == "Player" && !disapear && !(bool)other.Get("groundPound"))
        {
            
            if (!pattyOnHead)
            {
                CallDeferred("EnableCollision");
                GetNode<AnimationPlayer>("AnimationPlayer").Play("Idle_2");
            }
        }

    }
    private void DetectPlayerBufferEnter(Node other)
    {
        playerOnHead = true;
    }
    private void DetectPlayerBufferExit(Node other)
    {
        playerOnHead = false;
    }
    private void Squish(Node body)
    {
        if(body.Name == "Player" && !pattyOnHead && !stack)
        {
            if ((bool)body.Get("groundPound"))
            {
                CallDeferred("DisableCollision");
                body.Set("groundPoundHit", true);
                if (!laugh)
                {
                    body.Set("groundPoundEnemyHit", true);
                    laugh = true;
                }
                body.Call("PlaySound", squishpSound);
                GetNode<AnimationPlayer>("AnimationPlayer").Play("Squish");
                if ((bool)body.Get("cheatyertle"))
                {
                    body.Call("StackThePattycakes");
                }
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
        if ((bool)player.Get("cheatyertle"))
        {
            player.Call("ClearPattycakeStack");
        }
        else
        {
            QueueFree();
        }
    }
}
