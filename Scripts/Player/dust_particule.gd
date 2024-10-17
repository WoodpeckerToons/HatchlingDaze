extends Node2D

@export var pos_offset: float = 5
var player: CharacterBody2D
var player_pos: Vector2


func _ready():
	player = get_parent().get_node("Player")
	player_pos = player.position
	player_pos.y -= 6
	var player_script: PlayerScript
	var player_sprite: Sprite2D
	player_script = player
	player_sprite = player.get_node("Trixie")
	if player_sprite.flip_h and player_script.current_state == player_script.states.GROUNDPOUND:
		player_pos.x -= pos_offset
	
	position = player_pos
	
	get_node("AnimationPlayer").play("Dust")


func RemoveItem():
	queue_free()
