extends Node
class_name level_manager

@export var player : CharacterBody2D
@export var main_menu : Main_Menu
var cameraScript : Player_Camera


func _ready():
	cameraScript = player.get_node("Camera2D")

func change_level(scene):
	main_menu.in_level = true
	for c in get_children():
		remove_child(c)
		c.queue_free()
	var new_level = scene.instantiate()
	add_child(new_level)
	cameraScript.set_camera_bound()
	player.call("start_level")
	
	
func to_main_menu():
	for c in get_children():
		remove_child(c)
		c.queue_free()
	player.call("leave_level")
	main_menu._on_main_menu_button_down()
	main_menu.in_level = false
