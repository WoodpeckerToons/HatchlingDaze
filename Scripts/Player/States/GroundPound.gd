extends PlayerState

# Ported over from the player's function so we'll see if i did this right ~ChrisFurry

func _physics_process(delta:float)->void:
	var groundpound_hang = 0.6
	var groundpound_end = 0.5
	if !Player.is_on_floor():
		if Player.groundpound_time < groundpound_hang:
			Player.set_collision_mask_value(4,true)
			Player.set_collision_mask_value(1,false)
			if Player.Animator.current_anim != "Ground Pound":
				Player.play_sound(Player.groundPoundStart,false)
			Player.Animator.play_new_animation("Ground Pound")
			Player.velocity = Vector2.ZERO
			Player.groundpound_time += delta
			if Input.is_action_just_pressed("jump") and Player.ground_pound_cancel:
				Player.groundpound_time = 0
				Player.set_collision_mask_value(4,false)
				Player.set_collision_mask_value(1,true)
				Player.state = "Air"
				Player.velocity.y = Player.GROUND_POUND_CANCEL_VELOCITY
				Player.play_sound(Player.doubleJumpSound,false)
				Player.ground_pound_cancel = false
		else:
			Player.Animator.play_new_animation("Ground Pound Fall")
			Player.play_sound(Player.groundPoundFall,true)
			Player.velocity.y = Player.MAX_FALL_SPEED * 1.5
			if Input.is_action_just_pressed("jump") and Player.ground_pound_cancel:
				Player.groundpound_time = 0
				Player.set_collision_mask_value(4,false)
				Player.set_collision_mask_value(1,true)
				Player.state = "Air"
				Player.velocity.y = Player.GROUND_POUND_CANCEL_VELOCITY
				Player.play_sound(Player.doubleJumpSound,false)
				Player.ground_pound_cancel = false
	else:
		if abs(Player.get_floor_normal().x) >= 0.1:
			Player.velocity.x = Player.slide_speed/2 * Player.get_floor_normal().x
			Player.Sound.stop()
			Player.state = "Sliding"
			Player.groundpound_time = 0
			return
		if Player.Animator.get_node("AnimationPlayer").current_animation != "Land" and Player.Animator.current_anim != "Giggle" and Player.Animator.get_node("AnimationPlayer").is_playing():
			Player.dust_particle_spawn(false)
		Player.double_jump = true
		Player.ground_pound_cancel = true
		if  Player.Animator.current_anim != "Giggle":
			Player.Animator.play_new_animation("Land")
		if Player.springJump and Player.Animator.current_anim == "Land" and !Player.Animator.get_node("AnimationPlayer").is_playing() and !Player.laugh:
			Player.play_sound(Player.snickerSound,true)
			Player.Animator.play_new_animation("Giggle")
			Player.laugh = true;
		elif Player.laugh_no_jump and Player.Animator.current_anim == "Land" and !Player.Animator.get_node("AnimationPlayer").is_playing() and !Player.laugh:
			Player.play_sound(Player.snickerSound,true)
			Player.Animator.play_new_animation("Giggle")
			Player.laugh = true;
		
		if Player.groundpound_end_time < groundpound_end:
			Player.velocity = Vector2.ZERO
			Player.play_sound(Player.groundPoundEndSound,true)
			Player.groundpound_end_time += delta
		else:
			if !Input.is_action_pressed("down"):
				Player.groundpound_end_time = 0
				Player.groundpound_time = 0
				Player.Collision_Walk.disabled = false
				Player.Sound.stream = null
				Player.laugh_no_jump = false
				if Player.springJump:
					Player.play_sound(Player.springJumpSound,true)
					Player.set_collision_mask_value(4,false)
					Player.set_collision_mask_value(1,true)
					Player.state = "Air"
					Player.velocity.y = Player.SPRINGBOARD_JUMP_VELOCITY
					Player.springJump = false
				else:
					Player.set_collision_mask_value(4,false)
					Player.set_collision_mask_value(1,true)
					Player.state = "Ground"
	Player.move_and_slide()
