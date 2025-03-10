class_name Main_Menu; extends CanvasLayer

@export var level_manager_script : level_manager

#Diffirent UI to switch from
@export var main_menu : Node
@export var level_select : Node
@export var pause_canvas : Node
var in_level : bool

func _process(_delta):
	if Input.is_action_just_pressed("pause") and in_level:
		pause_canvas.visible = !pause_canvas.visible
		
	get_tree().paused = pause_canvas.visible
		

func _on_level_select_button_button_down():
	main_menu.visible = false
	level_select.visible = true

func _on_main_menu_button_down():
	pause_canvas.visible = false
	main_menu.visible = true
	level_select.visible = false

func _on_level_button_down(level_path):
	level_select.visible = false
	level_manager_script.change_level(load(level_path))
