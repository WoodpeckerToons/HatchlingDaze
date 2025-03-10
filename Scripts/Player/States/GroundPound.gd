extends PlayerState

# You too ~ChrisFurry

func _physics_process(delta:float)->void:
	Player.groundpound(delta)
