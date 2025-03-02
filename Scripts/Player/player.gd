extends CharacterBody2D
class_name PlayerScript
#Variable for the diffiremt player states and current state
enum states {NONE,GROUND,AIR,BOUNCE_ATTACK,GROUNDPOUND,SLIDING,SIT,LADDER,LADDER_END,PATTY_HOLD}
@export var current_state = states.AIR
@onready var level_node : Node = get_tree().current_scene.get_node("Level")
var back: bool
var on_springboard: bool
var stuff: bool
var ride: bool
var spawn_pattycake: bool

#Basic Movment and Jump variables
var current_speed: float = 300.0
var running: bool
var double_tap_timer: bool
var last_diredction: float
@export var WALK_SPEED: float = 300.0
@export var RUN_SPEED: float = 450.0
@export var LADDER_UP_SPEED: float = -100.0
@export var LADDER_DOWN_SPEED: float = 300.0
@export var FRICTION: float = 7
@export var AIR_FRICTION: float = 12
@export var JUMP_VELOCITY: float = -400.0
@export var DOUBLE_JUMP_VELOCITY: float = -300.0
@export var GROUND_POUND_CANCEL_VELOCITY: float = -200.0
@export var SPRINGBOARD_JUMP_VELOCITY: float = -700
@export var MAX_FALL_SPEED: float = 350
@export var gravity: float = 750
@export var gravity_fall_modifier: float = 1.5
@export var coyote_time: float = 0.08
@export var slide_speed: float = 750
@export var slide_friction_Air: float = 3
@export var slide_friction_Floor: float = 9
@export var slide_airmovment_speed: float = 5
var current_max_velocity
var current_coyote_time: float = 0.0
var short_jump: bool
var double_jump: bool
var ground_pound_cancel: bool
var springJump: bool
var laugh: bool
var bounce_attack: bool

#Ladder related variables
var can_use_ladder: bool
var ladder_top: bool
var ladder_end: bool
var ladder_pos_correction: float
var ladder_pos_correction_y: float

#GroundPound related variables
var groundpound_time = 0.0
var groundpound_end_time = 0.0

#Sounds
@export var jumpSound: AudioStream;
@export var springJumpSound: AudioStream;
@export var doubleJumpSound: AudioStream;
@export var groundPoundStart: AudioStream;
@export var groundPoundFall: AudioStream;
@export var groundPoundEndSound: AudioStream;
@export var sittingSound: AudioStream;
@export var snickerSound: AudioStream;
@export var guardingSound: AudioStream;
@export var ladderEndSound: AudioStream;
@export var startRunSound: AudioStream;
@export var meteorSound: AudioStream;
@export var bounceSound: AudioStream;

func start_level():
	position = level_node.get_child(0).get_node("Start_Point").position
	visible = true
	get_node("Camera2D").enabled = true;
	%DebugLabel.visible = true
	current_state = states.GROUND
	
func leave_level():
	visible = false
	get_node("Camera2D").enabled = false;
	%DebugLabel.visible = false
	current_state = states.NONE


