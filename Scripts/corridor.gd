@tool
extends DungeonRoom3D

var _cleaned_up := false

func _ready():
	super._ready()
	dungeon_done_generating.connect(remove_unused_doors_and_walls)

func _door_leads_somewhere(cut_path: String) -> bool:
	var cut_node = get_node_or_null(cut_path)
	if cut_node == null:
		return false
	var door = get_door_by_node(cut_node)
	if door == null:
		return false
	return door.get_room_leads_to() != null

func _resolve_wall(cut_path: String, wall_path: String) -> void:
	var wall = get_node_or_null(wall_path)
	if wall == null:
		return
	if _door_leads_somewhere(cut_path):
		wall.queue_free()
	else:
		wall.visible = true

func remove_unused_doors_and_walls():
	if _cleaned_up:
		return
	_cleaned_up = true

	_resolve_wall("CSGBox3D/DOOR?_F_CUT", "Models/F_WALL")
	_resolve_wall("CSGBox3D/DOOR?_R_CUT", "Models/R_WALL")
	_resolve_wall("CSGBox3D/DOOR?_B_CUT", "Models/B_WALL")
	_resolve_wall("CSGBox3D/DOOR?_L_CUT", "Models/L_WALL")

	for door in get_doors():
		if door == null:
			continue
		if door.get_room_leads_to() == null and door.door_node != null:
			door.door_node.queue_free()

	# Let the freed walls actually leave the tree before the surviving props
	# decide - otherwise a prop can be suppressed by one that is already doomed.
	await get_tree().process_frame
	_decide_props()

func _decide_props() -> void:
	for slot in find_children("*", "PropSlot", true, false):
		if is_instance_valid(slot):
			slot.Decide()
