using Godot;
using System;
using System.Collections.Generic;
using static Godot.Image;

public partial class Player : CharacterBody2D
{
	private const string INPUT_LEFT = "Left";
	private const string INPUT_RIGHT = "Right";
	private const string INPUT_UP = "Up";
	private const string INPUT_DOWN = "Down";
	private const string INPUT_JUMP = "Jump";
	private const string INPUT_PICKUP = "Pickup";
	private const string INPUT_GUARD = "Guard1";
	private const string INPUT_GUARD2 = "Guard2";
	private const string INPUT_HOLDPATTY = "PattyHold";
	private const string INPUT_ATTACK = "Attack";
	[Export]private Vector2 velocity;
	[Export]private Vector2 direction;

	public float maxSpeed = 250f;
	[Export] public float movmentAirVelocity = 10f;
	[Export] public float walkSpeed = 200f;
	[Export] public float runSpeed = 250f;
	[Export] public float pattyStuffSpdModif;
	[Export] public float pattyStuffJmpModif;
	[Export] public float pattyStuffSlideModif;
	[Export] private float speedSlopeModifier = 20f;

	public float gravity = ProjectSettings.GetSetting("physics/2d/default_gravity").AsSingle();
	[Export] public float gravityModifier = 1f;
	[Export] public float JumpVelocity = -350f;
	[Export] public float doubleJumpVelocity = -250f;
	[Export] public float bounceJumpVelocity = -150f;
	[Export] public float srpingboardJumpVelocity = -500f;
	[Export] public float enemyJumpHigh = -350;
	[Export] public float enemyJumpLow = -270f;
	[Export] public float ladderDownModifier;
	[Export] public float ladderStuffDownModifier;

	AudioStreamPlayer audioPlayer;

	[Export] AudioStream jumpSound;
	[Export] AudioStream springJumpSound;
	[Export] AudioStream doubleJumpSound;
	[Export] AudioStream groundPoundEndSound;
	[Export] AudioStream sittingSound;
	[Export] AudioStream snickerSound;
	[Export] AudioStream guardingSound;
	[Export] AudioStream ladderEndSound;
	[Export] AudioStream startRunSound;
	[Export] AudioStream meteorSound;
	[Export] AudioStream bounceSound;

	private bool doubleJump;
	private bool onLadder;
	private bool onLadderEnd;
	private bool ladderClimb;
	private bool ladderClimbEnd;
	private bool isSliding;
	private bool cancelSliding;
	public bool debugTest;

	public string currentAnim;
	public bool shouldLoop;


	[Export]private bool keepMomentum;

	private AnimationPlayer animationPlayer;
	private Sprite2D sprite;

	private bool groundPoundHit;
	private bool groundPound;
	private bool groundPoundEnd;
	private bool groundPoundEnemyHit;
	private bool groundPoundCancel;
	[Export]private bool groundPoundhigh;
	public float groundPoundDistanceStart;
	public float groundPoundDistance;


	private float maxFallSpeed = 600;

	private float ladderPosX;
	private bool canGroundPound;
	private bool sitting;
	private bool sittingAnim;
	private bool slidingAnim;
	private bool isRolling;
	private bool guarding;
	private bool onPatty;
	[Export] private bool attack;
	[Export] string equippedWeapon;
	[Export] Node weaponToPickUp;
	private bool keepBackAnim;
	private float guardingTime;
	private float guardingCooldown;
	public bool turnaround;

	[Export]private int tapToRun;
	[Export]private float resetTapToRun;
	private bool pattyHolding;
	public bool pattySpringSpawned;
	public bool springJump;
	private bool stuff;
	private bool cheatyertle;
	public bool onCompanion;
	public bool isFalling;
	public bool bounce;
	public bool hasBounce;

	public List<Node> pattyStack = new List<Node>();


	public void AddToPattyStack(Node node)
	{
		pattyStack.Add(node);
		GD.Print(pattyStack.Count);
	}

	public void StackThePattycakes()
	{
		int posMargin = 0;

		for (int i = 0; i < pattyStack.Count; i++)
		{
			pattyStack[i].GetNode<CharacterBody2D>(".").Set("stack", true);
			pattyStack[i].GetNode<CharacterBody2D>(".").Position = new Vector2(pattyStack[i].GetNode<CharacterBody2D>(".").Position.X, pattyStack[i].GetNode<CharacterBody2D>(".").Position.Y + posMargin);
			posMargin += 9;
		}
	}

	public void ClearPattycakeStack()
	{
		for (int i = 0; i < pattyStack.Count; i++)
		{
			pattyStack[i].QueueFree();
		}
		pattyStack.Clear();
	}

	public override void _Ready()
	{
		SetMeta("type", "player");
		weaponToPickUp = null;
		FloorSnapLength = 10.0f;
		guardingTime = 3;
		canGroundPound = true;
		animationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
		audioPlayer = GetNode<AudioStreamPlayer>("AudioStreamPlayer");
		sprite = GetNode<Sprite2D>("Sprite2D");
	}

	public void EnableDebugMod()
	{
		if (debugTest)
		{
			GetNode<CharacterBody2D>(".").CollisionLayer = 1;
			GetNode<CharacterBody2D>(".").CollisionMask = 1;
			GetNode<CollisionShape2D>("PlayerCollider").SetDeferred("Disable", false);
			GetNode<Area2D>("LadderCheck").Monitoring = true;
			GetNode<Area2D>("AttackHitbox").Monitoring = true;
			GetNode<Area2D>("DroppedItemDetect").Monitoring = true;
			GetNode<Sprite2D>("Sprite2D").ZIndex = 1;
		}
		else
		{
			GetNode<CharacterBody2D>(".").CollisionLayer = 128;
			GetNode<CharacterBody2D>(".").CollisionMask = 128;
			GetNode<Area2D>("LadderCheck").Monitoring = false;
			GetNode<Area2D>("AttackHitbox").Monitoring = false;
			GetNode<Area2D>("DroppedItemDetect").Monitoring = false;
			GetNode<Sprite2D>("Sprite2D").ZIndex = 99;
			groundPound = false;

		}
	}