func _physics_process(delta):
	if current_state != states.SLIDING:
		%SlideAudioPlayer.stop()
		
	if Input.is_action_just_pressed("PattyHold"):
		if %PattyCakeSpringBoard.visible:
			if %PattyCakeSpringBoard.playerOnHead:
				return
			%PattyCakeSpringBoard.dispawm_pattycake()
		
	match current_state:
		states.NONE:
			visible = false
			get_node("Camera2D").enabled = false
			%DebugLabel.visible = false
			%PlayerAudioPlayer.stop()
			%SlideDustParticles.emitting = false
			%Trixie.anim.speed_scale = 1
			set_collision_mask_value(4,false)
			set_collision_mask_value(1,true)
			groundpound_time = 0
			groundpound_end_time = 0
			if velocity != Vector2.ZERO:
				velocity = Vector2.ZERO
				move_and_slide()
			if %PattyCakeSpringBoard.visible:
				%PattyCakeSpringBoard.call("force_dispawn")
			pass
		states.GROUND:
			#FUNCTION
			movement()
			player_jump(delta)
			laugh = false
			#STATE CHANGE
			if Input.is_action_just_pressed("down"):
				if ladder_end:
					ladder_top = true
					current_state = states.LADDER_END
				else:
					if get_floor_normal().x == 0:
						%Trixie.play_new_animation("Sit")
						current_state = states.SIT
						play_sound(sittingSound,false)
					else:
						%WalkCollision.disabled = true
						current_state = states.SLIDING
			if !is_on_floor() and current_coyote_time <=0:
				current_state = states.AIR
			if Input.is_action_pressed("up") and can_use_ladder:
				current_state = states.LADDER
			if Input.is_action_just_pressed("PattyHold"):
				if %PattyCakeSpringBoard.visible:
					return
				%Trixie.play_new_animation("Pattycake")
				current_state = states.PATTY_HOLD
		states.AIR:
			#FUNCTION
			movement()
			player_gravity(delta)
			player_jump(delta)
			#ANIMATION
			if velocity.y < 0:
				%Trixie.play_new_animation("Jump")
			else:
				if double_jump and !Input.is_action_pressed("jump") and %Trixie.current_anim != "Bounce Attack" and !bounce_attack:
					%Trixie.play_new_animation("Fall")
				elif !double_jump or Input.is_action_pressed("jump") or bounce_attack:
					%Trixie.play_new_animation("Bounce Attack")
			#STATE CHANGE
			if can_use_ladder and Input.is_action_pressed("up"):
				current_state = states.LADDER
				bounce_attack = false
			if Input.is_action_just_pressed("down"):
				set_collision_mask_value(4,true)
				set_collision_mask_value(1,false)
				current_state = states.GROUNDPOUND
				bounce_attack = false
				%WalkCollision.disabled = true
			if is_on_floor():
				if Input.is_action_pressed("jump"):
					current_state = states.SIT
				else:
					current_state = states.GROUND
					bounce_attack = false
		states.LADDER:
			#NEEDS TO BE CHECKED BEFORE FUNCTION
			if Input.is_action_pressed("up") and ladder_end:
				ladder_top = false
				%Trixie.anim.speed_scale = 1
				current_state = states.LADDER_END
				return
			#FUNCTION
			ladder_climbing();
			#STATE CHANGE
			if Input.is_action_pressed("up") and ladder_end:
				ladder_top = false
				current_state = states.LADDER_END
			if  Input.is_action_just_released("down") and is_on_floor():
				%PlayerAudioPlayer.stream = null
				%Trixie.anim.speed_scale = 1
				current_state = states.GROUND
			if Input.is_action_just_pressed("jump") and !is_on_floor():
				%Trixie.anim.speed_scale = 1
				current_state = states.AIR
			if !is_on_floor() and !can_use_ladder:
				%Trixie.anim.speed_scale = 1
				current_state = states.AIR
		states.LADDER_END:
			if ladder_top:
				ladder_enter()
			else:
				ladder_exit()
		states.SLIDING:
			%WalkCollision.disabled = true
			sliding(delta)
			player_jump(delta)
			player_gravity(delta)
			#STATE CHANGE
			if Input.is_action_just_pressed("up") and is_on_floor():
				%WalkCollision.disabled = false
				%SlideDustParticles.emitting = false
				current_state=states.GROUND
			if abs(velocity.x) <0.1 and get_floor_normal().x == 0 && is_on_floor() && !Input.is_action_pressed("down"):
				%WalkCollision.disabled = false
				%SlideDustParticles.emitting = false
				current_state=states.GROUND
			if Input.is_action_just_pressed("down") and !is_on_floor():
				%SlideDustParticles.emitting = false
				current_state = states.GROUNDPOUND
				%WalkCollision.disabled = true
		states.GROUNDPOUND:
			groundpound(delta)
		states.SIT:
			#Function
			sitting()
			if Input.is_action_just_pressed("jump") and is_on_floor():
				velocity.y = JUMP_VELOCITY
				%Trixie.play_new_animation("Sit Idle")
				play_sound(jumpSound,false)
			player_gravity(delta)
			#STATE CHANGE
			if get_floor_normal().x != 0:
				current_state = states.SLIDING
			if !Input.is_action_pressed("down") and !Input.is_action_pressed("jump"):
				%WalkCollision.disabled = false
				%PlayerAudioPlayer.stream = null
				current_state = states.GROUND
		states.PATTY_HOLD:
			#FUNCTION
			velocity = Vector2.ZERO
			if Input.is_action_just_pressed("PattyHold"):
				%Trixie.reset_current_anim()
				%Trixie.play_new_animation_backwards("Pattycake")
				back = true
			#if Input.is_action_just_pressed("down"):
				#%Trixie.play_new_animation("Fox Stuffing")
			if Input.is_action_just_pressed("up"):
				spawn_pattycake = true
				%Trixie.play_new_animation("Springboard")
			#STATE CHANGE
			if !%Trixie.get_node("AnimationPlayer").is_playing():
				if back:
					current_state = states.GROUND
					back = false
				if stuff:
					pass
				if spawn_pattycake:
					%PattyCakeSpringBoard.spawn_pattycake()
					current_state = states.GROUND
					spawn_pattycake = false
	#Debug Stuff TO DELETE LATER!!!!!!!!!
	%DebugLabel.text = "Movement speed = " +str(velocity.x).pad_decimals(2) + "\n" + "Direction:" +str(Input.get_axis("walk_left", "walk_right")) + "\n" + "Floor Normal X = " + str(get_floor_normal().x).pad_decimals(2) + "\n" + "Flip = " + str(%Trixie.flip_h) + "\n"  + "Gravity = " + str(velocity.y).pad_decimals(3) + "\n" + "current_coyote_time: " + str(current_coyote_time).pad_decimals(3) + "\n" + "double_jump = " + str(double_jump) + "\n" + "Current State = " + states.keys()[current_state] + "\n" + "Current Anim = " + %Trixie.current_anim + "\n" + "Tap Timer = " + str(double_tap_timer) + "\n" + "Running = " + str(running) + "\n" + "AnimPlaying = " + str(%Trixie.get_node("AnimationPlayer").is_playing())

