extends PlayerState

func _physics_process(_delta:float)->void:
	#NEEDS TO BE CHECKED BEFORE FUNCTION
	if(Input.is_action_pressed("up") and Player.ladder_end):
		Player.ladder_top = false
		Player.Animator.anim.speed_scale = 1
		Player.state = "LadderEnd"
		return
	#FUNCTION
	Player.ladder_climbing();
	#STATE CHANGE
	if(Input.is_action_pressed("up") and Player.ladder_end):
		Player.ladder_top = false
		Player.state = "LadderEnd"
	if(Input.is_action_just_released("down") and Player.is_on_floor()):
		Player.Sound.stream = null
		Player.Animator.anim.speed_scale = 1
		Player.state = "Ground"
	if(Input.is_action_just_pressed("jump") and !Player.is_on_floor()):
		Player.Animator.anim.speed_scale = 1
		Player.state = "Air"
	if(!Player.is_on_floor() and !Player.can_use_ladder):
		Player.Animator.anim.speed_scale = 1
		Player.state = "Air"
