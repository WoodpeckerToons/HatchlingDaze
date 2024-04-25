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
	private const string INPUT_DEBUG3 = "Debug3";
	[Export] private bool isPause;
	[Export] private bool disableInput;
	[Export] private bool debugInputShow;
	[Export] private AudioStream pauseSound;
	[Export] private AudioStream cheatConfirm;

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

	[Export]private string[] cheat;
	[Export]private int cheatIndex;

	[Export]
	Control baseMenu;
	[Export]
	Control optionMenu;


	public override void _PhysicsProcess(double delta)
	{
		if (cheatIndex == cheat.Length)
		{
			GetParent().GetNode<CharacterBody2D>("Player").Set("cheatyertle", true);
			cheatIndex = 0;
			GetNode<AudioStreamPlayer>("AudioStreamPlayer").Stream = cheatConfirm;
			GetNode<AudioStreamPlayer>("AudioStreamPlayer").Play();
		}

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

		if (Input.IsActionJustPressed(INPUT_PAUSE))
		{
			BackButton();

            GetNode<AudioStreamPlayer>("AudioStreamPlayer").Stream = pauseSound;
			GetNode<AudioStreamPlayer>("AudioStreamPlayer").Play();
			isPause = !isPause;
			GetNode<Control>("Control").GetNode<Control>("PauseMenu").Visible = isPause;
			GetTree().Paused = isPause;
			GetNode<Button>("Control/PauseMenu/BaseMenu/ResumeButton").GrabFocus();
			disableInput = isPause;
		}

		if (isPause)
		{
			if (Input.IsActionJustPressed(INPUT_DEBUG1))
			{
				GetNode<Control>("Control").GetNode<Control>("PauseMenu").Visible = !GetNode<Control>("Control").GetNode<Control>("PauseMenu").Visible;
			}
			else if (Input.IsActionJustPressed(INPUT_DEBUG2) && !GetNode<Control>("Control").GetNode<Control>("PauseMenu").Visible)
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
			if (Input.IsActionJustPressed(INPUT_DEBUG3))
			{
				if ((bool)GetParent().GetNode<CharacterBody2D>("Player").Get("debugTest"))
				{
					GetParent().GetNode<CharacterBody2D>("Player").Call("EnableDebugMod");
					GetParent().GetNode<CharacterBody2D>("Player").Set("debugTest", false);
				}
				else
				{
					GetParent().GetNode<CharacterBody2D>("Player").Call("EnableDebugMod");
					GetParent().GetNode<CharacterBody2D>("Player").Set("debugTest", true);
				}
			}
		}

	}

	public override void _Input(InputEvent @event)
	{
		if (@event.IsPressed() && isPause)
		{
			if (cheat[cheatIndex] == @event.AsText())
			{
				if (cheatIndex < cheat.Length)
				{
					cheatIndex++;
				}
			}
			else
			{
				cheatIndex = 0;
			}
		}
	}

	public void SetWeaponBox(string weapon)
	{
		weaponBox.Texture = (Texture2D)GD.Load($"res://Sprites/Weapons/{weapon}.png");
	}

	private void MoveOneFrame(bool pause)
	{
		GetTree().Paused = pause;
	}

	public void ResumeButton()
	{
		GetNode<AudioStreamPlayer>("AudioStreamPlayer").Stream = pauseSound;
		GetNode<AudioStreamPlayer>("AudioStreamPlayer").Play();
		isPause = !isPause;
		GetNode<Control>("Control").GetNode<Control>("PauseMenu").Visible = isPause;
		GetTree().Paused = isPause;
		CallDeferred("EnableInput");
    }

	private void EnableInput()
	{
        disableInput = isPause;
    }

	public void OptionsButton()
	{
		baseMenu.Hide();
		optionMenu.Show();
		optionMenu.Call("SetNewValueAllOnUI");
        GetNode<Control>("Control/PauseMenu/OptionsUI/FullScreenLabel/CheckBox").GrabFocus();
    }

	public void BackButton()
	{
        baseMenu.Show();
        optionMenu.Hide();
        GetNode<Control>("Control/PauseMenu/BaseMenu/OptionsButton").GrabFocus();
    }

	public void QuitButton()
	{
		GetTree().CurrentScene.GetNode<Control>("UI").Show();
        GetTree().CurrentScene.GetNode<Control>("UI/MainMenu/MainMenuVBox/NewGameButton").GrabFocus();
        GetTree().Paused = false;
		foreach (Node level in GetTree().CurrentScene.GetNode<Node>("Level").GetChildren())
		{
			GetTree().CurrentScene.GetNode<Node>("Level").RemoveChild(level);
			level.QueueFree();
		}
    }
}
