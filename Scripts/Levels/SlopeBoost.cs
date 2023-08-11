using Godot;
using System;

public partial class SlopeBoost : StaticBody2D
{
    [Export] float jumpBoost = -350f;

    private void JumpBoost(Node other)
    {
        if(other.Name == "Player")
        {
            other.Set("direction", new Vector2(0,0));
            other.Call("JumpSlideBoost", jumpBoost);
        }
    }

}