	public override void _PhysicsProcess(double delta)
	{
		if (debugTest)
		{
			float speed = maxSpeed;

			if (Input.IsKeyPressed(Key.Shift))
			{
				speed = maxSpeed*2;
			}

			Vector2 input = Input.GetVector(INPUT_LEFT, INPUT_RIGHT, INPUT_UP, INPUT_DOWN);
			velocity.Y = input.Y * speed;
			velocity.X = input.X * speed;
			Velocity = velocity;
			MoveAndSlide();
			return;
		}

		if (onCompanion) return;


		isPlayerFalling();

		if (IsOnFloor())
		{
			groundPoundDistance = 0;
			if (GetNode<AudioStreamPlayer>("MeteorEffectVFX/MeteorEffectSound").Playing)
			{
				GetNode<AudioStreamPlayer>("MeteorEffectVFX/MeteorEffectSound").Playing = false;
			}
			if (GetNode<AnimationPlayer>("MeteorEffectVFX/MeteorEffectAnim").CurrentAnimation != "None")
			{
				GetNode<AnimationPlayer>("MeteorEffectVFX/MeteorEffectAnim").Play("None");
			}
		}

		if (animationPlayer.CurrentAnimation == "Stuff" || animationPlayer.CurrentAnimation == "Spawn_Pattycake")
		{
			pattyHolding = false;
			return;
		}

		if (!isSliding && !keepMomentum)
		{
			animationPlayer.SpeedScale = 1;
		}

		if (IsOnCeiling() && !groundPound)
		{
			velocity.Y = 0;
			Velocity = velocity;
		}

		SummonPattycake();

		if (pattyHolding)
		{
			return;
		}

		FloorConstantSpeed = isSliding;

		DirectionInput();

		if (onPatty)
		{
			PattycakeMovment(delta);
			PattyAnimation();
			return;
		}
		else
		{
			Attack();
			if (attack)
			{
				return;
			}

			Guarding(delta);

			GetNode<GpuParticles2D>("SlideDustParticles").Emitting = isSliding;

			if (guarding) return;

			if (Input.IsActionJustReleased(INPUT_UP) && cancelSliding)
			{
				cancelSliding = false;
			}

			GroundPoundToSlide();

			if (isSliding)
			{
				Slinding(delta);
				return;
			}
			else if (!keepMomentum && !groundPound)
			{
				GetNode<CollisionShape2D>("PlayerCollider").Scale = new Vector2(1.5f, 1f);
			}

			if (!groundPound)
			{
				Movement(delta);
				Animations();
				GroundPoundStart();
			}
			else
			{
				if(GetNode<CharacterBody2D>(".").CollisionLayer == 4)
				{
					velocity.Y += gravity * gravityModifier * (float)delta;
					Velocity = velocity;
				}
				groundPoundDistance = groundPoundDistanceStart - Position.Y;

				if(groundPoundDistance < -245f)
				{
					if (!groundPoundhigh && !IsOnFloor())
					{
						GetNode<AnimationPlayer>("MeteorEffectVFX/MeteorEffectAnim").Play("MeteorEffectStart");
						GetNode<AudioStreamPlayer>("MeteorEffectVFX/MeteorEffectSound").Playing = true;
					}
					groundPoundhigh = true;

				}

				if (groundPoundDistance < -245f && !IsOnFloor())
				{
					if (stuff)
					{
						PlayNewAnimation("GroundPoundHigh_Stuff", false);
					}
					else
					{
						PlayNewAnimation("GroundPoundHigh", false);
					}
				}

			}

			if (springJump)
			{
				velocity.Y = srpingboardJumpVelocity;
				Velocity = velocity;
				PlaySound(springJumpSound);
				ClearPattycakeStack();
				springJump = false;
			}

		}
		if (bounce && IsOnFloor())
		{
			PlayNewAnimation("Bounce", false);
			PlaySound(bounceSound);
			keepMomentum = true;
			velocity.Y = bounceJumpVelocity;
			Velocity = velocity;
			bounce = false;
			hasBounce = true;
		}
		if (!bounce && Input.IsActionPressed(INPUT_JUMP) && !IsOnFloor() && !hasBounce)
		{
			bounce = true;
		}

		if (!Input.IsActionPressed(INPUT_JUMP) && bounce)
		{
			bounce = false;
		}
		MoveAndSlide();
	}

	private void SummonPattycake()
	{
		if (Input.IsActionJustPressed(INPUT_HOLDPATTY) && IsOnFloor() && !isSliding && !attack && !sitting && !groundPound)
		{
			if (turnaround)
			{
				turnaround = false;
			}
			if (!pattyHolding)
			{
				if (onPatty)
				{
					PlayNewAnimation("pattycake_hold_ride",false);
				}
				else if (stuff)
				{
					PlayNewAnimation("pattycake_hold_stuff",false);
				}
				else
				{
					PlayNewAnimation("pattycake_hold",false);
				}
			}

			if(pattyHolding)
			{
				PlayNewAnimation("pattycake_hide",false);
			}

			if (!pattySpringSpawned || cheatyertle)
			{
				if (pattyHolding && onPatty)
				{
					onPatty = false;
				}
				pattyHolding = !pattyHolding;
			}
			stuff = false;
		}

		if (pattyHolding)
		{
			velocity.X = 0;
			Velocity = velocity;
			if ((Input.IsActionJustPressed(INPUT_ATTACK)))
			{
				onPatty = true;
				pattyHolding = false;
			}

			if(Input.IsActionJustPressed(INPUT_DOWN))
			{
				PlayNewAnimation("Stuff",false);
				onPatty = false;
				stuff = true;
			}

			if (Input.IsActionJustPressed(INPUT_UP))
			{
				PlayNewAnimation("Spawn_Pattycake",false);
			}

			isSliding = false;
			sitting = false;
		}

	}

	public void SpawnPattycake()
	{
		PackedScene pattySpring = ResourceLoader.Load<PackedScene>("res://Scenes/Player/NewPattyCakeSpringBoard.tscn");
		Node newPattySpring = (Node)pattySpring.Instantiate();
		GetTree().Root.GetChild(0).AddChild(newPattySpring);
		newPattySpring.Call("SpawnPattyCake", sprite.FlipH, GetNode<CharacterBody2D>("."));
		newPattySpring.GetNode<RigidBody2D>(".").Position = new Vector2(Position.X, Position.Y + 14f);
		Position = new Vector2(Position.X, Position.Y - 10f);
		pattySpringSpawned = true;
		onPatty = false;
		pattyHolding = false;

	}

	private void Attack()
	{
		if (groundPound)
		{
			return;
		}

		if (Input.IsActionJustPressed(INPUT_ATTACK) && IsOnFloor() && !isSliding && !ladderClimb && !sitting && !attack)
		{
			if (equippedWeapon == "None")
			{
				PlayNewAnimation("Attack", false);
			}
			else
			{
				PlayNewAnimation(equippedWeapon, false);
			}

			velocity.X = 0;
			Velocity = velocity;
			MoveAndSlide();

			if (turnaround)
			{
				turnaround = false;
			}
			attack = true;
		}


	}

