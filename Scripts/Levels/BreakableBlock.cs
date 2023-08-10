using Godot;
using System;

public partial class BreakableBlock : StaticBody2D
{
    [Export] AudioStream breakingSound;
    [Export] AudioStreamPlayer audioPlayer;


    private void GroundPoundCheck(Node other)
	{
        if (!Input.IsActionPressed("Down"))
        {
            other.Set("groundPoundCancel", true);
        }
        other.Set("groundPoundHit", true);
        audioPlayer.Stream = breakingSound;
        audioPlayer.Play();
        QueueFree();
	}

}