func player_gravity(delta):
	if not is_on_floor() and velocity.y <= MAX_FALL_SPEED:
		if velocity.y > 0 or short_jump:
			velocity.y += (gravity * gravity_fall_modifier) * delta
		else:
			velocity.y += gravity * delta

func player_jump(delta):
	if is_on_floor():
		double_jump = true
		ground_pound_cancel = true
		current_coyote_time = coyote_time
		short_jump = false
	if !is_on_floor() && current_coyote_time > 0:
		current_coyote_time -= delta
	
	if Input.is_action_just_pressed("jump") and current_coyote_time > 0:
		velocity.y = JUMP_VELOCITY
		play_sound(jumpSound,false)
		current_coyote_time = -1
		return
	if Input.is_action_just_released("jump") and velocity.y < 0:
		short_jump = true
	if  Input.is_action_just_pressed("jump") and current_coyote_time <=0 and double_jump && !is_on_floor():
		velocity.y = DOUBLE_JUMP_VELOCITY
		play_sound(doubleJumpSound,false)
		double_jump = false

func movement():
	var direction = Input.get_axis("walk_left", "walk_right")
	var turing_speed = 150
	if direction:
		#Movement Part
		if is_on_floor():
			if velocity.x < -turing_speed && direction > 0:
				%Trixie.play_new_animation("Turn")
				velocity.x = -turing_speed
				double_tap_timer = false
			if velocity.x > turing_speed && direction < 0:
				%Trixie.play_new_animation("Turn")
				velocity.x = turing_speed
				double_tap_timer = false
			
			if double_tap_timer:
				if last_diredction > 0 and Input.is_action_just_pressed("walk_right"):
					if !running:
						play_sound(startRunSound,false)
					running = true
				elif  last_diredction < 0 and Input.is_action_just_pressed("walk_left"):
					if !running:
						play_sound(startRunSound,false)
					running = true
			
			
			if Input.is_action_just_pressed("walk_left") or Input.is_action_just_pressed("walk_right"):
				if !double_tap_timer:
					%DoubleTapTimer.start()
				double_tap_timer = true
				if direction != 0:
					last_diredction = direction
			
			if running:
				velocity.x =  move_toward(velocity.x, RUN_SPEED * direction, FRICTION)
			else:
				velocity.x =  move_toward(velocity.x, WALK_SPEED * direction, FRICTION)
		else:
			if running:
				velocity.x =  move_toward(velocity.x, RUN_SPEED * direction, AIR_FRICTION)
			else:
				velocity.x =  move_toward(velocity.x, WALK_SPEED * direction, AIR_FRICTION)
			
			if direction < 0 && current_state != states.SLIDING:
				%Trixie.flip_h = true
			elif direction > 0 && current_state != states.SLIDING:
				%Trixie.flip_h = false
		#Animation Part
		if velocity.x > 0 && direction > 0 && is_on_floor():
			if running:
				if %Trixie.get_node("AnimationPlayer").current_animation != "Turn":
					%Trixie.play_new_animation("Run")
			else:
				if %Trixie.get_node("AnimationPlayer").current_animation != "Turn":
					%Trixie.play_new_animation("Walk")
			if %Trixie.get_node("AnimationPlayer").current_animation != "Turn":
				%Trixie.flip_h = false
		if velocity.x < 0 && direction < 0 && is_on_floor():
			if running:
				if %Trixie.get_node("AnimationPlayer").current_animation != "Turn":
					%Trixie.play_new_animation("Run")
			else:
				if %Trixie.get_node("AnimationPlayer").current_animation != "Turn":
					%Trixie.play_new_animation("Walk")
			if %Trixie.get_node("AnimationPlayer").current_animation != "Turn":
				%Trixie.flip_h = true
	elif direction == 0:
		if is_on_floor():
			velocity.x = move_toward(velocity.x, 0, FRICTION * 3.5)
			if on_springboard:
				%Trixie.play_new_animation("Springboard Land")
			else:
				%Trixie.play_new_animation("Idle")
		else:
			velocity.x = move_toward(velocity.x, 0, AIR_FRICTION)
	if velocity.x == 0:
		running = false
	move_and_slide()

