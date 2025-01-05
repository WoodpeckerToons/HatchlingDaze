extends StaticBody2D
@export var anim: AnimationPlayer
@export var time : Timer

@export var stompSound : AudioStream
@export var groundPoundSound : AudioStream
@export var audioPlayer : AudioStreamPlayer


func _ready():
	
	if $Pattcake.flip_h:
		%SquishTail.flip_h = true
		%SquishTail.position.x = 16

func _on_head_coll_body_entered(body):
	if body.name == "Player":
		$"%SquishTail".visible = true
		if body.get("current_state") != 3:
			body.set("bounce_attack",true)
			audioPlayer.stream = stompSound
			audioPlayer.play()
			if Input.is_action_pressed("jump"):
				body.velocity.y = -350
			else:
				body.velocity.y = -300
			anim.play("Stomp")
			time.wait_time = 0.75
			time.start()
		else:
			audioPlayer.stream = groundPoundSound
			audioPlayer.play()
			get_node("CollisionShape2D").set_deferred("disabled",true)
			get_node("HeadColl").set_deferred("monitoring",false)
			anim.play("GroundPounded")
	pass


func _on_stomp_timer_timeout():
	anim.play("Idle")
	$"%SquishTail".visible = false
	get_node("CollisionShape2D").set_deferred("disabled",false)
	get_node("HeadColl").set_deferred("monitoring",true)
	time.stop()
	pass 


func _on_ground_pounded_cooldown_reset_body_exited(body):
	if body.name == "Player":
		time.wait_time = 1.75
		time.start()
		pass
