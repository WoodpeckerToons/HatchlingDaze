using Godot;
using System;

public partial class Pause : CanvasLayer
{
    private const string INPUT_PAUSE = "Pause";
    private const string INPUT_LEFT = "Left";
    private const string INPUT_RIGHT = "Right";
    private const string INPUT_UP = "Up";
    private const string INPUT_DOWN = "Down";
    private const string INPUT_JUMP = "Jump";
    private const string INPUT_PICKUP = "Pickup";
    private const string INPUT_GUARD = "Guard1";
    private const string INPUT_GUARD_SECONDARY = "Guard2";
    private const string INPUT_ATTACK = "Attack";
    private const string INPUT_DEBUG1 = "Debug1";
    private const string INPUT_DEBUG2 = "Debug2";
    [Export] private bool isPause;
    [Export] private bool debugInputShow;
    [Export] private AudioStream pauseSound;

    [Export] private Sprite2D leftPressed;
    [Export] private Sprite2D upPressed;
    [Export] private Sprite2D rightPressed;
    [Export] private Sprite2D downPressed;
    [Export] private Sprite2D aPressed;
    [Export] private Sprite2D bPressed;
    [Export] private Sprite2D xPressed;
    [Export] private Sprite2D yPressed;
    [Export] private Sprite2D selectPressed;
    [Export] private Sprite2D startPressed;
    [Export] private Sprite2D lShoulderPressed;
    [Export] private Sprite2D rShoulderPressed;

    [Export] private TextureRect weaponBox;


    public override void _PhysicsProcess(double delta)
    {
        if (debugInputShow)
        {
            GetNode<Sprite2D>("ControllerSprite").Show();


            if (Input.IsActionJustPressed(INPUT_LEFT))
            {
                leftPressed.Show();
            }
            else if(Input.IsActionJustReleased(INPUT_LEFT))
            {
                leftPressed.Hide();
            }

            if (Input.IsActionJustPressed(INPUT_UP))
            {
                upPressed.Show();
            }
            else if (Input.IsActionJustReleased(INPUT_UP))
            {
                upPressed.Hide();
            }

            if (Input.IsActionJustPressed(INPUT_RIGHT))
            {
                rightPressed.Show();
            }
            else if (Input.IsActionJustReleased(INPUT_RIGHT))
            {
                rightPressed.Hide();
            }

            if (Input.IsActionJustPressed(INPUT_DOWN))
            {
                downPressed.Show();
            }
            else if (Input.IsActionJustReleased(INPUT_DOWN))
            {
                downPressed.Hide();
            }

            if (Input.IsActionJustPressed(INPUT_JUMP))
            {
                aPressed.Show();
            }
            else if (Input.IsActionJustReleased(INPUT_JUMP))
            {
                aPressed.Hide();
            }

            if (Input.IsActionJustPressed(INPUT_ATTACK))
            {
                xPressed.Show();
            }
            else if (Input.IsActionJustReleased(INPUT_ATTACK))
            {
                xPressed.Hide();
            }

            if (Input.IsActionJustPressed(INPUT_GUARD))
            {
                lShoulderPressed.Show();
            }
            else if (Input.IsActionJustReleased(INPUT_GUARD))
            {
                lShoulderPressed.Hide();
            }

            if (Input.IsActionJustPressed(INPUT_GUARD_SECONDARY))
            {
                rShoulderPressed.Show();
            }
            else if (Input.IsActionJustReleased(INPUT_GUARD_SECONDARY))
            {
                rShoulderPressed.Hide();
            }

            if (Input.IsActionJustPressed(INPUT_DEBUG1))
            {
                selectPressed.Show();
            }
            else if (Input.IsActionJustReleased(INPUT_DEBUG1))
            {
                selectPressed.Hide();
            }

            if (Input.IsActionJustPressed(INPUT_PAUSE))
            {
                startPressed.Show();
            }
            else if (Input.IsActionJustReleased(INPUT_PAUSE))
            {
                startPressed.Hide();
            }

            if (Input.IsActionJustPressed(INPUT_PICKUP))
            {
                bPressed.Show();
            }
            else if (Input.IsActionJustReleased(INPUT_PICKUP))
            {
                bPressed.Hide();
            }

        }
        else
        {
            GetNode<Sprite2D>("ControllerSprite").Hide();
        }
    }

    public void SetWeaponBox(string weapon)
    {
        weaponBox.Texture = (Texture2D)GD.Load($"res://Sprites/Weapons/{weapon}.png");
    }

    public override void _Input(InputEvent @event)
    {
        if (Input.IsActionJustPressed(INPUT_PAUSE))
        {
            GetNode<AudioStreamPlayer>("AudioStreamPlayer").Stream = pauseSound;
            GetNode<AudioStreamPlayer>("AudioStreamPlayer").Play();
            isPause = !isPause;
            GetNode<Control>("Control").GetNode<ColorRect>("PauseMenu").Visible = isPause;
            GetTree().Paused = isPause;
        }

        if(isPause)
        {
            if (Input.IsActionJustPressed(INPUT_DEBUG1))
            {
               GetNode<Control>("Control").GetNode<ColorRect>("PauseMenu").Visible = !GetNode<Control>("Control").GetNode<ColorRect>("PauseMenu").Visible;
            }
            else if (Input.IsActionJustPressed(INPUT_DEBUG2) && !GetNode<Control>("Control").GetNode<ColorRect>("PauseMenu").Visible)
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