	private void PeckAttack()
	{

		GetNode<Area2D>("AttackHitbox").GetNode<CollisionShape2D>("AttackCollision").Position = new Vector2(0, 1);
		((RectangleShape2D)GetNode<Area2D>("AttackHitbox").GetNode<CollisionShape2D>("AttackCollision").Shape).Size = new Vector2(23, 8);

		if (sprite.FlipH)
		{
			GetNode<Area2D>("AttackHitbox").Position = new Vector2(-20, GetNode<Area2D>("AttackHitbox").Position.Y);
			GetNode<Area2D>("AttackHitbox").GetNode<CollisionShape2D>("AttackCollision").Position = new Vector2(-1.5f, GetNode<Area2D>("AttackHitbox").GetNode<CollisionShape2D>("AttackCollision").Position.Y);
		}
		else
		{
			GetNode<Area2D>("AttackHitbox").Position = new Vector2(20, GetNode<Area2D>("AttackHitbox").Position.Y);
			GetNode<Area2D>("AttackHitbox").GetNode<CollisionShape2D>("AttackCollision").Position = new Vector2(1.5f, GetNode<Area2D>("AttackHitbox").GetNode<CollisionShape2D>("AttackCollision").Position.Y);
		}

		GetNode<Area2D>("AttackHitbox").Monitoring = true;
	}

	private void HammerAttack()
	{

		GetNode<Area2D>("AttackHitbox").GetNode<CollisionShape2D>("AttackCollision").Position = new Vector2(0, 17);
		((RectangleShape2D)GetNode<Area2D>("AttackHitbox").GetNode<CollisionShape2D>("AttackCollision").Shape).Size = new Vector2(20, 15);

		if (sprite.FlipH)
		{
			GetNode<Area2D>("AttackHitbox").Position = new Vector2(-20, GetNode<Area2D>("AttackHitbox").Position.Y);
		}
		else
		{
			GetNode<Area2D>("AttackHitbox").Position = new Vector2(20, GetNode<Area2D>("AttackHitbox").Position.Y);
		}

		GetNode<Area2D>("AttackHitbox").Monitoring = true;
	}

	private void Guarding(double delta)
	{
		if ((Input.IsActionPressed(INPUT_GUARD) || Input.IsActionPressed(INPUT_GUARD2)) && guardingCooldown == 0 && IsOnFloor() && !groundPound && !keepMomentum)
		{
			if (!guarding)
			{
				PlaySound(guardingSound);
			}
			guarding = true;
			isSliding = false;
			sitting = false;
			sittingAnim = false;
			slidingAnim = false;
		}
		else if ((!Input.IsActionPressed(INPUT_GUARD) && !Input.IsActionPressed(INPUT_GUARD)) && !isRolling)
		{
			if (guarding)
			{
				GetNode<CharacterBody2D>(".").CollisionLayer = 1;
				GetNode<CharacterBody2D>(".").CollisionMask = 1;
			}
			guarding = false;
			if (guardingTime < 3)
			{
				guardingTime += (float)delta;
			}
		}

		if (guarding)
		{
			if (guardingTime > 0 || isRolling)
			{
				GetNode<CharacterBody2D>(".").CollisionLayer = 8;
				GetNode<CharacterBody2D>(".").CollisionMask = 8;
				if (isRolling)
				{
					velocity.X = Mathf.MoveToward(Velocity.X, 0, (float)delta * 1500);
					if (velocity.X == 0)
					{
						isRolling = false;
					}
				}
				else
				{
					velocity = Vector2.Zero;
					//guardingTime -= (float)delta;
					PlayNewAnimation("Guard",true);
					if (Input.IsActionJustPressed(INPUT_LEFT))
					{
						if (sprite.FlipH)
						{
							sprite.FlipH = false;
						}
						isRolling = true;
						velocity.X = -450;
						PlayNewAnimation("Roll",false);
						//guardingTime -= 1.5f;
					}
					else if (Input.IsActionJustPressed(INPUT_RIGHT))
					{
						if (!sprite.FlipH)
						{
							sprite.FlipH = true;
						}
						isRolling = true;
						velocity.X = 450;
						PlayNewAnimation("Roll",false);
						//guardingTime -= 1.5f;
					}
				}

			}
			else if (guardingTime <= 0 && !isRolling)
			{
				guarding = false;
				GetNode<CharacterBody2D>(".").CollisionLayer = 1;
				GetNode<CharacterBody2D>(".").CollisionMask = 1;
				guardingCooldown = 3;
			}

			if (!IsOnFloor())
			{
				velocity.Y += maxFallSpeed;
			}

			Velocity = velocity;
			MoveAndSlide();
		}

	}

	private float GetSlopeAngle()
	{
		float angle = GetFloorAngle();
		return angle;
	}

	private float GetSlopeDirection()
	{
		Vector2 normal = GetFloorNormal();

		return normal.X;
	}

	private void GroundPoundToSlide()
	{
		if (IsOnFloor() && groundPound)
		{
			if (GetSlopeAngle() != 0)
			{
				isSliding = true;
				return;
			}

			if (groundPoundhigh)
			{
				if (stuff) 
				{
					PlayNewAnimation("GroundPoundHighEnd_Stuff", false);
				}
				else
				{
					PlayNewAnimation("GroundPoundHighEnd", false);
				}
				groundPoundhigh = false;
			}
			else
			{
				if (stuff)
				{
					PlayNewAnimation("GroundPoundEnd_Stuff", false);
				}
				else
				{
					PlayNewAnimation("GroundPoundEnd", false);
				}
			}
		}

		if (groundPoundEnd && direction.Y <= 0)
		{
			groundPoundEnd = false;
		}

		if (keepMomentum && direction.Y <= 0)
		{
			canGroundPound = true;
		}
	}

	private void GroundPoundStart()
	{
		if (Input.IsActionJustPressed(INPUT_DOWN) && !ladderClimb && !IsOnFloor() && canGroundPound) // && velocity.Y > 0
		{
			groundPound = true;
			sitting = false;
			GetNode<CollisionShape2D>("PlayerCollider").Scale = new Vector2(1.1f, 1f);
			Velocity = Vector2.Zero;
			if (stuff)
			{
				PlayNewAnimation("GroundPound_Stuff",false);
			}
			else
			{
				PlayNewAnimation("GroundPound",false);
			}
			groundPoundDistanceStart = Position.Y;

		}
	}

