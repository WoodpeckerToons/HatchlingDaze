using Godot;
using System;

public partial class BreakableBlock : StaticBody2D
{

    private void GroundPoundCheck(Node body)
    {
        QueueFree();
    }

}
