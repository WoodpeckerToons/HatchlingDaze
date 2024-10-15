extends Sprite2D

@onready var anim := get_node("AnimationPlayer") as AnimationPlayer
var current_anim = ""

func play_new_animation(animation):
	if animation != current_anim:
		print(anim.current_animation)
		current_anim = animation
		anim.play(animation)

func play_new_animation_backwards(animation):
	if animation != current_anim:
		current_anim = animation
		anim.play_backwards(animation)
