using Godot;
using System;
using static Godot.Image;

public partial class Player : CharacterBody2D
{
	private const string INPUT_LEFT = "Left";
	private const string INPUT_RIGHT = "Right";
	private const string INPUT_UP = "Up";
	private const string INPUT_DOWN = "Down";
	private const string INPUT_JUMP = "Jump";
	private const string INPUT_GUARD = "Guard";
	private const string INPUT_ATTACK = "Attack";
    [Export]private Vector2 velocity;
	[Export]private Vector2 direction;

	public float maxSpeed = 250f;
	[Export] private float speedSlopeModifier = 20f;

	public float gravity = ProjectSettings.GetSetting("physics/2d/default_gravity").AsSingle();
	[Export] public float gravityModifier = 1f;
	[Export] public float JumpVelocity = -350f;
	[Export] public float doubleJumpVelocity = -250f;

    AudioStreamPlayer audioPlayer;

    [Export] AudioStream jumpSound;
    [Export] AudioStream doubleJumpSound;
    [Export] AudioStream groundPoundEndSound;
    [Export] AudioStream sittingSound;
    [Export] AudioStream snickerSound;

    private bool doubleJump;
	private bool onLadder;
	private bool ladderClimb;
	[Export]private bool isSliding;
	[Export]private bool slideAfterJump;


	[Export]private bool keepMomentum;

	private AnimationPlayer animationPlayer;
	private Sprite2D sprite;

	private bool groundPoundHit;
	private bool groundPound;
	private bool groundPoundEnd;
	private bool groundPoundEnemyHit;
	private bool groundPoundCancel;


	private float maxFallSpeed = 600;

	private float ladderPosX;
    private bool canGroundPound;
    [Export]private bool sitting;
	private bool isRolling;
    private bool guarding;
    private bool attack;
    private bool keepBackAnim;
    private float guardingTime;
    private float guardingCooldown;

	public override void _Ready()
	{
		FloorSnapLength = 10.0f;
		guardingTime = 3;
		FloorConstantSpeed = true;
		canGroundPound = true;
		animationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
        audioPlayer = GetNode<AudioStreamPlayer>("AudioStreamPlayer");
        sprite = GetNode<Sprite2D>("Sprite2D");
	}

	public override void _PhysicsProcess(double delta)
	{

		if (Input.IsActionJustPressed(INPUT_ATTACK) && !attack && IsOnFloor() && !isSliding && !ladderClimb && !sitting)
		{
			attack = true;
		}

		if (attack)
		{
			Attack();
			return;
		}

		velocity = Velocity;
		DirectionInput();

		if (isSliding)
		{
            if (!GetNode<AudioStreamPlayer>("SlideAudioPlayer").Playing)
            {
				GetNode<AudioStreamPlayer>("SlideAudioPlayer").Play();
            }

			if(MathF.Abs(velocity.X)  <= 301)
			{
                AudioServer.SetBusVolumeDb(AudioServer.GetBusIndex("Slide sfx"), Mathf.LinearToDb(MathF.Abs(velocity.X) / 300));
            }
        }
		else
		{
            if (GetNode<AudioStreamPlayer>("SlideAudioPlayer").Playing)
            {
                GetNode<AudioStreamPlayer>("SlideAudioPlayer").Stop();
            }
        }


		if(guardingCooldown > 0)
		{
			guardingCooldown -= (float)delta;
        }
		else
		{
			if(guardingCooldown != 0)
			{
                guardingTime = 3;
            }
			guardingCooldown = 0;
        }

		if (guarding)
		{
            Guarding(delta);
        }

		if (Input.IsActionPressed(INPUT_GUARD) && guardingCooldown == 0 && IsOnFloor() && !groundPound && !keepMomentum)
		{
			guarding = true;
			isSliding = false;
		}
		else if(!Input.IsActionPressed(INPUT_GUARD) && !isRolling)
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

        GetNode<GpuParticles2D>("SlideDustParticles").Emitting = isSliding;

        if (guarding) return;

		if(sitting && velocity.X != 0 && direction.X == 0 && IsOnFloor())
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

		if (IsOnFloor() && Input.IsActionPressed(INPUT_DOWN) && !isSliding && !keepMomentum && GetSlopeAngle() != 0 && !onLadder)
		{
			direction.X = 0;
			velocity.X = 0;
			Velocity = velocity;
			isSliding = true;
			return;
		}

		if(velocity.Y > 0 && Input.IsActionPressed(INPUT_JUMP))
		{
			slideAfterJump = true;
		}
		else if(!Input.IsActionPressed(INPUT_JUMP))
		{
            slideAfterJump = false;
        }

        if (IsOnFloor() && !isSliding && slideAfterJump)
        {
            isSliding = true;
			slideAfterJump = false;
        }

        if (isSliding)
		{
			Slinding(delta);
			return;
		}
		else if(!keepMomentum && !groundPound)
		{
			GetNode<CollisionShape2D>("PlayerCollider").Scale = new Vector2(1.5f, 1f);
		}
		if (!groundPound)
		{
			Movement(delta);
			Animations();
			GroundPoundStart();
		}

		if (groundPoundEnd && direction.Y <= 0)
		{
			groundPoundEnd = false;
		}

		if (keepMomentum && direction.Y <= 0)
		{
			canGroundPound = true;
		}

		if (IsOnFloor() && groundPound)
		{
			if(GetSlopeAngle() != 0)
			{
				isSliding = true;
				return;
			}
            animationPlayer.Play("GroundPoundEnd");

		}

        MoveAndSlide();
	}

