using Godot;
using System;

public partial class BreakableBlock : StaticBody2D
{
	[Export] AudioStream breakingSound;
	[Export] AudioStreamPlayer audioPlayer;
	[Export] bool wood;
	bool pattyOnBlock;

	private void GroundPoundCheck(Node other)
	{
		if(other.Name == "NewPattyCakeSpringBoard")
		{
			pattyOnBlock = true;
		}

		if (other.Name != "Player" || pattyOnBlock) return;

		if (Input.IsActionPressed("Down"))
		{
			other.Set("groundPoundCancel", false);
		}

		if((float)other.Get("groundPoundDistance") < -245f)
		{
			wood = true;
		}

			if ((!(bool)other.Get("stuff") && !wood) || (bool)other.Get("groundPoundCancel"))
			{
				other.GetNode<CharacterBody2D>(".").CollisionLayer = 1;
				other.GetNode<CharacterBody2D>(".").CollisionMask = 1;
				if ((bool)other.Get("groundPoundHit"))
				{
					other.Set("groundPoundCancel", false);
				}
				return;
			}



		if (!Input.IsActionPressed("Down"))
		{
			other.Set("groundPoundCancel", true);
		}

		other.Set("groundPoundHit", true);

		other.Set("velocity", Vector2.Zero);
		other.GetNode<CharacterBody2D>(".").Velocity = (Vector2)other.Get("velocity");

		audioPlayer.Stream = breakingSound;
		GetNode<CollisionShape2D>("CollisionShape2D").SetDeferred("Disabled", false);
		GetNode<AnimationPlayer>("AnimationPlayer").Play("break");
		audioPlayer.Play();
	}

	public void _on_ground_pound_check_body_exited(Node2D other)
	{
        if (other.Name == "NewPattyCakeSpringBoard")
        {
            pattyOnBlock = false;
        }
    }

}