	private void Slinding(double delta)
	{
		if (!IsOnFloor())
		{
			keepMomentum = true;
			canGroundPound = true;
			slidingAnim = false;
			isSliding = false;
			return;
		}

		if (Input.IsActionJustPressed(INPUT_JUMP) && isSliding)
		{
			Jump();
			MoveAndSlide();
			isSliding = false;
			slidingAnim = false;
			PlaySound(jumpSound);
			keepMomentum = true;
		}

		if (groundPound || groundPoundEnd)
		{
			groundPound = false;
			groundPoundEnd = false;
			GetNode<CharacterBody2D>(".").CollisionLayer = 1;
			GetNode<CharacterBody2D>(".").CollisionMask = 1;
			PlayNewAnimation("Fall",false);
			velocity.X = 400 * GetSlopeDirection();
		}

		canGroundPound = false;

		GetNode<CollisionShape2D>("PlayerCollider").Scale = new Vector2(0.3f, 1f);

		if (IsOnFloor())
		{
			if (!stuff)
			{
				velocity.X = Mathf.MoveToward(velocity.X, 700 * GetSlopeDirection(), 3 * (1 + GetSlopeAngle()));
			}
			else
			{
				velocity.X = Mathf.MoveToward(velocity.X, 1250 * GetSlopeDirection(), 3 * (1 + GetSlopeAngle()) * pattyStuffSlideModif);
			}
		}
		else
		{
			velocity.X = Velocity.X;
		}

		if (!IsOnFloor())
		{
			velocity.Y += gravity * gravityModifier * (float)delta;
		}
		else if(velocity.Y > 0)
		{
			velocity.Y = 0;
		}

		Velocity = velocity;
		MoveAndSlide();

		if (IsOnFloor())
		{
			if (GetSlopeDirection() > 0 && !sprite.FlipH && velocity.X > 0 || GetSlopeDirection() < 0 && sprite.FlipH && velocity.X < 0)
			{
				if (GetSlopeAngle() < 0.6 && GetSlopeAngle() != 0)
				{
					if (stuff)
					{
						PlayNewAnimation("Slope_22.5_FD_Stuff",true);
					}
					else
					{
						PlayNewAnimation("Slope_22.5_FD",false);
					}
					if (sprite.FlipH)
					{
						GetNode<GpuParticles2D>("SlideDustParticles").Position = new Vector2(16, 12);
					}
					else
					{
						GetNode<GpuParticles2D>("SlideDustParticles").Position = new Vector2(-16, 12);
					}
					
				}
				else if (GetSlopeAngle() > 0.6)
				{
					if (stuff)
					{
						PlayNewAnimation("Slope_45_FD_Stuff",true);
					}
					else
					{
						PlayNewAnimation("Slope_45_FD",false);
					}
					if (sprite.FlipH)
					{
						GetNode<GpuParticles2D>("SlideDustParticles").Position = new Vector2(13, 12);
					}
					else
					{
						GetNode<GpuParticles2D>("SlideDustParticles").Position = new Vector2(-13, 12);
					}
				   
				}
			}
			else if (GetSlopeDirection() > 0 && !sprite.FlipH && velocity.X < 0 || GetSlopeDirection() < 0 && sprite.FlipH && velocity.X > 0)
			{
				if (GetSlopeAngle() < 0.6 && GetSlopeAngle() != 0)
				{
					if (stuff)
					{
						PlayNewAnimation("Slope_22.5_BD_Stuff",true);
					}
					else
					{
						PlayNewAnimation("Slope_22.5_BD",false);
					}
					if (sprite.FlipH)
					{
						GetNode<GpuParticles2D>("SlideDustParticles").Position = new Vector2(16, 12);
					}
					else
					{
						GetNode<GpuParticles2D>("SlideDustParticles").Position = new Vector2(-16, 12);
					}
					

				}else if (GetSlopeAngle() > 0.6)
				{
					if (stuff)
					{
						PlayNewAnimation("Slope_45_BD_Stuff",true);
					}
					else
					{
						PlayNewAnimation("Slope_45_BD",false);
					}
					if (sprite.FlipH)
					{
						GetNode<GpuParticles2D>("SlideDustParticles").Position = new Vector2(13, 12);
					}
					else
					{
						GetNode<GpuParticles2D>("SlideDustParticles").Position = new Vector2(-13, 12);
					}

				}
			}
			else
			{
				if (!sprite.FlipH && velocity.X < 0 && GetSlopeDirection() < 0 || sprite.FlipH && velocity.X > 0 && GetSlopeDirection() > 0)
				{
					if (GetSlopeAngle() < 0.6 && GetSlopeAngle() != 0)
					{
						if (stuff)
						{
							PlayNewAnimation("Slope_22.5_BU_Stuff",true);
						}
						else
						{
							PlayNewAnimation("Slope_22.5_BU",false);
						}
						if (sprite.FlipH)
						{
							GetNode<GpuParticles2D>("SlideDustParticles").Position = new Vector2(-16, 15);
						}
						else
						{
							GetNode<GpuParticles2D>("SlideDustParticles").Position = new Vector2(16, 15);
						}

					}
					else if (GetSlopeAngle() > 0.6)
					{
						if (stuff)
						{
							PlayNewAnimation("Slope_45_BU_Stuff",true);
						}
						else
						{
							PlayNewAnimation("Slope_45_BU",false);
						}
						if (sprite.FlipH)
						{
							GetNode<GpuParticles2D>("SlideDustParticles").Position = new Vector2(-14, 11);
						}
						else
						{
							GetNode<GpuParticles2D>("SlideDustParticles").Position = new Vector2(14, 11);
						}
						
					}
				}
				else
				{
					if (GetSlopeAngle() < 0.6 && GetSlopeAngle() != 0)
					{
						if (stuff)
						{
							PlayNewAnimation("Slope_22.5_FU_Stuff",true);
						}
						else
						{
							PlayNewAnimation("Slope_22.5_FU",false);
						}
						GetNode<GpuParticles2D>("SlideDustParticles").Position = new Vector2(0, 23);
					}
					else if (GetSlopeAngle() == 0)
					{
						if (sprite.FlipH)
						{
							if (velocity.X < 0)
							{
								if (stuff)
								{
									PlayNewAnimation("Slide_0_For_Stuff",true);
								}
								else
								{
									PlayNewAnimation("Slide_0_For",false);
								}
								keepBackAnim = false;
							}
							else if (velocity.X > 0)
							{
								if (stuff)
								{
									PlayNewAnimation("Slide_0_Bac_Stuff",true);
								}
								else
								{
									PlayNewAnimation("Slide_0_Bac",false);
								}
								keepBackAnim = true;
							}
							GetNode<GpuParticles2D>("SlideDustParticles").Position = new Vector2(10, 23);
						}
						else
						{
							if (velocity.X > 0)
							{
								if (stuff)
								{
									PlayNewAnimation("Slide_0_For_Stuff",true);
								}
								else
								{
									PlayNewAnimation("Slide_0_For",false);
								}
								keepBackAnim = false;
							}
							else if (velocity.X < 0)
							{
								if (stuff)
								{
									PlayNewAnimation("Slide_0_Bac_Stuff",true);
								}
								else
								{
									PlayNewAnimation("Slide_0_Bac",false);
								}
								keepBackAnim = true;
							}
							GetNode<GpuParticles2D>("SlideDustParticles").Position = new Vector2(-10, 23);
						}
					}
					else if (GetSlopeAngle() > 0.6)
					{
						if (stuff)
						{
							PlayNewAnimation("Slope_45_FU_Stuff",true);
						}
						else
						{
							PlayNewAnimation("Slope_45_FU",false);
						}
						if (sprite.FlipH)
						{
							GetNode<GpuParticles2D>("SlideDustParticles").Position = new Vector2(4, 23);
						}
						else
						{
							GetNode<GpuParticles2D>("SlideDustParticles").Position = new Vector2(-4, 23);
						}

					}
				}

			}
		}

		if (isSliding)
		{

			if (!GetNode<AudioStreamPlayer>("SlideAudioPlayer").Playing)
			{
				GetNode<AudioStreamPlayer>("SlideAudioPlayer").Play();
			}

			if (MathF.Abs(velocity.X) <= 301)
			{
				AudioServer.SetBusVolumeDb(AudioServer.GetBusIndex("Slide sfx"), Mathf.LinearToDb(MathF.Abs(velocity.X) / 300));
				animationPlayer.SpeedScale = MathF.Abs(velocity.X / 300);
			}

			if ((Input.IsActionPressed(INPUT_UP) || velocity.X == 0 && GetSlopeAngle() == 0))
			{
				if(Velocity.X == 0 && !onLadderEnd && !turnaround)
				{
					sitting = true;
				}
				if (Input.IsActionPressed(INPUT_UP))
				{
					cancelSliding = true;
				}

				isSliding = false;
				keepMomentum = false;
				canGroundPound = true;
				GetNode<CollisionShape2D>("PlayerCollider").Scale = new Vector2(1.5f, 1f);
			}
		}
	}

