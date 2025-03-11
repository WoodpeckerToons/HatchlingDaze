extends Area2D

@export var TrackRight:Path2D;
@export var TrackLeft:Path2D;

func _ready()->void:
	body_exited.connect(player_exited);

func player_exited(body:PhysicsBody2D)->void:
	#print("Body Exitted!")
	if(body is PlayerScript):
		#print("im a player! change my camera")
		if(global_position.x - body.global_position.x > 0):
			body.get_node("Camera2D").Track = TrackLeft;
		else:
			body.get_node("Camera2D").Track = TrackRight;
