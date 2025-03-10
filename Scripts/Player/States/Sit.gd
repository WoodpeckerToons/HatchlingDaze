extends PlayerState

func _physics_process(delta:float)->void:
	#Function
	Player.sitting()
	if(Input.is_action_just_pressed("jump") and Player.is_on_floor()):
		Player.velocity.y = Player.JUMP_VELOCITY
		Player.Animator.play_new_animation("Sit Idle")
		Player.play_sound(Player.jumpSound,false)
	Player.player_gravity(delta)
	#STATE CHANGE
	if(Player.get_floor_normal().x != 0):
		Player.state = "Sliding"
	if(!Input.is_action_pressed("down") and !Input.is_action_pressed("jump")):
		Player.Collision_Walk.disabled = false
		Player.Sound.stream = null
		Player.state = "Ground"