	private void DirectionInput()
	{
		Vector2 input = Input.GetVector(INPUT_LEFT, INPUT_RIGHT, INPUT_UP, INPUT_DOWN);
		direction.Y = input.Y;

		if (sitting && IsOnFloor())
		{
			direction.X = 0;
			return;
		}
		else if (keepMomentum &&!IsOnFloor())
		{
			if(velocity.X > 0 && Input.IsActionPressed(INPUT_LEFT))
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

	}

	private void Movement(double delta)
	{

		if (sitting && velocity.X != 0 && direction.X == 0 && IsOnFloor())
		{
			if (sprite.FlipH)
			{
				GetNode<GpuParticles2D>("SlideDustParticles").Position = new Vector2(10, 23);
			}
			else
			{
				GetNode<GpuParticles2D>("SlideDustParticles").Position = new Vector2(-10, 23);
			}
			GetNode<GpuParticles2D>("SlideDustParticles").Emitting = true;
		}

		if (weaponToPickUp != null && Input.IsActionJustPressed(INPUT_PICKUP))
		{
			PickUpWeapon();
		}

		if (IsOnFloor() && Input.IsActionPressed(INPUT_DOWN) && !isSliding && !keepMomentum && GetSlopeAngle() != 0 && !onLadder && !cancelSliding)
		{
			if (turnaround)
			{
				turnaround = false;
			}
			direction.X = 0;
			velocity.X = velocity.X * 0.25f;
			Velocity = velocity;
			if (!isSliding && !sitting)
			{
				if (onLadder)
				{
					PlaySound(ladderEndSound);
				}
				else
				{
					if (!hasBounce)
					{
						PlaySound(sittingSound);
					}
				}
			}
			isSliding = true;
			slidingAnim = true;
			return;
		}

		if (sitting && GetSlopeAngle() != 0)
		{
			sitting = false;
			isSliding = true;
		}

		if (IsOnFloor() && !isSliding && !sitting)
		{
			TapToRun(delta);
		}

		if ((Input.IsActionPressed(INPUT_JUMP) || Input.IsActionPressed(INPUT_DOWN)) && keepMomentum && IsOnFloor())
		{
			isSliding = true;
		}

		if (!IsOnFloor())
		{
			velocity.Y += gravity * gravityModifier * (float)delta;
		}
		else
		{
			velocity.Y = 0;
		}

		Jump();

		if (direction.X != 0)
		{
			if (direction.X > 0)
			{
				if(velocity.X < -75 && IsOnFloor())
				{
					turnaround = true;
					velocity.X = -74;
				}

				if (IsOnFloor())
				{
					velocity.X += 10f;
				}
				else
				{
					velocity.X += movmentAirVelocity;
				}
			}
			else if (direction.X < 0)
			{
				if (velocity.X > 75 && IsOnFloor())
				{
					turnaround = true;
					velocity.X = 74;
				}

				if (IsOnFloor())
				{
					velocity.X -= 10f;
				}
				else
				{
					velocity.X -= movmentAirVelocity;
				}
			}
			velocity.X = Mathf.Clamp(velocity.X, -maxSpeed, maxSpeed);;
		}else if (direction.X == 0 && !keepMomentum)
		{
			if (sitting)
			{
				velocity.X = Mathf.MoveToward(Velocity.X, 0, (float)delta * (500));
			}
			else
			{
				velocity.X = Mathf.MoveToward(Velocity.X, 0, (float)delta * (1000 * 1 + Velocity.X));
			}
		}

		if(GetSlopeAngle() > 0.7f && direction.X == 0)
		{
			velocity.X += speedSlopeModifier * GetSlopeDirection();
		}

		LadderMovment();

		Velocity = velocity;
	}

	private void PattycakeMovment(double delta)
	{
		maxSpeed = 300;
		if (!IsOnFloor())
		{
			velocity.Y += gravity * gravityModifier * (float)delta;
		}
		else
		{
			velocity.Y = 0;
		}

		Jump();

		if (direction.X != 0)
		{
			if (direction.X > 0)
			{
				if (velocity.X < -75 && IsOnFloor())
				{
					turnaround = true;
					velocity.X = -74;
				}
				velocity.X += 10f;
			}
			else if (direction.X < 0)
			{
				if (velocity.X > 75 && IsOnFloor())
				{
					turnaround = true;
					velocity.X = 74;
				}
				velocity.X -= 10f;
			}
			velocity.X = Mathf.Clamp(velocity.X, -maxSpeed, maxSpeed);
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, (float)delta * (1000 * 1 + Velocity.X));
		}

		if (Input.IsActionJustPressed(INPUT_HOLDPATTY))
		{
            velocity.Y = JumpVelocity;
			SpawnPattycake();
            onPatty = false;
        }


		Velocity = velocity;
        MoveAndSlide();
    }

