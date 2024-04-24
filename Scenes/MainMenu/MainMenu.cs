using Godot;
using System;

public partial class MainMenu : Node
{
	[Export]
	Control allUI;
	[Export]
	Control mainMenuUI;
	[Export]
	Control loadGameUI;
	[Export]
	Control levelSelectUI;
	[Export]
	Control optionsUI;

	[Export]
	Node levelContainer;

	[Export]
	PackedScene testLevel;
	[Export]
	PackedScene templateLevel;
	[Export]
	PackedScene testTower;

    public override void _Ready()
    {
		GetNode<Control>("UI/MainMenu/MainMenuVBox/NewGameButton").GrabFocus();
    }

    public override void _Process(double delta)
    {
		if (Input.IsActionJustPressed("UIBack"))
		{
			if (!mainMenuUI.IsVisibleInTree())
			{
				BackButton();
			}
		}
    }

    public void NewGameButton()
	{

	}

	public void LoadGameButton()
	{

	}

	public void LevelSelectButton()
	{
		mainMenuUI.Hide();
		levelSelectUI.Show();
        GetNode<Control>("UI/LevelSelectUI/GridContainer/TestLevelButton").GrabFocus();
    }

	public void OptionsButton()
	{
        mainMenuUI.Hide();
		optionsUI.Show();
		optionsUI.Call("SetNewValueAllOnUI");
		GetNode<Control>("UI/OptionsUI/FullScreenLabel/CheckBox").GrabFocus();
    }

	public void BackButton()
	{
		mainMenuUI.Show();
		levelSelectUI.Hide();
		loadGameUI.Hide();
		optionsUI.Hide();
        GetNode<Control>("UI/MainMenu/MainMenuVBox/NewGameButton").GrabFocus();
    }

	public void QuitButton()
	{
		GetTree().Quit();
	}

	private void LoadNewLevel(PackedScene scene)
	{
		foreach (Node level in levelContainer.GetChildren())
		{
			levelContainer.RemoveChild(level);
			level.QueueFree();
		}
		var newLevel = scene.Instantiate();
		levelContainer.AddChild(newLevel);
		BackButton();
		allUI.Hide();
	}

	public void _on_test_level_button_pressed()
	{
		LoadNewLevel(testLevel);
	}

	public void _on_template_scene_button_pressed()
	{
		LoadNewLevel(templateLevel);
	}

	public void _on_test_tower_button_pressed()
	{
		LoadNewLevel(testTower);
	}



}
