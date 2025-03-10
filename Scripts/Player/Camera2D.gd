extends Camera2D
class_name Player_Camera

@onready var Player:PlayerScript = get_parent();
@onready var level_node : Node = get_tree().current_scene.get_node("Level")
# Used for horizontal extend
var movement_timer:float = 0;
var movement_extend:bool = false
# Some values you can mess around with
@export var movement_ground_lerp:float = 5.0
@export var movement_air_lerp:float = 5.0
@export var movement_vertical_offset:float = -32
@export var movement_horizontal_timer_multiplier:float = 1.0
@export var movement_horizontal_move_multiplier:float = 2.0
# Path-following
var Track:Path2D

func _ready():
	pass
	#set_camera_bound()

func _physics_process(delta:float)->void:
	if(is_zero_approx(Player.velocity.x)):
		movement_timer = move_toward(movement_timer,0,delta * movement_horizontal_timer_multiplier)
		if(movement_timer <= 0): movement_extend = false;
	else:
		movement_timer = move_toward(movement_timer,1,delta * movement_horizontal_timer_multiplier)
		if(movement_timer >= 1): movement_extend = true;
	# Horizontal Extend Movement
	if(movement_extend && !is_zero_approx(Player.velocity.x)):
		drag_horizontal_offset = move_toward(drag_horizontal_offset,sign(Player.velocity.x),delta*movement_horizontal_move_multiplier)
	if(!movement_extend):
		drag_horizontal_offset = move_toward(drag_horizontal_offset,0.0,delta * movement_horizontal_move_multiplier)
	if(Track == null || !is_instance_valid(Track)):
		# Vertical Drag movement
		if(Player.is_on_floor()):
			position.y = lerpf(position.y,movement_vertical_offset,min(delta * movement_ground_lerp,1.0))
		else:
			var screen_res = get_viewport_rect().size
			position.y -= Player.get_position_delta().y
			position.y = lerpf(position.y,movement_vertical_offset,min(delta * movement_air_lerp,1.0))
			position.y = clamp(position.y,-(screen_res.y * 0.5 * drag_top_margin),screen_res.y * 0.5 * drag_bottom_margin)
	else: # Simple path-following behavior.
		global_position.y = Track.curve.get_closest_point(global_position + Vector2(lerp(-drag_left_margin * get_viewport_rect().size.x,drag_right_margin * get_viewport_rect().size.x,(drag_horizontal_offset+1)/2.0),0)).y

func set_camera_bound():
	# ChrisFurry: Using a control note for camera bounds? ohhh delightfully devilish chris
	# Note to other programmers: get_tree().current_scene instead of get_parent()
	# We're using a ReferenceRect because there's nothing quite like it in the Node2D section.
	#var boundRect = get_tree().current_scene.get_node("CameraBounds")
	#Phino: Change it a bit due to trying out a new game scene set up
	var boundRect = level_node.get_child(0).get_node("CameraBounds")
	if(boundRect is ReferenceRect):
		limit_left = boundRect.global_position.x
		limit_top = boundRect.global_position.y
		limit_right = boundRect.global_position.x + boundRect.size.x
		limit_bottom = boundRect.global_position.y + boundRect.size.y
		return
	# If not found, then reset to the defaults
	limit_left = -10000000
	limit_top = -10000000
	limit_right = 10000000
	limit_bottom = 10000000