	private void TapToRun(double delta)
	{
		if(Input.IsActionJustPressed(INPUT_RIGHT) && !stuff)
		{
			if (tapToRun == 0)
			{
				resetTapToRun = 0.25f;
				tapToRun++;
			}
			else if (tapToRun == 1 && velocity.X < 0)
			{
				resetTapToRun = 0.25f;
			}
			else if(tapToRun == 1)
			{
				tapToRun++;
				PlaySound(startRunSound);
			}
		}


		if (Input.IsActionJustPressed(INPUT_LEFT) && !stuff)
		{
			if (tapToRun == 0)
			{
				resetTapToRun = 0.25f;
				tapToRun++;
			}
			else if (tapToRun == 1 && velocity.X > 0)
			{
				resetTapToRun = 0.25f;
			}
			else if(tapToRun == 1)
			{
				tapToRun++;
				PlaySound(startRunSound);
			}
		}


		if (resetTapToRun > 0 && tapToRun == 1)
		{
			resetTapToRun -= (float)delta;
		}

		if(resetTapToRun <= 0 && tapToRun == 1)
		{
			tapToRun = 0;
		}

		if (Mathf.Abs(velocity.X) <= 30 && direction.X == 0 && tapToRun == 2)
		{
			tapToRun = 0;
			resetTapToRun = 0;
		}

		if (tapToRun < 2)
		{
			if (!stuff)
			{
				maxSpeed = walkSpeed;
			}
			else
			{
				maxSpeed = walkSpeed * pattyStuffSpdModif;
			}
		}
		else
		{
			maxSpeed = runSpeed;
		}

	}

	private void Jump()
	{
		if (IsOnFloor() || ladderClimb)
		{
			doubleJump = true;

			if (keepMomentum && velocity.Y <=0)
			{
				keepMomentum = false;
			}
		}

		if (Input.IsActionJustPressed(INPUT_JUMP))
		{
			if ((IsOnFloor()) && !groundPoundEnemyHit && !springJump && Velocity.Y >= 0)  
			{
				cancelSliding = false;
				if (stuff)
				{
					velocity.Y = JumpVelocity * pattyStuffJmpModif;
				}
				else
				{
					velocity.Y = JumpVelocity;
				}
				PlaySound(jumpSound);
				hasBounce = false;
			}
			if (!IsOnFloor() && doubleJump && !stuff && !ladderClimb)
			{
				PlaySound(doubleJumpSound);

				velocity.Y = doubleJumpVelocity;
				doubleJump = false;
			}
		}
	}

	private void LadderMovment()
	{
		if (!onLadder || groundPound || keepMomentum && !onLadderEnd || isSliding || sitting && !onLadderEnd)
		{
			return;
		}

		if (direction.Y > 0 && onLadder && !ladderClimbEnd && !onLadderEnd && !IsOnFloor())
		{
			ladderClimbEnd = true;
		}

		if (direction.Y != 0)
		{
			if(direction.Y > 0 && IsOnFloor())
			{
				return;
			}
			ladderClimb = true;
			turnaround = false;
			Position = new Vector2(ladderPosX, Position.Y);
		}

		if (!ladderClimb)
		{
			return;
		}

		direction.X = 0;
		velocity.X = 0;
		gravityModifier = 0f;
		tapToRun = 0;
		maxSpeed = walkSpeed;

		if (IsOnFloor())
		{
			ladderClimb = false;
			gravityModifier = 1f;
		}

		if (direction.Y > 0)
		{
			if (stuff)
			{
				velocity.Y = direction.Y * (maxSpeed * ladderStuffDownModifier);
			}
			else
			{
				velocity.Y = direction.Y * (maxSpeed * ladderDownModifier);
			}

		}else if(direction.Y < 0)
		{
			if (stuff)
			{
				velocity.Y = direction.Y * (maxSpeed / 1.2f);
			}
			else
			{
				velocity.Y = direction.Y * (maxSpeed / 2f);
			}
		}
		else
		{
			velocity.Y = 0;
		}

		if (Input.IsActionJustPressed(INPUT_JUMP))
		{
			ladderClimb = false;
			gravityModifier = 1;
			if (stuff)
			{
				velocity.Y = JumpVelocity * pattyStuffJmpModif;
			}
			else
			{
				velocity.Y = JumpVelocity;
			}
			PlaySound(jumpSound);
			doubleJump = true;
		}


	}

