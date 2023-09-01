using Godot;
using System;

public partial class WeaponDrop : CharacterBody2D
{
    public float gravity = ProjectSettings.GetSetting("physics/2d/default_gravity").AsSingle();
    [Export] public float gravityModifier = 0.6f;
    [Export] public string weaponName;

    public override void _Process(double delta)
	{
		if (!IsOnFloor())
		{
			Velocity += new Vector2(-200f * (float)delta, gravity * gravityModifier * (float)delta);

            MoveAndSlide();
        }
	}
}
