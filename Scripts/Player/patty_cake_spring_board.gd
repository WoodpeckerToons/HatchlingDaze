extends RigidBody2D

@export var gravity : float = 250
#Art Stuff
@export var pattyCakeSprite : Sprite2D
@export var pattyCakeTailSprite: Sprite2D
@export var animPlayer : AnimationPlayer
#Collider stuff
@export var coll : CollisionShape2D
@export var groundpoundColl : CollisionShape2D
#Audio Stuff
@export var stompSound : AudioStream
@export var groundPoundSound : AudioStream
@export var audioPlayer : AudioStreamPlayer
#Player Stuff
var playerscript : PlayerScript
var playerOnHead : bool
var playerGroundPound : bool
var disapear : bool
var laugh : bool


func _ready():
	pass


func _process(delta):
	if linear_velocity.y > 0:
		animPlayer.Play("Fall")