	private void Animations()
	{
		if (!ladderClimb || isSliding)
		{
			animationPlayer.SpeedScale = 1;
		}

		if (GetNode<AudioStreamPlayer>("SlideAudioPlayer").Playing)
		{
			GetNode<AudioStreamPlayer>("SlideAudioPlayer").Stop();
		}

		if (!turnaround)
		{
			if (direction.X > 0)
			{
				sprite.FlipH = false;
			}
			else if (direction.X < 0)
			{
				sprite.FlipH = true;
			}
		}

		if(turnaround && animationPlayer.CurrentAnimation != "TurnAround")
		{
			PlayNewAnimation("TurnAround",false);
		}


		if (IsOnFloor())
		{
			if (direction.Y > 0 || Input.IsActionPressed(INPUT_JUMP) && !cancelSliding)
			{
				if (!sitting && !groundPoundEnd && !keepMomentum && velocity.Y == 0 && !onLadderEnd && !ladderClimbEnd && !turnaround)
				{
					if (onLadder)
					{
						PlaySound(ladderEndSound);
					}
					else
					{
						PlaySound(sittingSound);
					}
				}
				if (ladderClimbEnd)
				{
					PlaySound(ladderEndSound);
					ladderClimbEnd = false;
				}

				if (groundPoundEnemyHit && direction.X == 0 && !isSliding && !sitting)
				{
					PlayNewAnimation("GroundPoundEnd_EnemyHit",false);
				}

				if(velocity.Y == 0 && !onLadderEnd && !turnaround)
				{
					sitting = true;
				}

				if (direction.X == 0 && !isSliding && sitting && !groundPoundEnemyHit && !sittingAnim)
				{
					if (keepBackAnim)
					{
						if (stuff)
						{
							PlayNewAnimation("Slide_Flat_Back_Stop_Stuff",false);
						}
						else
						{
							PlayNewAnimation("Slide_Flat_Back_Stop",false);
						}
					}else if (slidingAnim)
					{
						if (stuff)
						{
							PlayNewAnimation("Slide_Flat_Stop_Stuff",false);
						}
						else
						{
							PlayNewAnimation("Slide_Flat_Stop",false);
						}
					}
					else if (groundPoundEnd)
					{
						if (groundPoundhigh)
						{
							if (stuff)
							{
								PlayNewAnimation("GroundPoundHighEnd_Stuff", false);
							}
							else
							{
								PlayNewAnimation("GroundPoundHighEnd", false);
							}
							groundPoundhigh = false;
						}
						else
						{
							if (stuff)
							{
								PlayNewAnimation("GroundPoundEnd_Stuff", false);
							}
							else
							{
								PlayNewAnimation("GroundPoundEnd", false);
							}
						}
					}
					else
					{
						if (stuff)
						{
							if (onLadder)
							{
								if(animationPlayer.CurrentAnimation != "Ladder_End_Stuff_Idle")
								{
									PlayNewAnimation("Ladder_End_Stuff", false);
								}
							}
							else
							{
								PlayNewAnimation("Sit_Stuff", false);
							}
						}
						else if (!stuff)
						{
							if(onLadder)
							{
								PlayNewAnimation("Ladder_End",false);
							}
							else
							{
								PlayNewAnimation("Sit",false);
							}
						}

						if (turnaround)
						{
							turnaround = false;
						}
					}
					if(!onLadder) sittingAnim = true;
				}
			}
			else
			{
				sitting = false;
				sittingAnim = false;
				slidingAnim = false;
				groundPoundEnemyHit = false;
				keepBackAnim = false;
			}



			if (!sitting)
			{
				if (direction.X != 0 && !turnaround && tapToRun <= 1)
				{
					if (stuff)
					{
						PlayNewAnimation("Walk_Stuff",true);
					}
					else
					{
						PlayNewAnimation("Walk",true);
					}
				}else if (direction.X != 0 && !turnaround && tapToRun == 2)
				{
					PlayNewAnimation("Run",true);
				}
				else if (direction.X == 0 && !turnaround && animationPlayer.CurrentAnimation != "pattycake_hide")
				{
					if (stuff)
					{
						PlayNewAnimation("Stuff_Idle",true);
					}
					else
					{
						if(animationPlayer.CurrentAnimation != "Pattycake_Landing")
						{
							PlayNewAnimation("Idle",true);
						}
					}
				}

				if (Input.IsActionJustPressed(INPUT_JUMP) && !sittingAnim)
				{
					if (stuff)
					{
						PlayNewAnimation("Jump_Stuff",false);
					}
					else
					{
						PlayNewAnimation("Jump",false);
					}
					if (turnaround)
					{
						turnaround = false;
					}
				}
			}
		}
		else
		{
			if (keepMomentum) //&& direction.Y > 0
			{
				if(!sprite.FlipH && velocity.X < 0 || sprite.FlipH && velocity.X > 0)
				{
					if (stuff)
					{
						if(velocity.Y < 0)
						{
							PlayNewAnimation("Slide_Flat_Back_Jump_Stuff",false);
						}
						else
						{
							PlayNewAnimation("Fall_Back_Stuff",false);
						}
					}
					else
					{
						if (velocity.Y < 0)
						{
							PlayNewAnimation("Slide_Flat_Back_Jump",false);
						}
						else
						{
							PlayNewAnimation("Fall_Back",false);
						}
					}
				}
				else
				{
					if (animationPlayer.CurrentAnimation != "Pattycake_Landing" && animationPlayer.CurrentAnimation != "Bounce")
					{
						if (stuff)
						{
							if (velocity.Y < 0)
							{
								PlayNewAnimation("Slide_Flat_Jump_Stuff",false);
							}
							else
							{
								PlayNewAnimation("Fall_Stuff",false);
							}
						}
						else
						{
							if (velocity.Y < 0)
							{
								PlayNewAnimation("Slide_Flat_Jump",false);
							}
							else
							{
								 PlayNewAnimation("Fall",false);
							}
						}
					}
					sittingAnim = false;
				}
			}
			else
			{
				if (ladderClimb)
				{
					if (velocity.Y < 0)
					{
						if (stuff)
						{
							PlayNewAnimation("Ladder_Up_Stuff",true);
						}
						else
						{
							PlayNewAnimation("Ladder_Up",true);
						}
					}
					else if (velocity.Y > 0 && animationPlayer.CurrentAnimation != "Ladder_Down")
					{
						if (stuff)
						{
							if(animationPlayer.CurrentAnimation != "Ladder_Down_Stuff")
							{
								PlayNewAnimation("Ladder_Down_Stuff_Start", true);
							}
						}
						else
						{
							PlayNewAnimation("Ladder_Down",true);
						}
					}
					else if(velocity.Y == 0)
					{
						if(animationPlayer.CurrentAnimation == "Ladder_Down_Stuff")
						{
							if(animationPlayer.CurrentAnimation != "Ladder_Down_Stuff_Idle")
							{
								PlayNewAnimation("Ladder_Down_Stuff_Stop", false);
							}
						}
						if (animationPlayer.CurrentAnimation != "Ladder_Down_Stuff_Idle" && animationPlayer.CurrentAnimation != "Ladder_Down_Stuff_Stop"&& animationPlayer.CurrentAnimation != "Ladder_Down_Stuff_Start")
						{
							animationPlayer.SpeedScale = 0;
						}
						
					}
				}
				else
				{
					if (Velocity.Y >= 0.1f)
					{
						if (animationPlayer.CurrentAnimation != "Pattycake_Landing")
						{
							if (stuff)
							{
								PlayNewAnimation("Fall_Stuff",false);
							}
							else
							{
								if (animationPlayer.CurrentAnimation != "Bounce") PlayNewAnimation("Fall",false);
							}
						}
					}
					else if (Velocity.Y <= 0.1f && !sittingAnim)
					{
						if (stuff)
						{
							PlayNewAnimation("Jump_Stuff",false);
						}
						else
						{
							PlayNewAnimation("Jump",false);
						}
					}
				}
			}
		}
	}

