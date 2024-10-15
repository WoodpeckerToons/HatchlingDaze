extends CanvasLayer

var debug_open = false

@onready var LineEditRegEx = RegEx.new()
var old_text1 = ""
var old_text2 = ""
var old_text3 = ""
var old_text4 = ""
var old_text5 = ""
var old_text6 = ""
var old_text7 = ""
var old_text8 = ""
var old_text9 = ""
var old_text10 = ""
var old_text11 = ""
var old_text12 = ""
var old_text13 = ""

func _ready():
	LineEditRegEx.compile("^[0-9.-]*$")
	old_text1 = str(get_parent().WALK_SPEED)
	old_text2 = str(get_parent().RUN_SPEED)
	old_text3 = str(get_parent().FRICTION)
	old_text4 = str(get_parent().JUMP_VELOCITY)
	old_text5 = str(get_parent().DOUBLE_JUMP_VELOCITY)
	old_text6 = str(get_parent().MAX_FALL_SPEED)
	old_text7 = str(get_parent().gravity)
	old_text8 = str(get_parent().gravity_fall_modifier)
	old_text9 = str(get_parent().coyote_time)
	old_text10 = str(get_parent().slide_speed)
	old_text11 = str(get_parent().LADDER_UP_SPEED)
	old_text12 = str(get_parent().LADDER_DOWN_SPEED)
	old_text13 = str(get_parent().AIR_FRICTION)
	get_node("WALK_SPEED/WALK_SPEED_TextEdit").text = old_text1
	get_node("RUN_SPEED/RUN_SPEED_TextEdit").text = old_text2
	get_node("FRICTION/FRICTION_TextEdit").text = old_text3
	get_node("JUMP_VELOCITY/JUMP_VELOCITY_TextEdit").text = old_text4
	get_node("DOUBLE_JUMP_VELOCITY/DOUBLE_JUMP_VELOCITY_TextEdit").text = old_text5
	get_node("MAX_FALL_SPEED/MAX_FALL_SPEED_TextEdit").text = old_text6
	get_node("gravity/gravity_TextEdit").text = old_text7
	get_node("gravity_fall_modifier/gravity_fall_modifier_TextEdit").text = old_text8
	get_node("coyote_time/coyote_time_TextEdit").text = old_text9
	get_node("slide_speed/slide_speed_TextEdit").text = old_text10
	get_node("LADDER_UP_SPEED/LADDER_UP_SPEED_TextEdit").text = old_text11
	get_node("LADDER_DOWN_SPEED/LADDER_DOWN_SPEED_TextEdit").text = old_text12
	get_node("AIR_FRICTION/AIR_FRICTION_TextEdit").text = old_text13

func _physics_process(_delta):
	if Input.is_action_just_pressed("debug1"):
		debug_open = !debug_open
	
	visible = debug_open
	
	
	if Input.is_action_just_pressed("lose_focus_debug_text_edit") and debug_open:
		get_node("WALK_SPEED/WALK_SPEED_TextEdit").release_focus()
		get_node("RUN_SPEED/RUN_SPEED_TextEdit").release_focus()
		get_node("FRICTION/FRICTION_TextEdit").release_focus()
		get_node("JUMP_VELOCITY/JUMP_VELOCITY_TextEdit").release_focus()
		get_node("DOUBLE_JUMP_VELOCITY/DOUBLE_JUMP_VELOCITY_TextEdit").release_focus()
		get_node("MAX_FALL_SPEED/MAX_FALL_SPEED_TextEdit").release_focus()
		get_node("gravity/gravity_TextEdit").release_focus()
		get_node("gravity_fall_modifier/gravity_fall_modifier_TextEdit").release_focus()
		get_node("coyote_time/coyote_time_TextEdit").release_focus()
		get_node("slide_speed/slide_speed_TextEdit").release_focus()
		get_node("LADDER_UP_SPEED/LADDER_UP_SPEED_TextEdit").release_focus()
		get_node("LADDER_DOWN_SPEED/LADDER_DOWN_SPEED_TextEdit").release_focus()
		get_node("AIR_FRICTION/AIR_FRICTION_TextEdit").release_focus()

func _on_walk_speed_text_edit_text_changed(new_text):
	if LineEditRegEx.search(new_text):
		old_text1 = str(new_text)
		get_parent().WALK_SPEED = old_text1.to_float()
	else:
		get_node("WALK_SPEED/WALK_SPEED_TextEdit").text = old_text1
		get_node("WALK_SPEED/WALK_SPEED_TextEdit").set_caret_column(get_node("WALK_SPEED/WALK_SPEED_TextEdit").text.length())


func _on_run_speed_text_edit_text_changed(new_text):
	if LineEditRegEx.search(new_text):
		old_text2 = str(new_text)
		get_parent().RUN_SPEED = old_text2.to_float()
	else:
		get_node("RUN_SPEED/RUN_SPEED_TextEdit").text = old_text2
		get_node("RUN_SPEED/RUN_SPEED_TextEdit").set_caret_column(get_node("RUN_SPEED/RUN_SPEED_TextEdit").text.length())


func _on_friction_text_edit_text_changed(new_text):
	if LineEditRegEx.search(new_text):
		old_text3 = str(new_text)
		get_parent().FRICTION = old_text3.to_float()
	else:
		get_node("FRICTION/FRICTION_TextEdit").text = old_text3
		get_node("FRICTION/FRICTION_TextEdit").set_caret_column(get_node("FRICTION/FRICTION_TextEdit").text.length())


