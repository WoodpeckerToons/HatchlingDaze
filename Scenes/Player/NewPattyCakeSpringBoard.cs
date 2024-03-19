using Godot;
using System;

public partial class NewPattyCakeSpringBoard : RigidBody2D
{
    [Export]
    float gravity = 250f;
    [Export]
    Sprite2D pattyCakeSprite;
    [Export]
    Sprite2D pattyCakeTailSprite;
    [Export]
    AnimationPlayer playerAnim;
    [Export]
    CollisionShape2D coll;
    [Export]
    private AudioStream stompSound;
    [Export]
    private AudioStream groundPoundSound;
    [Export]
    private AudioStreamPlayer audioPlayer;

    Vector2 velocity;
    CharacterBody2D player;
    bool playerOnHead;
    bool playerGroundPound;
    bool disapear;


    public override void _PhysicsProcess(double delta)
    {
        if(Input.IsActionJustPressed("PattyHold") && !playerOnHead || player.IsOnFloor() && Position.DistanceTo(player.Position) > 450)
        {
            pattyCakeTailSprite.Hide();
            playerAnim.Play("Smoke");
            disapear = true;
        }

        if (!Input.IsActionPressed("Down") && !(bool)player.Get("groundPound") && playerGroundPound)
        {
            player.Set("springJump", true);
        }
    }

    public void SpawnPattyCake(bool flipped,CharacterBody2D characterBody2D)
    {
        player = characterBody2D;

        if (flipped)
        {
            pattyCakeSprite.Scale = new Vector2(-1, 1); 
            pattyCakeSprite.Offset = new Vector2(-14, 0);
            pattyCakeTailSprite.Offset = new Vector2(-14, 0);
        }

        playerOnHead = true;
        playerAnim.Play("Stomp");
        AnimationPlayer otherAnim = (AnimationPlayer)player.Get("animationPlayer");
        otherAnim.Play("Pattycake_Landing");
        audioPlayer.Stream = stompSound;
        audioPlayer.Play();
    }

    private void OnPlayerEntered(Node2D body)
    {
        if (disapear || body.Name != "Player") return;

        if(body.GetNode<CharacterBody2D>(".").Velocity.Y > 0)
        {
            pattyCakeTailSprite.Show();
            playerOnHead = true;

            if ((bool)body.Get("groundPound"))
            {
                coll.SetDeferred("disabled", true);
                playerGroundPound = true;
                playerAnim.Play("GroundPounded");
                body.Set("groundPoundEnemyHit", true);
                audioPlayer.Stream = groundPoundSound;
                audioPlayer.Play();
            }
            else
            {
                playerAnim.Play("Stomp");
                AnimationPlayer otherAnim = (AnimationPlayer)player.Get("animationPlayer");
                otherAnim.Play("Pattycake_Landing");
                audioPlayer.Stream = stompSound;
                audioPlayer.Play();
            }
        }
    }

    private void OnPlayerExited(Node2D body)
    {
        if (disapear || body.Name != "Player") return;

        coll.SetDeferred("disabled", false);
        playerOnHead = false;
        playerGroundPound = false;
        pattyCakeTailSprite.Hide();
        playerAnim.Play("Idle");
    }

    private void OnSmokeDone()
    {
        player.Set("pattySpringSpawned", false);
        player.GetNode<AnimationPlayer>("SmokeVFX/SmokeAnim").Play("smoke");
        QueueFree();
    }
}