	private void PattyAnimation()
	{
		if (IsOnFloor())
		{
			if (direction.X > 0)
			{
				sprite.FlipH = false;
			}
			else if (direction.X < 0)
			{
				sprite.FlipH = true;
			}

			if (direction.X != 0)
			{
				PlayNewAnimation("PattyWalk",true);
			}
			else if (direction.X == 0)
			{
				PlayNewAnimation("PattyIdle",true);
			}
		}

	}

	public void PlayNewAnimation(string anim, bool loop)
	{
		if(currentAnim != anim)
		{
			shouldLoop = true;
		}

		if (shouldLoop)
		{
			animationPlayer.Play(anim);
		}

		shouldLoop = loop;
		currentAnim = anim;
	}

	public void PlaySound(AudioStream sound)
	{
		audioPlayer.Stream = sound;
		audioPlayer.Play();
	}

	public void isPlayerFalling()
	{
		if (velocity.Y > 0)
		{
			isFalling = true;
		}
		else
		{
			isFalling = false;
		}
	}

	#region Function Triggered Outside Script
	private void OnLadderEnter(Node2D body)
	{
		onLadder = true;

		ladderPosX =  (body.GetNode<TileMap>(".").LocalToMap(Position).X * body.GetNode<TileMap>(".").TileSet.TileSize.X) + 16;
	}

	private void OnLadderExit(Node2D body)
	{
		onLadder = false;
		ladderClimb = false;
		ladderClimbEnd = false;
		gravityModifier = 1;
	}

	private void GroundPound()
	{
		keepBackAnim = false;
		velocity.X = 0;
		velocity.Y = maxFallSpeed;
		Velocity = velocity;
		GetNode<CharacterBody2D>(".").CollisionLayer = 4;
		GetNode<CharacterBody2D>(".").CollisionMask = 4;
	}

	private void GroundPoundEnd()
	{
		groundPoundDistance = 0f;
		groundPoundDistanceStart = 0f;
		keepMomentum = false;
		groundPoundEnd = true;
		groundPound = false;
		groundPoundCancel = false;
		GetNode<CharacterBody2D>(".").CollisionLayer = 1;
		GetNode<CharacterBody2D>(".").CollisionMask = 1;
	}

	private void DustParticules()
	{
		if (groundPoundEnd)
		{
			return;
		}

		if (groundPound)
		{
			PackedScene dustParticules = ResourceLoader.Load<PackedScene>("res://Scenes/Particles/DustParticule.tscn");
			Node newDustParticules = (Node)dustParticules.Instantiate();
			GetTree().Root.GetChild(0).AddChild(newDustParticules);
		}
		else
		{
			PackedScene dustParticules = ResourceLoader.Load<PackedScene>("res://Scenes/Particles/DustParticuleLadder.tscn");
			Node newDustParticules = (Node)dustParticules.Instantiate();
			GetTree().Root.GetChild(0).AddChild(newDustParticules);
		}

		if (groundPoundHit)
		{
			groundPoundHit = false;
		}
		else
		{
			if (groundPound)
			{
				PlaySound(groundPoundEndSound);
			}
		}
	}

	public void Hit()
	{
		if (guarding)
		{
			GD.Print("GUARD!!");
		}
		else
		{
			GD.Print("HIT!!");
		}
	}

	public void EnemyJump()
	{
		if (Input.IsActionPressed("Jump"))
		{
			hasBounce = true;
            velocity.Y = enemyJumpHigh;
		}
		else
		{
			velocity.Y = enemyJumpLow;
		}
        bounce = true;
        PlayNewAnimation("Bounce", false);
        PlaySound(bounceSound);
        velocity.X = walkSpeed * direction.X;
		tapToRun = 0;
		Velocity = velocity;
		MoveAndSlide();
	}

	private void StopAttack()
	{
		currentAnim = "";
		PlayNewAnimation("Idle", true);
		GetNode<Area2D>("AttackHitbox").Monitoring = false;
		attack = false;
	}

	private void AttackHitbox(Node other)
	{
		other.Call("Hit",GetNode<Node>("."));
	}

	private void PickUpItems(Node other)
	{
		string itemName = other.Name;

		if (itemName.StartsWith("WeaponDrop"))
		{
			weaponToPickUp = other;
		}
	}

	private void OnWeaponExit(Node other)
	{
		string itemName = other.Name;

		if (itemName.StartsWith("WeaponDrop"))
		{
			weaponToPickUp = null;
		}
	}

	private void PickUpWeapon()
	{
		GD.Print($"You just picked up: {(string)weaponToPickUp.Get("weaponName")}");
		equippedWeapon = (string)weaponToPickUp.Get("weaponName");
		GetTree().CurrentScene.GetNode<Pause>("UI").Call("SetWeaponBox", equippedWeapon);
		weaponToPickUp.QueueFree();
		weaponToPickUp = null;
	}

	private void TurnPlayerAfterAnim()
	{
		if (sprite.FlipH)
		{
			sprite.FlipH = false;
		}
		else
		{
			sprite.FlipH = true;
		}
	}

	public void MeteorEffectLoop()
	{
		GetNode<AnimationPlayer>("MeteorEffectVFX/MeteorEffectAnim").Play("MeteorEffectLoop");
	}

	public void OncompanionEnter()
	{
		GetNode<CharacterBody2D>(".").CollisionLayer = 128;
		GetNode<CharacterBody2D>(".").CollisionMask = 128;
		GetNode<Area2D>("LadderCheck").Monitoring = false;
		GetNode<Area2D>("AttackHitbox").Monitoring = false;
		GetNode<Area2D>("DroppedItemDetect").Monitoring = false;
		GetNode<AnimationPlayer>("MeteorEffectVFX/MeteorEffectAnim").Play("None");
		GetNode<AudioStreamPlayer>("MeteorEffectVFX/MeteorEffectSound").Playing = false;
		groundPound = false;
	}

	public void OncompanionExit()
	{
		GetNode<CharacterBody2D>(".").CollisionLayer = 1;
		GetNode<CharacterBody2D>(".").CollisionMask = 1;
		GetNode<CollisionShape2D>("PlayerCollider").SetDeferred("Disable", false);
		GetNode<Area2D>("LadderCheck").Monitoring = true;
		GetNode<Area2D>("AttackHitbox").Monitoring = true;
		GetNode<Area2D>("DroppedItemDetect").Monitoring = true;
		velocity = Vector2.Zero;
		velocity.Y = -350;
		Velocity = velocity;
		isFalling = false;
		MoveAndSlide();
	}
	#endregion
}
