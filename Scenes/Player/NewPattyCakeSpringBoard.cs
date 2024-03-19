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
    CollisionShape2D groundpoundColl;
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
    bool laugh;


    public override void _PhysicsProcess(double delta)
    {
        if (disapear) return;

        if(Input.IsActionJustPressed("PattyHold") && !playerOnHead || player.IsOnFloor() && Position.DistanceTo(player.Position) > 450)
        {
            pattyCakeTailSprite.Hide();
            coll.SetDeferred("disabled", true);
            groundpoundColl.SetDeferred("disabled", true);
            SetDeferred("freeze", true);
            playerAnim.Play("Smoke");
            disapear = true;
        }

        if (!Input.IsActionPressed("Down") && !(bool)player.Get("groundPound") && playerGroundPound)
        {
            player.Set("springJump", true);
        }

        if(playerOnHead && player.Velocity.Y > 0 && (bool)player.Get("groundPound"))
        {
            coll.SetDeferred("disabled", true);
            playerGroundPound = true;
            playerAnim.Play("GroundPounded");
            if (!laugh)
            {
                player.Set("groundPoundEnemyHit", true);
                laugh = true;
            }
            audioPlayer.Stream = groundPoundSound;
            audioPlayer.Play();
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
                if (!laugh)
                {
                    body.Set("groundPoundEnemyHit", true);
                    laugh = true;
                }
                audioPlayer.Stream = groundPoundSound;
                audioPlayer.Play();
            }
            else
            {
                playerAnim.Play("Stomp");
                audioPlayer.Stream = stompSound;
                audioPlayer.Play();

                if (Input.IsActionPressed("Jump") || Input.IsActionPressed("Down"))
                {
                    return;
                }

                AnimationPlayer otherAnim = (AnimationPlayer)player.Get("animationPlayer");
                otherAnim.Play("Pattycake_Landing");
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
