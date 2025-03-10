extends PlayerState

# This is extremely silly to have with my new state system... i may replace this later ~ChrisFurry

func _physics_process(_delta:float)->void:
	if(Player.ladder_top):
		Player.ladder_enter()
	else:
		Player.ladder_exit()
