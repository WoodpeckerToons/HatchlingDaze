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

    public void SetNewValueAllOnUI()
    {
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
        }
        else
        {
            fullscreenButton.ButtonPressed = false;
        }

        volumeSlider.Value = Mathf.DbToLinear(AudioServer.GetBusVolumeDb(0));

    }

    public void _on_resolution_option_button_item_selected(int index)
    {
        DisplayServer.WindowSetSize((Vector2I)resolutions[index]);
    }

    public void _on_check_box_toggled(bool toggle)
    {
        if (toggle)
        {
            DisplayServer.WindowSetMode(DisplayServer.WindowMode.ExclusiveFullscreen);
        }
        else
        {
            DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
        }
    }

    private void _on_h_slider_value_changed(float value)
    {
        AudioServer.SetBusVolumeDb(AudioServer.GetBusIndex("Master"), Mathf.LinearToDb(value));
        GD.Print(AudioServer.GetBusVolumeDb(AudioServer.GetBusIndex("Master")));
    }
}
