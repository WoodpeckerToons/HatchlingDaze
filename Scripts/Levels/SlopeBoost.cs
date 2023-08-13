using Godot;
using System;

public partial class SlopeBoost : StaticBody2D
{
    [Export] float jumpBoost = -350f;

    private void JumpBoost(Node other)
    {
        if(other.Name == "Player")
        {
            if(!other.GetNode<CharacterBody2D>(".").GetNode<Sprite2D>("Sprite2D").FlipH && other.GetNode<CharacterBody2D>(".").Velocity.X < 0)
            {
                other.Set("groundPound", true);
                other.Set("sitting", false);
                other.GetNode<CharacterBody2D>(".").GetNode<CollisionShape2D>("PlayerCollider").Scale = new Vector2(1f, 1f);
                other.GetNode<CharacterBody2D>(".").Velocity = Vector2.Zero;
                other.GetNode<CharacterBody2D>(".").GetNode<AnimationPlayer>("AnimationPlayer").Play("GroundPound");
            }
        }
    }

}