	private void Attack()
	{
		if (sprite.FlipH)
		{
			GetNode<Area2D>("AttackHitbox").Position = new Vector2(-20, GetNode<Area2D>("AttackHitbox").Position.Y);
		}
		else
		{
            GetNode<Area2D>("AttackHitbox").Position = new Vector2(20, GetNode<Area2D>("AttackHitbox").Position.Y);
        }

		GetNode<Area2D>("AttackHitbox").Monitoring = true;

        animationPlayer.Play("Attack");
		velocity.X = 0;
        Velocity = velocity;
        MoveAndSlide();
    }

	private void Guarding(double delta)
	{
		if(guardingTime > 0 || isRolling)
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
                animationPlayer.Play("Guard");
                if (Input.IsActionJustPressed(INPUT_LEFT))
                {
                    if (sprite.FlipH)
                    {
                        sprite.FlipH = false;
                    }
                    isRolling = true;
                    velocity.X = -450;
                    animationPlayer.Play("Roll");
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
                    animationPlayer.Play("Roll");
					//guardingTime -= 1.5f;
                }
            }

        }
		else if(guardingTime <= 0 && !isRolling)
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

	private void GroundPoundStart()
	{
		if (Input.IsActionJustPressed(INPUT_DOWN) && !ladderClimb && !IsOnFloor() && canGroundPound) // && velocity.Y > 0
		{
			groundPound = true;
			sitting = false;
            GetNode<CollisionShape2D>("PlayerCollider").Scale = new Vector2(1f, 1f);
			Velocity = Vector2.Zero;
			animationPlayer.Play("GroundPound");
		}
	}

	private void Slinding(double delta)
	{

		if (Input.IsActionJustPressed(INPUT_JUMP) && isSliding)
		{
			Jump();
			MoveAndSlide();
			isSliding = false;
			PlaySound(jumpSound);
			keepMomentum = true;
		}

		if (groundPound || groundPoundEnd)
		{
			groundPound = false;
			groundPoundEnd = false;
			GetNode<CharacterBody2D>(".").CollisionLayer = 1;
			GetNode<CharacterBody2D>(".").CollisionMask = 1;
			animationPlayer.Play("Fall");
			velocity.X = 400 * GetSlopeDirection();
		}

		canGroundPound = false;

		GetNode<CollisionShape2D>("PlayerCollider").Scale = new Vector2(0.3f, 1f);

		//GD.Print($"SlopeDirection: {GetSlopeDirection()} SpriteFlip: {sprite.FlipH} Velocity: {velocity.X}");

		if (IsOnFloor())
		{
            velocity.X = Mathf.MoveToward(velocity.X, 700 * GetSlopeDirection(), 3 * (1 + GetSlopeAngle()));
        }
		else
		{
            velocity.X = Velocity.X;
        }

        //velocity.Y += 50;
        if (!IsOnFloor())
        {
            velocity.Y += gravity * gravityModifier * (float)delta;
        }

        Velocity = velocity;
		MoveAndSlide();

		if (IsOnFloor())
		{
			if (GetSlopeDirection() > 0 && !sprite.FlipH && velocity.X > 0 || GetSlopeDirection() < 0 && sprite.FlipH && velocity.X < 0)
			{
				if (GetSlopeAngle() < 0.6 && GetSlopeAngle() != 0)
				{
					animationPlayer.Play("Slope_Low");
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
					animationPlayer.Play("Slope_High");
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
					animationPlayer.Play("Slope_Low");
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
					animationPlayer.Play("Slope_High");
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
						animationPlayer.Play("Slope_Back_Low");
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
						animationPlayer.Play("Slope_Back_High");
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
						animationPlayer.Play("Slope_Low_Up");
						GetNode<GpuParticles2D>("SlideDustParticles").Position = new Vector2(0, 23);
					}
					else if (GetSlopeAngle() == 0)
					{
						if (sprite.FlipH)
						{
                            if (velocity.X < 0)
                            {
                                animationPlayer.Play("Slide_Flat");
                                keepBackAnim = false;
                            }
                            else if (velocity.X > 0)
                            {
                                animationPlayer.Play("Slide_Flat_Back");
								keepBackAnim = true;
                            }
                            GetNode<GpuParticles2D>("SlideDustParticles").Position = new Vector2(10, 23);
						}
						else
						{
                            if (velocity.X > 0)
                            {
                                animationPlayer.Play("Slide_Flat");
                                keepBackAnim = false;
                            }
                            else if (velocity.X < 0)
                            {
                                animationPlayer.Play("Slide_Flat_Back");
								keepBackAnim = true;
                            }
                            GetNode<GpuParticles2D>("SlideDustParticles").Position = new Vector2(-10, 23);
						}
					}
					else if (GetSlopeAngle() > 0.6)
					{
						animationPlayer.Play("Slope_High_Up");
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
			if ((Input.IsActionPressed(INPUT_UP) || Velocity.X == 0 && GetSlopeAngle() == 0))
			{
				if(Velocity.X == 0)
				{
					sitting = true;
				}
				isSliding = false;
				PlaySound(null);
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
            }else if (velocity.X == 0)
			{
				direction.X = input.X * 0.5f;
            }
			return;
		}


        direction.X = input.X;

	}

	private void Movement(double delta)
	{
		if((Input.IsActionPressed(INPUT_JUMP) || Input.IsActionPressed(INPUT_DOWN)) && keepMomentum && IsOnFloor())
		{
			isSliding = true;
		}

		if (!IsOnFloor())
		{
			velocity.Y += gravity * gravityModifier * (float)delta;
		}

		Jump();

		if (direction.X != 0)
		{
			if (direction.X > 0 && velocity.X < maxSpeed)
			{
				if(velocity.X < -75 && IsOnFloor())
				{
					velocity.X = -74;
				}
				velocity.X += 10f;
			}
			else if (direction.X < 0 && velocity.X > -maxSpeed)
			{
				if (velocity.X > 75 && IsOnFloor())
				{
					velocity.X = 74;
				}
				velocity.X -= 10f;
			}

			//velocity.X = direction.X * Speed;
		}else if (direction.X == 0 && !keepMomentum)
		{
			if (sitting)
			{
				velocity.X = Mathf.MoveToward(Velocity.X, 0, (float)delta * (500));
			}
			else
			{
				velocity.X = Mathf.MoveToward(Velocity.X, 0, (float)delta * (1500 * 1 + Velocity.X));
			}
		}

		if(GetSlopeAngle() > 0.7f && direction.X == 0)
		{
			velocity.X += speedSlopeModifier * GetSlopeDirection();
		}

		LadderMovment();

		Velocity = velocity;
	}

	private void Jump()
	{
		if (IsOnFloor())
		{
			doubleJump = true;
			if (keepMomentum && velocity.Y <=0)
			{
				keepMomentum = false;
			}
		}

		if (Input.IsActionJustPressed(INPUT_JUMP))
		{
			if (IsOnFloor())
			{
			  velocity.Y = JumpVelocity;
              PlaySound(jumpSound);
            }
			if (!IsOnFloor() && doubleJump)
			{
                PlaySound(doubleJumpSound);

                velocity.Y = doubleJumpVelocity;
				doubleJump = false;
			}
		}
	}

	private void LadderMovment()
	{
		if (!onLadder || groundPound || keepMomentum || isSliding || sitting)
		{
			return;
		}

		if(direction.Y != 0)
		{
			if(direction.Y > 0 && IsOnFloor())
			{
				return;
			}
			ladderClimb = true;
			Position = new Vector2(ladderPosX, Position.Y);
		}

		if (!ladderClimb)
		{
			return;
		}

		direction.X = 0;
		velocity.X = 0;
		gravityModifier = 0f;

		if (IsOnFloor())
		{
			ladderClimb = false;
			gravityModifier = 1f;
		}

		if (direction.Y > 0)
		{
			velocity.Y = direction.Y * maxSpeed;
		}else if(direction.Y < 0)
		{
			velocity.Y = direction.Y * (maxSpeed / 2);
		}
		else
		{
			velocity.Y = 0;
		}

		if (Input.IsActionJustPressed(INPUT_JUMP))
		{
			ladderClimb = false;
			gravityModifier = 1;
			velocity.Y = JumpVelocity;
		}


	}

	private void Animations()
	{

		if (direction.X > 0)
		{
			sprite.FlipH = false;
		}
		else if (direction.X < 0)
		{
			sprite.FlipH = true;
		}


		if (IsOnFloor())
		{
			if (!sitting)
			{
                if (direction.X != 0)
                {
                    animationPlayer.Play("Run");
                }
                else
                {
                    animationPlayer.Play("Idle");
                }

                if (Input.IsActionJustPressed(INPUT_JUMP))
                {
                    animationPlayer.Play("Jump");
                }
            }

			if (direction.Y > 0)
			{
				if (!sitting && !groundPoundEnd && !keepMomentum)
				{
                    PlaySound(sittingSound);
                }

				if(direction.X == 0 && !isSliding && !sitting)
				{
					if (keepBackAnim)
					{
                        animationPlayer.Play("Slide_Flat_Back_Stop");
                    }
					else if (groundPoundEnemyHit)
					{
                        animationPlayer.Play("GroundPoundEnd_EnemyHit");
                    }
					else
					{
                        animationPlayer.Play("Slide_Flat");
                    }
                }
                sitting = true;
            }
			else
			{
				sitting = false;
                groundPoundEnemyHit = false;
				keepBackAnim = false;
			}
		}
		else
		{
			if (keepMomentum && direction.Y > 0)
			{
				animationPlayer.Play("Fall");
			}else if (sitting)
			{
				animationPlayer.Play("Fall");
			}
			else
			{
				if (Velocity.Y >= 0.1f)
				{
					animationPlayer.Play("Fall");
				}
				else if (Velocity.Y <= 0.1f)
				{
					animationPlayer.Play("Jump");
				}
			}
		}
	}

    public void PlaySound(AudioStream sound)
    {
        audioPlayer.Stream = sound;
        audioPlayer.Play();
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
		keepMomentum = false;
		groundPoundEnd = true;
        groundPound = false;
        GetNode<CharacterBody2D>(".").CollisionLayer = 1;
		GetNode<CharacterBody2D>(".").CollisionMask = 1;
	}

	private void DustParticules()
	{
		if (groundPoundEnd)
		{
            return;
        }

		PackedScene dustParticules = ResourceLoader.Load<PackedScene>("res://Scenes/Particles/DustParticule.tscn");
		Node newDustParticules = (Node)dustParticules.Instantiate();
		GetTree().Root.GetChild(0).AddChild(newDustParticules);

		if (groundPoundHit)
		{
			groundPoundHit = false;
		}
		else
		{
		   PlaySound(groundPoundEndSound);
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

    public void JumpSlideBoost(float jumpBoost)
    {
        if (IsOnFloor() && isSliding)
        {
            velocity.Y = jumpBoost;
            PlaySound(jumpSound);
            Velocity = velocity;
            MoveAndSlide();
            isSliding = false;
            keepMomentum = true;
        }
    }

    public void EnemyJump()
    {
        if (Input.IsActionPressed("Jump"))
        {
            velocity.Y = -350;
        }
        else
        {
            velocity.Y = -270;
        }

        Velocity = velocity;
        MoveAndSlide();
    }

	private void StopAttack()
	{
		attack = false;
        GetNode<Area2D>("AttackHitbox").Monitoring = false;
    }

	private void AttackHitbox(Node other)
	{
		other.Call("Hit",GetNode<Node>("."));
	}
    #endregion
}
