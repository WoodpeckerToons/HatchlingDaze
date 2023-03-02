using Godot;
using System;

public partial class LadderEnd : StaticBody2D
{
    Node player = null;
    float posCorrectionX;

    public override void _Ready()
    {
        Vector2 tilepos = GetTree().CurrentScene.GetNode<TileMap>("Ladder").LocalToMap(Position) * GetTree().CurrentScene.GetNode<TileMap>("Ladder").TileSet.TileSize;
        posCorrectionX = tilepos.X + 16;
        //GetTree().CurrentScene.GetNode<TileMap>("Ladder").LocalToMap(Position).x * GetTree().CurrentScene.GetNode<TileMap>("Ladder").CellSize.x;
    }

    public override void _PhysicsProcess(Double delta)
    {
        if(player == null)
        {
            return;
        }


        if (Input.IsActionPressed("Down") && player.GetNode<CharacterBody2D>(".").IsOnFloor())
        {
            player.Set("ladderPosX", posCorrectionX);
            player.GetNode<CharacterBody2D>(".").Position = new Vector2(posCorrectionX, player.GetNode<CharacterBody2D>(".").Position.Y);
            player.GetNode<CharacterBody2D>(".").GetNode<CharacterBody2D>(".").CollisionMask = 4;
            player.Set("onLadder", true);
        }
    }



    private void _on_Area2D_body_entered(Node other)
    {
        player = other;
    }

    private void _on_Area2D_body_exited(Node other)
    {
        player.GetNode<CharacterBody2D>(".").GetNode<CharacterBody2D>(".").CollisionMask = 1;
        player = null;
    }
}
