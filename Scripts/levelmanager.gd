extends Node
class_name level_manager

@export var player : CharacterBody2D
@export var levels : Array[PackedScene]


func change_level(scene):
	for c in get_children():
		remove_child(c)
		c.queue_free()
	var new_level = scene.instantiate()
	add_child(new_level)