func groundpound(delta):
	var groundpound_hang = 0.6
	var groundpound_end = 0.5
	if !is_on_floor():
		if groundpound_time < groundpound_hang:
			if %Trixie.current_anim != "Ground Pound":
				play_sound(groundPoundStart,false)
			%Trixie.play_new_animation("Ground Pound")
			velocity = Vector2.ZERO
			groundpound_time += delta
			if Input.is_action_just_pressed("jump") and ground_pound_cancel:
				groundpound_time = 0
				set_collision_mask_value(4,false)
				set_collision_mask_value(1,true)
				current_state = states.AIR
				velocity.y = GROUND_POUND_CANCEL_VELOCITY
				play_sound(doubleJumpSound,false)
				ground_pound_cancel = false
		else:
			%Trixie.play_new_animation("Ground Pound Fall")
			play_sound(groundPoundFall,true)
			velocity.y = MAX_FALL_SPEED * 1.5
			if Input.is_action_just_pressed("jump") and ground_pound_cancel:
				groundpound_time = 0
				set_collision_mask_value(4,false)
				set_collision_mask_value(1,true)
				current_state = states.AIR
				velocity.y = GROUND_POUND_CANCEL_VELOCITY
				play_sound(doubleJumpSound,false)
				ground_pound_cancel = false
	else:
		if get_floor_normal().x != 0:
			velocity.x = slide_speed/2 * get_floor_normal().x
			%PlayerAudioPlayer.stop()
			current_state = states.SLIDING
			groundpound_time = 0
			return
		if %Trixie.get_node("AnimationPlayer").current_animation != "Land" and %Trixie.current_anim != "Giggle" and %Trixie.get_node("AnimationPlayer").is_playing():
			dust_particle_spawn(false)
		double_jump = true
		ground_pound_cancel = true
		if  %Trixie.current_anim != "Giggle":
			%Trixie.play_new_animation("Land")
		if springJump and %Trixie.current_anim == "Land" and !%Trixie.get_node("AnimationPlayer").is_playing() and !laugh:
			play_sound(snickerSound,true)
			%Trixie.play_new_animation("Giggle")
			laugh = true;
		
		if groundpound_end_time < groundpound_end:
			velocity = Vector2.ZERO
			play_sound(groundPoundEndSound,true)
			groundpound_end_time += delta
		else:
			if !Input.is_action_pressed("down"):
				groundpound_end_time = 0
				groundpound_time = 0
				%WalkCollision.disabled = false
				%PlayerAudioPlayer.stream = null
				if springJump:
					play_sound(springJumpSound,true)
					set_collision_mask_value(4,false)
					set_collision_mask_value(1,true)
					current_state = states.AIR
					velocity.y = SPRINGBOARD_JUMP_VELOCITY
					springJump = false
				else:
					set_collision_mask_value(4,false)
					set_collision_mask_value(1,true)
					current_state = states.GROUND
	move_and_slide()

