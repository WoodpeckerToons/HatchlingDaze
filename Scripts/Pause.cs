using Godot;
using System;

public partial class Pause : Node2D
{
    private const string INPUT_PAUSE = "Pause";
    [Export] private bool isPause;


    public override void _Input(InputEvent @event)
    {
        if (Input.IsActionJustPressed(INPUT_PAUSE))
        {
            isPause = !isPause;
            GetTree().Paused = isPause;
        }
    }
}
