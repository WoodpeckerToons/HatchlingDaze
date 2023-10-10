using Godot;
using System;

public partial class pattycake_springboard : StaticBody2D
{
    public Node player;
    private bool playerOnHead;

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
        if (other.Name == "Player")
        {
            if(player == null)
            {
                player = other;
            }
            playerOnHead = true;
        }
    }

    private void _on_PlayerDetect_body_exited(Node other)
    {
        if (other.Name == "Player")
        {
            playerOnHead = false;
        }
    }

    private void OnSmokeDone()
    {
        player.Set("pattySpringSpawned", false);
        QueueFree();
    }
}