func sitting():
	if %Trixie.get_node("AnimationPlayer").current_animation != "Sit":
		%Trixie.play_new_animation("Sit Idle")
	velocity.x = move_toward(velocity.x, 0, FRICTION * 2)
	move_and_slide()

func sliding(delta):
	var direction = Input.get_axis("walk_left", "walk_right")
	if is_on_floor():
		if velocity.x != 0:
			%SlideDustParticles.emitting = true
		else:
			%SlideDustParticles.emitting = false
		if !%SlideAudioPlayer.playing:
			%SlideAudioPlayer.play()
		if abs(velocity.x) <= 301:
			AudioServer.set_bus_volume_db(AudioServer.get_bus_index("Slide sfx"),linear_to_db(abs(velocity.x)/300))
		else:
			AudioServer.set_bus_volume_db(AudioServer.get_bus_index("Slide sfx"),linear_to_db(1))
		current_max_velocity = velocity.x
	else:
		%SlideAudioPlayer.stop()
		%SlideDustParticles.emitting = false
		if direction !=0:
			velocity.x = move_toward(velocity.x, abs(current_max_velocity) * direction, slide_airmovment_speed)
	if get_floor_normal().x != 0 and abs(velocity.x) < 800:
		velocity.x += (slide_speed * get_floor_normal().x) * delta
	else:
		if is_on_floor():
			velocity.x = move_toward(velocity.x, 0, slide_friction_Floor)
		else :
			velocity.x = move_toward(velocity.x, 0, slide_friction_Air)
	move_and_slide()
	sliding_anim()

