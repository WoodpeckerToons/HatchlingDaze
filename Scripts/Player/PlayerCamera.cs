using Godot;
using System;

public partial class PlayerCamera : Camera2D
{
	public override void _Ready()
	{
        SetCameraLimit();
    }

    private void SetCameraLimit()
    {
        Rect2 tilemapRect = GetParent().GetParent().GetNode<TileMap>("LevelTiles").GetUsedRect();
        Vector2 tileMapCellSize = GetParent().GetParent().GetNode<TileMap>("LevelTiles").TileSet.TileSize;

        int removeTileFromRange = 1;

        LimitLeft = (int)((tilemapRect.Position.X + removeTileFromRange) * tileMapCellSize.X);
        LimitRight = (int)((tilemapRect.End.X - removeTileFromRange) * tileMapCellSize.X);
        LimitTop = (int)((tilemapRect.Position.Y + removeTileFromRange) * tileMapCellSize.Y);
        LimitBottom = (int)((tilemapRect.End.Y - removeTileFromRange) * tileMapCellSize.Y);
    }
}
