using Godot;
using System;

public partial class pattycake_springboard : StaticBody2D
{
    public Node player;
    private bool playerOnHead;
    private bool disapear;
    [Export] private AudioStream sound;
    [Export] private AudioStreamPlayer audioPlayer;

    public override void _PhysicsProcess(double delta)
    {
        if(player != null)
        {
            if (!playerOnHead && player.GetNode<CharacterBody2D>(".").IsOnFloor())
            {
                GetNode<AnimationPlayer>("AnimationPlayer").Play("smoke");
                playerOnHead = true;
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
            audioPlayer.Stream = sound;
            audioPlayer.Play();
            GetNode<AnimationPlayer>("AnimationPlayer").Play("Idle");
        }
    }

    private void _on_PlayerDetect_body_exited(Node other)
    {
        if (other.Name == "Player" && !disapear)
        {
            playerOnHead = false;
            GetNode<AnimationPlayer>("AnimationPlayer").Play("Idle_2");
        }
    }

    private void OnSmokeDone()
    {
        disapear = true;
        player.Set("pattySpringSpawned", false);
        QueueFree();
    }
}
