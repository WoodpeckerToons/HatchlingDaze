extends PlayerState

func _physics_process(_delta:float)->void:
	Player.visible = false
	Player.get_node("Camera2D").enabled = false
	Player.DebugLabel.visible = false
	Player.Sound.stop()
	Player.DustEmitter.emitting = false
	Player.Animator.anim.speed_scale = 1
	Player.set_collision_mask_value(4,false)
	Player.set_collision_mask_value(1,true)
	Player.groundpound_time = 0
	Player.groundpound_end_time = 0
	if(Player.velocity != Vector2.ZERO):
		Player.velocity = Vector2.ZERO
		Player.move_and_slide()
	if(Player.SpringBoard.visible):
		Player.SpringBoard.call("force_dispawn")
