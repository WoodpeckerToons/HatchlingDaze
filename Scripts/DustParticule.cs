using Godot;
using System;

public partial class DustParticule : Node2D
{
	[Export]float posoffset;
	CharacterBody2D player;
	Vector2 playerpos; 
	public override void _Ready()
	{
		player = GetTree().Root.GetChild(0).GetNode<CharacterBody2D>("Player");
		playerpos = player.Position;
		playerpos.Y += 16;

		if (player.GetNode<Sprite2D>("Sprite2D").FlipH && (bool)player.Get("groundPound"))
		{
			playerpos.X -= posoffset;
		}

		Position = playerpos;

		GetNode<AnimationPlayer>("AnimationPlayer").Play("Dust");
	}


	public void RemoveItem()
	{
		QueueFree();
	}
}
