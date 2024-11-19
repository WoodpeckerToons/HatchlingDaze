extends StaticBody2D


func _on_head_coll_body_entered(body):
	if body.name == "Player":
		body.set("bounce_attack",true)
		print(body.get("bounce_attack"))
		if Input.is_action_pressed("jump"):
			body.velocity.y = -450
		else:
			body.velocity.y = -300
		
	pass


func _on_head_coll_body_exited(_body):
	pass
