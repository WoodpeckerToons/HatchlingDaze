extends PlayerState

func _physics_process(delta:float)->void:
	#FUNCTION
	Player.movement()
	Player.player_gravity(delta)
	Player.player_jump(delta)
	#ANIMATION
	if(Player.velocity.y < 0):
		if Player.bounce_attack:
			Player.Animator.play_new_animation("Bounce")
		else:
			Player.Animator.play_new_animation("Jump")
	else:
		if(Player.double_jump and !Input.is_action_pressed("jump") and Player.Animator.current_anim != "Bounce Attack" and !Player.bounce_attack):
			Player.Animator.play_new_animation("Fall")
		elif(!Player.double_jump or Input.is_action_pressed("jump") or Player.bounce_attack):
			pass
			#Player.Animator.play_new_animation("Bounce Attack")
	#STATE CHANGE
	if(Player.can_use_ladder and Input.is_action_pressed("up")):
		Player.state = "Ladder"
		Player.bounce_attack = false
	if(Input.is_action_just_pressed("down")):
		Player.set_collision_mask_value(4,true)
		Player.set_collision_mask_value(1,false)
		Player.state = "GroundPound"
		Player.bounce_attack = false
		Player.Collision_Walk.disabled = false
	if(Player.is_on_floor()):
		#if(Input.is_action_pressed("jump")):
			#Player.state = "Sit"
		#else:
		Player.state = "Ground"
		Player.bounce_attack = false
