using Godot;
using System;

public partial class Options : Control
{
    [Export]
    OptionButton resolutionButton;
    [Export]
    CheckBox fullscreenButton;
    [Export]
    HSlider volumeSlider;
    [Export]
    Vector2[] resolutions;
    bool shouldSetValue;

    public void SetNewValueAllOnUI()
    {
        shouldSetValue = false;
        for (int i = 0; i < resolutions.Length; i++)
        {
            if(DisplayServer.WindowGetSize()== resolutions[i])
            {
                resolutionButton.Selected = i;
                break;
            }
        }
         
        if(DisplayServer.WindowGetMode() == DisplayServer.WindowMode.ExclusiveFullscreen)
        {
            fullscreenButton.ButtonPressed = true;
            resolutionButton.Selected = 2;
            resolutionButton.Disabled = true;
        }
        else
        {
            fullscreenButton.ButtonPressed = false;
            resolutionButton.Disabled = false;
        }

        volumeSlider.Value = Mathf.DbToLinear(AudioServer.GetBusVolumeDb(0));
        shouldSetValue = true;
    }

    public void _on_resolution_option_button_item_selected(int index)
    {
        if (shouldSetValue)
        {
            DisplayServer.WindowSetSize((Vector2I)resolutions[index]);
        }
    }

    public void _on_check_box_toggled(bool toggle)
    {
        if (shouldSetValue)
        {
            if (toggle)
            {
                resolutionButton.Selected = 2;
                DisplayServer.WindowSetSize((Vector2I)resolutions[2]);
                DisplayServer.WindowSetMode(DisplayServer.WindowMode.ExclusiveFullscreen);
                resolutionButton.Disabled = true;
            }
            else
            {
                DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
                resolutionButton.Disabled = false;
            }
        }
    }

    private void _on_h_slider_value_changed(float value)
    {
        if (shouldSetValue)
        {
            AudioServer.SetBusVolumeDb(AudioServer.GetBusIndex("Master"), Mathf.LinearToDb(value));
            GD.Print(AudioServer.GetBusVolumeDb(AudioServer.GetBusIndex("Master")));
        }
    }
}
