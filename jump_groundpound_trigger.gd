extends Area2D

@export var jump : bool
@export var slide : bool


func _on_body_entered(body):
	if body is PlayerScript:
		var player: PlayerScript = body
		if jump:
			player.velocity.y = player.JUMP_VELOCITY
			player.play_sound(player.jumpSound,false)
			player.current_coyote_time = -1
		elif player.velocity.x < 0:
			player.state = "GroundPound"
		elif slide:
			player.state = "Sliding"
		pass
