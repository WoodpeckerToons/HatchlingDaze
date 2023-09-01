using Godot;
using System;

public partial class EnemyTest : CharacterBody2D
{

	[Export] bool resetTest;
	[Export] float resetTimer;

	float timeToReset;

	[Export] AudioStream stompSound;
	[Export] AudioStream squishpSound;

	[Export] float stompResetTime = 0.5f;
	[Export] float squishResetTime = 2f;

	public override void _Ready()
	{
		GetNode<CollisionPolygon2D>("SquishHitbox/GroundPoundColl").Disabled = true;
		GetNode<CollisionShape2D>("SquishHitbox2/StompColl").Disabled = true;
	}

	private void _on_Area2D_body_entered(Node body)
	{
		if (body.Name != "Player") return;

		resetTimer = 0;
		if ((bool)body.Get("groundPound"))
		{
			body.Set("groundPoundHit", true);
			body.Set("groundPoundEnemyHit", true);
			body.Call("PlaySound", squishpSound);
			CallDeferred("DisableCollision");
			CallDeferred("EnableSquishColl");
			GetNode<AnimationPlayer>("AnimationPlayer").Play("Squish");
			timeToReset = squishResetTime;
		}
		else
		{
			body.Set("isSliding", false);

			body.Call("PlaySound", stompSound);
			body.GetNode<AnimationPlayer>("AnimationPlayer").Play("Fall");
			body.Call("EnemyJump");
			CallDeferred("DisableCollision");
			CallDeferred("EnableStompColl");
			GetNode<AnimationPlayer>("AnimationPlayer").Play("Stomp");
			timeToReset = stompResetTime;
			resetTest = true;
		}
	}

	private void PlayerStillHereCheck(Node body)
	{
		if (body.Name != "Player") return;
		resetTimer = 0;
		resetTest = false;
	}

	private void _on_Area2D2_body_exited(Node body)
	{
		if (body.Name != "Player") return;
		resetTest = true;
	}

	public override void _PhysicsProcess(double delta)
	{
		if (resetTest)
		{
			resetTimer += 1 * (float)delta;

			if(resetTimer >= timeToReset)
			{
				resetTest = false;
				GetNode<AnimationPlayer>("AnimationPlayer").Play("Idle");
				GetNode<CollisionPolygon2D>("SquishHitbox/GroundPoundColl").Disabled = true;
				GetNode<CollisionShape2D>("SquishHitbox2/StompColl").Disabled = true;
				GetNode<CollisionShape2D>("CollisionShape2D").Disabled = false;
				GetNode<CollisionShape2D>("Area2D/CollisionShape2D").Disabled = false;
				GetNode<CollisionShape2D>("Area2D3/CollisionShape2D").Disabled = false;
			}
		}
	}

	private void DisableCollision()
	{
		GetNode<CollisionShape2D>("CollisionShape2D").Disabled = true;
		GetNode<CollisionShape2D>("Area2D/CollisionShape2D").Disabled = true;
	}
	private void DisableStompCollision()
	{
		GetNode<CollisionShape2D>("SquishHitbox2/StompColl").Disabled = true;
	}

	private void EnableSquishColl()
	{
		GetNode<CollisionShape2D>("SquishHitbox2/StompColl").Disabled = true;
		GetNode<CollisionShape2D>("Area2D3/CollisionShape2D").Disabled = true;
		GetNode<CollisionPolygon2D>("SquishHitbox/GroundPoundColl").Disabled = false;
	}

	private void EnableStompColl()
	{
		GetNode<CollisionShape2D>("SquishHitbox2/StompColl").Disabled = false;
	} 
	private void Hit(Node body)
	{
		switch ((string)body.Get("equippedWeapon"))
		{
			case "None":
                resetTimer = 0;
                body.Call("PlaySound", stompSound);
                CallDeferred("DisableCollision");
                CallDeferred("EnableStompColl");
                GetNode<AnimationPlayer>("AnimationPlayer").Play("Stomp");
                timeToReset = stompResetTime;
                resetTest = true;
                break;
            case "Hammer":
                resetTimer = 0;
                body.Set("groundPoundHit", true);
                body.Set("groundPoundEnemyHit", true);
                body.Call("PlaySound", squishpSound);
                CallDeferred("DisableCollision");
                CallDeferred("EnableSquishColl");
                GetNode<AnimationPlayer>("AnimationPlayer").Play("Squish");
                timeToReset = squishResetTime;
                resetTest = true;
                break;
            default:
				break;
		}


	}
}
