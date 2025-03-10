extends PlayerState

func _physics_process(delta:float)->void:
	Player.Collision_Walk.disabled = true
	Player.sliding(delta)
	Player.player_jump(delta)
	Player.player_gravity(delta)
	#STATE CHANGE
	if(Input.is_action_just_pressed("up") and Player.is_on_floor()):
		Player.Collision_Walk.disabled = false
		Player.DustEmitter.emitting = false
		Player.state = "Ground"
	if(abs(Player.velocity.x) <0.1 and Player.get_floor_normal().x == 0 && Player.is_on_floor() && !Input.is_action_pressed("down")):
		Player.Collision_Walk.disabled = false
		Player.DustEmitter.emitting = false
		Player.state = "GroundPound"
	if(Input.is_action_just_pressed("down") and !Player.is_on_floor()):
		Player.DustEmitter.emitting = false
		Player.state = "GroundPound"
		Player.Collision_Walk.disabled = true
