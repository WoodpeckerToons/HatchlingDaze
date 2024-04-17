using Godot;
using System;

public partial class LadderEnd : StaticBody2D
{
    [Export] CharacterBody2D player;
    float posCorrectionX;
    float posCorrectionY;

    public override void _Ready()
    {
        player = null;
        Vector2 tilepos = GetTree().CurrentScene.GetNode<TileMap>("Ladder").LocalToMap(Position) * GetTree().CurrentScene.GetNode<TileMap>("Ladder").TileSet.TileSize;
        posCorrectionX = tilepos.X + 16;
        posCorrectionY = tilepos.Y - 11;
    }

    public override void _PhysicsProcess(Double delta)
    {
        if(player == null)
        {
            return;
        }


        if (Input.IsActionPressed("Down") && player.IsOnFloor() && !(bool)player.Get("isSliding") && !(bool)player.Get("sitting"))
        {
            if(player.GetNode<AnimationPlayer>("AnimationPlayer").CurrentAnimation == "Stuffing" || (bool)player.Get("pattyHolding"))
            {
                return;
            }

            if ((bool)player.Get("stuff"))
            {
                player.Call("PlayNewAnimation", "Ladder_Top_Down_Stuffed", false);
            }
            else
            {
                player.Call("PlayNewAnimation", "Ladder_Top_Down", false);
            }
            player.Set("ladderPosX", posCorrectionX);

            player.Position = new Vector2(posCorrectionX, posCorrectionY + 10);
            player.CollisionMask = 4;
            player.Set("onLadder", true);
        }

        if(Input.IsActionPressed("Up") && (bool)player.Get("onLadder"))
        {
            if ((bool)player.Get("stuff"))
            {
                player.Call("PlayNewAnimation", "Ladder_Top_Up_Stuffed", false);
            }
            else
            {
                player.Call("PlayNewAnimation", "Ladder_Top_Up", false);
            }
            player.Position = new Vector2(player.Position.X, posCorrectionY + 10);
            player.Set("onLadder", false);
            player.CollisionMask = 1;
        }
    }



    private void _on_Area2D_body_entered(Node other)
    {
        if(other.Name != "LadderCheck")
        {
            return;
        }
        player = other.GetParent().GetNode<CharacterBody2D>(".");
        player.Set("onLadderEnd", true);
    }

    private void _on_Area2D_body_exited(Node other)
    {
        player.CollisionMask = 1;
        player.Set("onLadderEnd", false);
        player = null;
    }
}
