extends PlayerState

func _physics_process(delta:float)->void:
	#FUNCTION
	Player.movement()
	Player.player_jump(delta)
	Player.laugh = false
	#STATE CHANGE
	if(Input.is_action_just_pressed("down")):
		if(Player.ladder_end):
			Player.ladder_top = true
			Player.state = "LadderEnd"
		else:
			if(Player.get_floor_normal().x == 0):
				Player.Animator.play_new_animation("Sit")
				Player.state = "Sit"
				Player.play_sound(Player.sittingSound,false)
			else:
				Player.Collision_Walk.disabled = true
				Player.state = "Sliding"
	if(!Player.is_on_floor() and Player.current_coyote_time <=0):
		Player.state = "Air"
	if(Input.is_action_pressed("up") and Player.can_use_ladder):
		Player.state = "Ladder"
	if(Input.is_action_just_pressed("PattyHold")):
		if Player.SpringBoard.visible:
			return
		Player.Animator.play_new_animation("Pattycake")
		Player.state = "PattyHold"
