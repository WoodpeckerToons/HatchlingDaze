extends Sprite2D

@onready var anim := get_node("AnimationPlayer") as AnimationPlayer
var current_anim = ""

func play_new_animation(animation: String):
	if animation != current_anim:
		current_anim = animation
		anim.play(animation)

func play_new_animation_backwards(animation: String):
	if animation != current_anim:
		current_anim = animation
		anim.play_backwards(animation)
		
func reset_current_anim():
	current_anim = ""
	
func get_current_anim(current_animation: String):
	return anim.current_animation
