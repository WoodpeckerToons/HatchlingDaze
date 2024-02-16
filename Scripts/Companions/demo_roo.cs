using Godot;
using System;

public partial class demo_roo : CharacterBody2D
{
	private Node2D player;
	private const string INPUT_LEFT = "Left";
	private const string INPUT_RIGHT = "Right";
	private const string INPUT_UP = "Up";
	private const string INPUT_DOWN = "Down";
	private const string INPUT_JUMP = "Jump";
	private const string INPUT_ATTACK = "Attack";
	private const string INPUT_UNMOUNT = "Pickup";

	public float maxSpeed = 250f;
	public const float JumpVelocity = -400.0f;
	[Export] private Vector2 velocity;
	[Export] private Vector2 direction;
	[Export] private Sprite2D sprite;
	[Export] private AnimationPlayer anim;

	[Export]private bool isRiding;
	[Export]private bool stuff;

	public float gravity = ProjectSettings.GetSetting("physics/2d/default_gravity").AsSingle();

    public override void _Ready()
    {
		isRiding = false;
    }

    public override void _PhysicsProcess(double delta)
	{
		if (isRiding)
		{
			DirectionInput();
			MonuntedAnimation();
            if (player != null) player.Position = new Vector2(Position.X, Position.Y - 20);
			if (Input.IsActionJustPressed(INPUT_UNMOUNT))
			{
				player.GetNode<CharacterBody2D>(".").Visible = true;
				player.Set("onCompanion", false);
				player.Call("OncompanionExit");
				anim.Play("WaitForRide");
				player = null;
				isRiding = false;
			}
		}
		else
		{
			direction = Vector2.Zero;
		}
		Movment(delta);
		Velocity = velocity;
		MoveAndSlide();
	}

	private void DirectionInput()
	{
		Vector2 input = Input.GetVector(INPUT_LEFT, INPUT_RIGHT, INPUT_UP, INPUT_DOWN);
		direction.Y = input.Y;

		if(!IsOnFloor())
		{
			if (velocity.X > 0 && Input.IsActionPressed(INPUT_LEFT))
			{
				direction.X = -1;
			}
			else if (velocity.X < 0 && Input.IsActionPressed(INPUT_RIGHT))
			{
				direction.X = 1;
			}
			else if (velocity.X == 0)
			{
				direction.X = input.X;
			}
			return;
		}

		direction.X = input.X;

		if (direction.X > 0)
		{
			sprite.FlipH = false;
		}
		else if (direction.X < 0)
		{
			sprite.FlipH = true;
		}

	}

	private void Movment(double delta)
	{
		if (!IsOnFloor())
		{
			velocity.Y += gravity * (float)delta;
		}
		else
		{
			velocity.Y = 0;
		}

		if (direction.X != 0)
		{
			if (direction.X > 0)
			{
				if (velocity.X < -75 && IsOnFloor())
				{
					velocity.X = -74;
				}
				velocity.X += 10f;
			}
			else if (direction.X < 0)
			{
				if (velocity.X > 75 && IsOnFloor())
				{
					velocity.X = 74;
				}
				velocity.X -= 10f;
			}

			velocity.X = Mathf.Clamp(velocity.X, -maxSpeed, maxSpeed);
		}
		else if (direction.X == 0)
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, (float)delta * (1000 * 1 + Velocity.X));
		}

		if (isRiding)
		{
			Jump();
		}

	}

	private void Jump()
	{
		if (Input.IsActionJustPressed(INPUT_JUMP) && IsOnFloor())
		{
			velocity.Y = JumpVelocity;
		}
	}

	private void MonuntedAnimation()
	{

        if (!IsOnFloor())
        {
            if (stuff)
            {
                if (velocity.Y < 0)
                {
                    anim.Play("JumpStuff");
                }
                else
                {
                    anim.Play("FallStuff");
                }
            }
            else
            {
                if (velocity.Y < 0)
                {
                    anim.Play("Jump");
                }
                else
                {
                    anim.Play("Fall");
                }
            }
		}
		else
		{
			if (stuff)
			{
                anim.Play("IdleStuff");
            }
			else
			{
				anim.Play("Idle");
			}
        }
    }

	#region Trigger outside Script

	private void OnRideEnter(Node2D body)
	{
		if (body.Name != "Player") return;
		if (player != null) return;

		if (!(bool)body.Get("isFalling")) return;
		stuff = (bool)body.Get("stuff");
		player = body;
		if (stuff)
		{
			anim.Play("MountGroundpoundStuff");
		}
		else
		{
			anim.Play("MountGroundpound");
		}
//        isRiding = true;
		body.Set("onCompanion",true);
		body.Call("OncompanionEnter");
		body.GetNode<CharacterBody2D>(".").Visible = false;
	}

	#endregion

}
