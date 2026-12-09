extends PlayerState

var wait:bool = true;

func _physics_process(_delta:float)->void:
	#FUNCTION
	Player.velocity = Vector2.ZERO
	if(Input.is_action_just_pressed("PattyHold") && !wait):
		Player.Animator.reset_current_anim()
		Player.Animator.play_new_animation_backwards("Pattycake")
		Player.back = true
	wait = false
	#if(Input.is_action_just_pressed("down")):
		#Player.Animator.play_new_animation("Fox Stuffing")
	if(Input.is_action_just_pressed("up")):
		Player.spawn_pattycake = true
		Player.patty_stand = true
		Player.Animator.play_new_animation("Springboard")
	#STATE CHANGE
	if(!Player.Animator.get_node("AnimationPlayer").is_playing()):
		if(Player.back):
			Player.state = "Ground"
			Player.back = false
		if(Player.stuff):
			pass
		if(Player.spawn_pattycake):
			Player.SpringBoard.spawn_pattycake()
			Player.state = "Ground"
			Player.spawn_pattycake = false

func _enter(previous:PlayerState)->void:
	wait = true;