func _on_jump_velocity_text_edit_text_changed(new_text):
	if LineEditRegEx.search(new_text):
		old_text4 = str(new_text)
		get_parent().JUMP_VELOCITY = old_text4.to_float()
	else:
		get_node("JUMP_VELOCITY/JUMP_VELOCITY_TextEdit").text = old_text4
		get_node("JUMP_VELOCITY/JUMP_VELOCITY_TextEdit").set_caret_column(get_node("JUMP_VELOCITY/JUMP_VELOCITY_TextEdit").text.length())


func _on_double_jump_velocity_text_edit_text_changed(new_text):
	if LineEditRegEx.search(new_text):
		old_text5 = str(new_text)
		get_parent().DOUBLE_JUMP_VELOCITY = old_text5.to_float()
	else:
		get_node("DOUBLE_JUMP_VELOCITY/DOUBLE_JUMP_VELOCITY_TextEdit").text = old_text5
		get_node("DOUBLE_JUMP_VELOCITY/DOUBLE_JUMP_VELOCITY_TextEdit").set_caret_column(get_node("DOUBLE_JUMP_VELOCITY/DOUBLE_JUMP_VELOCITY_TextEdit").text.length())


func _on_max_fall_speed_text_edit_text_changed(new_text):
	if LineEditRegEx.search(new_text):
		old_text6 = str(new_text)
		get_parent().MAX_FALL_SPEED = old_text6.to_float()
	else:
		get_node("MAX_FALL_SPEED/MAX_FALL_SPEED_TextEdit").text = old_text6
		get_node("MAX_FALL_SPEED/MAX_FALL_SPEED_TextEdit").set_caret_column(get_node("MAX_FALL_SPEED/MAX_FALL_SPEED_TextEdit").text.length())


func _on_gravity_text_edit_text_changed(new_text):
	if LineEditRegEx.search(new_text):
		old_text7 = str(new_text)
		get_parent().gravity = old_text7.to_float()
	else:
		get_node("gravity/gravity_TextEdit").text = old_text7
		get_node("gravity/gravity_TextEdit").set_caret_column(get_node("gravity/gravity_TextEdit").text.length())


func _on_gravity_fall_modifier_text_edit_text_changed(new_text):
	if LineEditRegEx.search(new_text):
		old_text8 = str(new_text)
		get_parent().gravity_fall_modifier = old_text8.to_float()
	else:
		get_node("gravity_fall_modifier/gravity_fall_modifier_TextEdit").text = old_text8
		get_node("gravity_fall_modifier/gravity_fall_modifier_TextEdit").set_caret_column(get_node("gravity_fall_modifier/gravity_fall_modifier_TextEdit").text.length())


func _on_coyote_time_text_edit_text_changed(new_text):
	if LineEditRegEx.search(new_text):
		old_text9 = str(new_text)
		get_parent().coyote_time = old_text9.to_float()
	else:
		get_node("coyote_time/coyote_time_TextEdit").text = old_text9
		get_node("coyote_time/coyote_time_TextEdit").set_caret_column(get_node("coyote_time/coyote_time_TextEdit").text.length())


func _on_slide_speed_text_edit_text_changed(new_text):
	if LineEditRegEx.search(new_text):
		old_text10 = str(new_text)
		get_parent().slide_speed = old_text10.to_float()
	else:
		get_node("slide_speed/slide_speed_TextEdit").text = old_text10
		get_node("slide_speed/slide_speed_TextEdit").set_caret_column(get_node("slide_speed/slide_speed_TextEdit").text.length())


func _on_ladder_up_speed_text_edit_text_changed(new_text):
	if LineEditRegEx.search(new_text):
		old_text11 = str(new_text)
		get_parent().LADDER_UP_SPEED = old_text11.to_float()
	else:
		get_node("LADDER_UP_SPEED/LADDER_UP_SPEED_TextEdit").text = old_text11
		get_node("LADDER_UP_SPEED/LADDER_UP_SPEED_TextEdit").set_caret_column(get_node("LADDER_UP_SPEED/LADDER_UP_SPEED_TextEdit").text.length())


func _on_ladder_down_speed_text_edit_text_changed(new_text):
	if LineEditRegEx.search(new_text):
		old_text12 = str(new_text)
		get_parent().LADDER_DOWN_SPEED = old_text12.to_float()
	else:
		get_node("LADDER_DOWN_SPEED/LADDER_DOWN_SPEED_TextEdit").text = old_text12
		get_node("LADDER_DOWN_SPEED/LADDER_DOWN_SPEED_TextEdit").set_caret_column(get_node("LADDER_DOWN_SPEED/LADDER_DOWN_SPEED_TextEdit").text.length())


func _on_air_friction_text_edit_text_changed(new_text):
	if LineEditRegEx.search(new_text):
		old_text13 = str(new_text)
		get_parent().AIR_FRICTION = old_text13.to_float()
	else:
		get_node("AIR_FRICTION/AIR_FRICTION_TextEdit").text = old_text13
		get_node("AIR_FRICTION/AIR_FRICTION_TextEdit").set_caret_column(get_node("AIR_FRICTION/AIR_FRICTION_TextEdit").text.length())
