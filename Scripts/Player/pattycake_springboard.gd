extends StaticBody2D
class_name Pattycake


#Art Stuff
@export var pattyCakeSprite : Sprite2D
@export var pattyCakeTailSprite: Sprite2D
@export var animPlayer : AnimationPlayer
#Audio Stuff
@export var stompSound : AudioStream
@export var groundPoundSound : AudioStream
@export var audioPlayer : AudioStreamPlayer
#Player Stuff
@export var playerscript : PlayerScript
var playerOnHead : bool

func _ready():
	$MediumCollision.set_deferred("disabled",true)
	$GroundPoundCollision.set_deferred("disabled",true)
	$PlayerDetect.set_deferred("monitoring", false)
	visible = false
	position = playerscript.position

func _process(_delta):
	pass
	#if linear_velocity.y > 0:
	#	animPlayer.play("Fall")
	#elif  linear_velocity.y == 0 and !playerOnHead and animPlayer.current_animation != "Smoke":
	#	animPlayer.play("Idle")
		

func spawn_pattycake():
	position = playerscript.position
	position.y -= 10
	$Pattcake.flip_h = playerscript.get_node("Trixie").flip_h
	$Pattcake/SquishTail.flip_h = playerscript.get_node("Trixie").flip_h
	
	if playerscript.get_node("Trixie").flip_h:
		$Pattcake.position.x = 7
		$Pattcake/SquishTail.position.x = 16
	else:
		$Pattcake.position.x = -7
		$Pattcake/SquishTail.position.x = -16
	playerscript.position.x = position.x
	$MediumCollision.set_deferred("disabled",false)
	$GroundPoundCollision.set_deferred("disabled",false)
	$PlayerDetect.set_deferred("monitoring", true)
	visible = true

func dispawm_pattycake():
	$PlayerDetect.set_deferred("monitoring", false)
	animPlayer.play("Smoke")
	
func set_invisible():
	$MediumCollision.set_deferred("disabled",true)
	$GroundPoundCollision.set_deferred("disabled",true)
	playerscript.get_node("SmokePattyReturn/AnimationPlayer").play("smoke")
	visible = false

func force_dispawn():
	$PlayerDetect.set_deferred("monitoring", false)
	$MediumCollision.set_deferred("disabled",true)
	$GroundPoundCollision.set_deferred("disabled",true)
	visible = false

func stop_player_landanim():
	get_parent().set("on_springboard",false)

func _on_player_detect_body_entered(body):
	if playerscript.velocity.y >= 0:
		body.set("on_springboard",true)
		playerOnHead = true
		$ResetTimer.stop()
		%SquishTail.visible = true
		playerscript.position.x = position.x
		if playerscript.current_state == playerscript.states.GROUNDPOUND:
			playerscript.springJump = true
			$MediumCollision.set_deferred("disabled",true)
			audioPlayer.stream = groundPoundSound
			audioPlayer.play()
			animPlayer.play("GroundPounded")
		else:
			audioPlayer.stream = stompSound
			audioPlayer.play()
			animPlayer.play("Stomp")

func _on_player_detect_body_exited(_body):
	playerscript.on_springboard = false
	playerscript.springJump = false
	playerOnHead = false
	animPlayer.play("Idle")
	%SquishTail.visible = false
	$MediumCollision.set_deferred("disabled",false)
	%SquishTail.visible = false
