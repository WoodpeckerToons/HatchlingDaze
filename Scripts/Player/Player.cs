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
    private Vector2 velocity;
    [Export]private Vector2 direction;

    public const float Speed = 200f;
    [Export] private float speedModifier = 1f;

	public float gravity = ProjectSettings.GetSetting("physics/2d/default_gravity").AsSingle();
    [Export] public float gravityModifier = 1f;
    [Export] public float JumpVelocity = -350f;
    [Export] public float doubleJumpVelocity = -250f;

    private bool doubleJump;
    private bool onLadder;
    private bool isSliding;
    private bool ladderClimb;

    private AnimationPlayer animationPlayer;
    private Sprite2D sprite;
    private bool groundPoundHit;
    private bool groundPound;
    private bool groundPoundEnd;
    private float maxFallSpeed = 600;

    private float ladderPosX;

    public override void _Ready()
    {
        FloorSnapLength = 10.0f;
        FloorConstantSpeed = true;
        animationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
        sprite = GetNode<Sprite2D>("Sprite2D");
    }

    public override void _PhysicsProcess(double delta)
    {
        velocity = Velocity;
        DirectionInput(delta);



        if (isSliding)
        {
            Slinding(delta);
            return;
        }
        if (!groundPound)
        {
            Movement(delta);
            Animations();
            GroundPoundStart();
        }

        if (IsOnFloor() && groundPound)
        {
            animationPlayer.Play("GroundPoundEnd");
        }
        MoveAndSlide();
    }

    //Player on a slope if angle is not 0
    private float GetSlopeAngle()
    {
        float angle = GetFloorAngle();
        return angle;
    }

    //false is Right and true is left
    private float GetSlopeDirection()
    {
        Vector2 normal = GetFloorNormal();

        return normal.X;
    }

    private void GroundPoundStart()
    {
        if (Input.IsActionPressed(INPUT_DOWN) && !ladderClimb && !IsOnFloor())
        {
            groundPound = true;
            Velocity = Vector2.Zero;
            animationPlayer.Play("GroundPound");
        }
    }

    private void Slinding(double delta)
    {
        if (GetSlopeDirection() > 0)
        {
            sprite.FlipH = false;
        }
        else if (GetSlopeDirection() < 0)
        {
            sprite.FlipH = true;
        }

        animationPlayer.Play("Fall");


        velocity.X = Mathf.MoveToward(velocity.X,250 * GetSlopeDirection(),3);
        velocity.Y += 50;
        Velocity = velocity;
        MoveAndSlide();
        if (!Input.IsActionPressed(INPUT_DOWN) && isSliding)
        {
            isSliding = false;
        }
    }

    private void DirectionInput(double delta)
    {
        Vector2 input = Input.GetVector(INPUT_LEFT, INPUT_RIGHT, INPUT_UP, INPUT_DOWN);
        direction.Y = input.Y;
        if (isSliding) return;

        float stopSpeedModifier = 4f;
        if (input.X > 0)
        {
            direction.X = Mathf.MoveToward(direction.X, 1, (float)delta * stopSpeedModifier);
        }
        else if (input.X < 0)
        {
            direction.X = Mathf.MoveToward(direction.X, -1, (float)delta * stopSpeedModifier);
        }
        else
        {
            direction.X = Mathf.MoveToward(direction.X, 0, (float)delta * 10);
        }
    }

    private void Movement(double delta)
    {
        if (!IsOnFloor())
        {
            velocity.Y += gravity * gravityModifier * (float)delta;
        }

        if(Input.IsActionPressed(INPUT_DOWN) && !isSliding && GetSlopeAngle() != 0 && !onLadder)
        {
            direction.X = 0;
            velocity.X = 0;
            Velocity = velocity;
            isSliding = true;
            return;
        }

        Jump();

        if (direction != Vector2.Zero)
        {
            velocity.X = direction.X * Speed * speedModifier;
        }
        else
        {
            velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
        }

        LadderMovment();

        Velocity = velocity;
    }

    private void Jump()
    {
        if (IsOnFloor())
        {
            doubleJump = true;
        }

        if (Input.IsActionJustPressed(INPUT_JUMP))
        {
            if (IsOnFloor())
            {
              velocity.Y = JumpVelocity;
            }
            if (!IsOnFloor() && doubleJump)
            {
                velocity.Y = doubleJumpVelocity;
                doubleJump = false;
            }
        }
    }

    private void LadderMovment()
    {
        if (!onLadder || groundPound)
        {
            return;
        }

        if(direction.Y != 0)
        {
            ladderClimb = true;
            Position = new Vector2(ladderPosX, Position.Y);
        }

        if (!ladderClimb)
        {
            return;
        }

        gravityModifier = 0f;

        if(direction.Y != 0)
        {
            velocity.Y = direction.Y * Speed * speedModifier;
        }
        else if (Input.IsActionJustPressed(INPUT_JUMP))
        {
            ladderClimb = false;
            gravityModifier = 1;
            velocity.Y = JumpVelocity;
        }
        else
        {
            velocity.Y = 0;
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
            if(direction.X != 0)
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
        else
        {
            if (Velocity.Y >=0.1f)
            {
                animationPlayer.Play("Fall");
            }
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
        gravityModifier = 1;
    }

    private void GroundPound()
    {
        velocity.X = 0;
        velocity.Y = maxFallSpeed;
        Velocity = velocity;
        GetNode<CharacterBody2D>(".").CollisionLayer = 4;
        GetNode<CharacterBody2D>(".").CollisionMask = 4;
    }

    private void GroundPoundEnd()
    {
        if (!Input.IsActionPressed(INPUT_DOWN))
        {
            groundPound = false;
            speedModifier = 1;
        }
        GetNode<CharacterBody2D>(".").CollisionLayer = 1;
        GetNode<CharacterBody2D>(".").CollisionMask = 1;
    }

    private void DustParticules()
    {
        PackedScene dustParticules = ResourceLoader.Load<PackedScene>("res://Scene/DustParticule.tscn");
        Node newDustParticules = (Node)dustParticules.Instantiate();
        AddChild(newDustParticules);
        if (groundPoundHit)
        {
            groundPoundHit = false;
        }
        else
        {
           //PlaySound(groundPoundEndSound);
        }
    }
    #endregion
}
