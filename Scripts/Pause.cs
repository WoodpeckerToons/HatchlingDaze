using Godot;
using System;

public partial class Pause : CanvasLayer
{
    private const string INPUT_PAUSE = "Pause";
    private const string INPUT_DEBUG1 = "Debug1";
    private const string INPUT_DEBUG2 = "Debug2";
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

        if(isPause)
        {
            if (Input.IsActionJustPressed(INPUT_DEBUG1))
            {
                GetNode<ColorRect>("Background").Visible = !GetNode<ColorRect>("Background").Visible;
            }else if (Input.IsActionJustPressed(INPUT_DEBUG2) && !GetNode<ColorRect>("Background").Visible)
            {
                GetNode<AnimationPlayer>("AnimationPlayer").Play("DebugFrame");
            }
        }

    }

    private void MoveOneFrame(bool pause)
    {
        GetTree().Paused = pause;
    }
}
