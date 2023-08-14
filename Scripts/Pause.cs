using Godot;
using System;

public partial class Pause : CanvasLayer
{
    private const string INPUT_PAUSE = "Pause";
    private const string INPUT_DEBUG1 = "Debug1";
    private const string INPUT_DEBUG2 = "Debug2";
    [Export] private bool isPause;
    [Export] private bool debugInputShow;
    [Export] private AudioStream pauseSound;

    public override void _Input(InputEvent @event)
    {

        if (debugInputShow)
        {
            GetNode<Label>("DebugInput").Show();
            if (!@event.AsText().Contains("motion"))
            {
                GetNode<Label>("DebugInput").Text = $"LastInputPressed: {@event.AsText()}";
            }
        }
        else
        {
            GetNode<Label>("DebugInput").Hide();
        }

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
            }
            else if (Input.IsActionJustPressed(INPUT_DEBUG2) && !GetNode<ColorRect>("Background").Visible)
            {
                GetNode<AnimationPlayer>("AnimationPlayer").Play("DebugFrame");
            }
        }
        else
        {
            if (Input.IsActionJustPressed(INPUT_DEBUG1))
            {
                debugInputShow = !debugInputShow;
            }
        }

    }

    private void MoveOneFrame(bool pause)
    {
        GetTree().Paused = pause;
    }
}