func sliding_anim():
	if is_on_floor():
		if %Trixie.flip_h:
			if get_floor_normal().x < 0:
				if velocity.x < 0:
					if abs(get_floor_normal().x) <=0.5:
						%Trixie.play_new_animation("Normal Slide Down")
						%SlideDustParticles.position = Vector2(18,-10)
					elif abs(get_floor_normal().x) > 0.5:
						%Trixie.play_new_animation("Steep Slide Down")
						%SlideDustParticles.position = Vector2(14,-14)
				elif  velocity.x > 0:
					if abs(get_floor_normal().x) <=0.5:
						%Trixie.play_new_animation("BW Normal Slide Up")
						%SlideDustParticles.position = Vector2(18,-10)
					elif abs(get_floor_normal().x) > 0.5:
						%Trixie.play_new_animation("BW Steep Slide Up")
						%SlideDustParticles.position = Vector2(14,-14)
			elif  get_floor_normal().x > 0:
				if velocity.x < 0:
					if abs(get_floor_normal().x) <=0.5:
						%Trixie.play_new_animation("Normal Slide Up")
						%SlideDustParticles.position = Vector2(2,-2)
					elif abs(get_floor_normal().x) > 0.5:
						%Trixie.play_new_animation("Steep Slide Up")
						%SlideDustParticles.position = Vector2(3,-2)
				elif  velocity.x > 0:
					if abs(get_floor_normal().x) <=0.5:
						%Trixie.play_new_animation("BW Normal Slide Down")
						%SlideDustParticles.position = Vector2(-18,-10)
					elif abs(get_floor_normal().x) > 0.5:
						%Trixie.play_new_animation("BW Steep Slide Down")
						%SlideDustParticles.position = Vector2(-14,-14)
			else:
				if velocity.x >= 0:
					%Trixie.play_new_animation("BW Flat Slide")
					%SlideDustParticles.position = Vector2(-10,0)
				elif velocity.x <= 0:
					%Trixie.play_new_animation("Flat Slide")
					%SlideDustParticles.position = Vector2(10,0)
		else:
			if get_floor_normal().x > 0:
				if velocity.x > 0:
					if abs(get_floor_normal().x) <=0.5:
						%Trixie.play_new_animation("Normal Slide Down")
						%SlideDustParticles.position = Vector2(-18,-10)
					elif abs(get_floor_normal().x) > 0.5:
						%Trixie.play_new_animation("Steep Slide Down")
						%SlideDustParticles.position = Vector2(-14,-14)
				elif  velocity.x < 0:
					if abs(get_floor_normal().x) <=0.5:
						%Trixie.play_new_animation("BW Normal Slide Up")
						%SlideDustParticles.position = Vector2(-18,-10)
					elif abs(get_floor_normal().x) > 0.5:
						%Trixie.play_new_animation("BW Steep Slide Up")
						%SlideDustParticles.position = Vector2(-14,-14)
			elif  get_floor_normal().x < 0:
				if velocity.x > 0:
					if abs(get_floor_normal().x) <=0.5:
						%Trixie.play_new_animation("Normal Slide Up")
						%SlideDustParticles.position = Vector2(2,-2)
					elif abs(get_floor_normal().x) > 0.5:
						%Trixie.play_new_animation("Steep Slide Up")
						%SlideDustParticles.position = Vector2(3,-2)
				elif  velocity.x < 0:
					if abs(get_floor_normal().x) <=0.5:
						%Trixie.play_new_animation("BW Normal Slide Down")
						%SlideDustParticles.position = Vector2(18,-10)
					elif abs(get_floor_normal().x) > 0.5:
						%Trixie.play_new_animation("BW Steep Slide Down")
						%SlideDustParticles.position = Vector2(14,-14)
			else:
				if velocity.x >= 0:
					%Trixie.play_new_animation("Flat Slide")
					%SlideDustParticles.position = Vector2(-10,0)
				elif velocity.x <= 0:
					%Trixie.play_new_animation("BW Flat Slide")
					%SlideDustParticles.position = Vector2(10,0)
	else:
		if %Trixie.flip_h:
			if velocity.x < 0:
				if velocity.y <= 0:
					%Trixie.play_new_animation("FW Jump")#FW
				else:
					%Trixie.play_new_animation("FW Fall")#FW
			elif velocity.x > 0:
				if velocity.y <= 0:
					%Trixie.play_new_animation("BW Jump")
				else:
					%Trixie.play_new_animation("BW Fall")
		else:
			if velocity.x < 0:
				if velocity.y <= 0:
					%Trixie.play_new_animation("BW Jump")
				else:
					%Trixie.play_new_animation("BW Fall")
			elif velocity.x > 0:
				if velocity.y <= 0:
					%Trixie.play_new_animation("FW Jump")#FW
				else:
					%Trixie.play_new_animation("FW Fall")#FW

