extends Camera2D

func _ready():
	set_camera_bound()

func set_camera_bound():
	var tilemapRect = get_parent().get_parent().get_node("LevelTiles").get_used_rect();
	var tileMapCellSize = get_parent().get_parent().get_node("LevelTiles").tile_set.tile_size;
	limit_left =  tilemapRect.position.x * tileMapCellSize.x
	limit_top = (tilemapRect.position.y + 1 * tileMapCellSize.y + 1)
	limit_right = tilemapRect.end.x * tileMapCellSize.x
	limit_bottom = (tilemapRect.end.y * tileMapCellSize.y)
