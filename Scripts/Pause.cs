using Godot;
using System;

public partial class Pause : CanvasLayer
{
    private const string INPUT_PAUSE = "Pause";
    [Export] private bool isPause;
    [Export] private AudioStream pauseSound;


    public override void _Input(InputEvent @event)
    {
        if (Input.IsActionJustPressed(INPUT_PAUSE))
        {
            GetNode<AudioStreamPlayer>("AudioStreamPlayer").Stream = pauseSound;
            GetNode<AudioStreamPlayer>("AudioStreamPlayer").Play();
            isPause = !isPause;
            GetNode<ColorRect>("Background").Visible = isPause;
            GetTree().Paused = isPause;
        }
    }
}