func ladder_climbing():
	set_collision_mask_value(4,false)
	set_collision_mask_value(1,true)
	velocity.x = 0
	position.x = ladder_pos_correction
	double_jump = true
	ground_pound_cancel = true
	if Input.is_action_pressed("up"):
		velocity.y = LADDER_UP_SPEED
		%Trixie.anim.speed_scale = 1
		%Trixie.play_new_animation("Ladder Up")
	elif Input.is_action_pressed("down"):
		%Trixie.anim.speed_scale = 1
		ladder_end = false
		if !is_on_floor():
			velocity.y = LADDER_DOWN_SPEED
			%Trixie.play_new_animation("Ladder Down")
		elif is_on_floor() and !ladder_end:
			if %Trixie.get_node("AnimationPlayer").current_animation != "Ladder Floor" and %Trixie.get_node("AnimationPlayer").is_playing():
				dust_particle_spawn(true)
				play_sound(ladderEndSound,true)
			%Trixie.play_new_animation("Ladder Floor")
	elif !is_on_floor() and !Input.is_action_pressed("up") and !Input.is_action_pressed("down"):
		%Trixie.anim.speed_scale = 0
		velocity.y= 0
	if Input.is_action_just_pressed("jump"):
		play_sound(jumpSound,false)
		velocity.y = JUMP_VELOCITY
	move_and_slide()

func ladder_exit():
	%Trixie.play_new_animation("Ladder Top")
	can_use_ladder = false
	velocity.y = 0
	if %Trixie.anim.current_animation != "Ladder Top":
		position.y = ladder_pos_correction_y - 16
		current_state = states.GROUND
		ladder_top = true

func ladder_enter():
	position.y = ladder_pos_correction_y + 9
	position.x = ladder_pos_correction
	%Trixie.play_new_animation_backwards("Ladder Top")
	can_use_ladder = true
	velocity.y = 0
	if %Trixie.anim.current_animation != "Ladder Top":
		current_state = states.LADDER
		ladder_top = false

func play_sound(sound: AudioStream, noloop: bool):
	if noloop and %PlayerAudioPlayer.stream == sound:
		return
	%PlayerAudioPlayer.stream = sound
	%PlayerAudioPlayer.play()
	pass

func dust_particle_spawn(ladder:bool):
	if ladder:
		var dust_particle: PackedScene = ResourceLoader.load("res://Scene/Player/Particles/DustParticuleLadder.tscn")
		var new_dust_particle = dust_particle.instantiate()
		get_parent().add_child(new_dust_particle)
	else:
		var dust_particle: PackedScene = ResourceLoader.load("res://Scene/Player/Particles/DustParticule.tscn")
		var new_dust_particle = dust_particle.instantiate()
		get_parent().add_child(new_dust_particle)

#SIGNALS
func _on_ladder_body_entered(body):
	if(body.name == "LevelTiles"):
		ladder_pos_correction = (body.local_to_map(position).x * body.tile_set.tile_size.x) + 16
		can_use_ladder = true

func _on_ladder_body_exited(_body):
	can_use_ladder = false

func _on_ladder_area_entered(area):
	ladder_end = true
	ladder_pos_correction_y = area.get_parent().position.y
	ladder_pos_correction = area.get_parent().position.x

func _on_ladder_area_exited(_area):
	if current_state != states.LADDER_END:
		ladder_end = false

func _on_double_tap_timer_timeout():
	double_tap_timer = false
