extends Node
class_name level_manager

@export var player : CharacterBody2D
var cameraScript : Player_Camera


func _ready():
	cameraScript = player.get_node("Camera2D")

func change_level(scene):
	for c in get_children():
		remove_child(c)
		c.queue_free()
	var new_level = scene.instantiate()
	add_child(new_level)
	cameraScript.set_camera_bound()
	player.call("start_level")
