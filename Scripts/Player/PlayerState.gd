class_name PlayerState; extends Node

var Player:PlayerScript

func _init(plr:PlayerScript = null)->void:
	if(plr != null):
		Player = plr
## Called when this state becomes the current state.
func _enter(_previous_state:PlayerState): pass
## Called when this state becomes the previous state.
func _exit(_new_state:PlayerState): pass
