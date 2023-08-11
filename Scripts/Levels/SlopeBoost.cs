using Godot;
using System;

public partial class SlopeBoost : StaticBody2D
{

    private void JumpBoost(Node other)
    {
        if(other.Name == "Player")
        {
            other.Call("JumpSlideBoost");
        }
    }

}
