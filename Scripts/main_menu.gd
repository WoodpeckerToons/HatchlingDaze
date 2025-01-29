extends Node

@export var level_manager_script : level_manager

#Diffirent UI to switch from
@export var main_menu : Node
@export var level_select : Node

func _on_level_select_button_button_down():
	main_menu.visible = false
	level_select.visible = true


func _on_level_button_down(level_path):
	level_select.visible = false
	level_manager_script.change_level(load(level_path))
