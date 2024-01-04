using Godot;
using System;

public partial class LadderEnd : StaticBody2D
{
    [Export] Node player;
    float posCorrectionX;

    public override void _Ready()
    {
        player = null;
        Vector2 tilepos = GetTree().CurrentScene.GetNode<TileMap>("Ladder").LocalToMap(Position) * GetTree().CurrentScene.GetNode<TileMap>("Ladder").TileSet.TileSize;
        posCorrectionX = tilepos.X + 16;
    }

    public override void _PhysicsProcess(Double delta)
    {
        if(player == null)
        {
            return;
        }


        if (Input.IsActionPressed("Down") && player.GetNode<CharacterBody2D>(".").IsOnFloor() && !(bool)player.Get("isSliding") && !(bool)player.Get("sitting"))
        {
            player.Set("ladderPosX", posCorrectionX);
            player.GetNode<CharacterBody2D>(".").Position = new Vector2(posCorrectionX, player.GetNode<CharacterBody2D>(".").Position.Y);
            player.GetNode<CharacterBody2D>(".").GetNode<CharacterBody2D>(".").CollisionMask = 4;
            player.Set("onLadder", true);
        }
    }



    private void _on_Area2D_body_entered(Node other)
    {
        if(other.Name != "Player")
        {
            return;
        }
        player = other;
        player.Set("onLadderEnd", true);
    }

    private void _on_Area2D_body_exited(Node other)
    {
        player.GetNode<CharacterBody2D>(".").GetNode<CharacterBody2D>(".").CollisionMask = 1;
        player.Set("onLadderEnd", false);
        player = null;
    }
}
