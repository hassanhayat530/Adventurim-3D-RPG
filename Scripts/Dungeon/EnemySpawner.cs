using Godot;

public partial class EnemySpawner : Node3D
{
    [Export] private float _spawnDistance = 6f;
    [Export] private float _minSpawnDistance = 3f;

    public override void _Ready()
    {
        if (GameEvents.Instance != null)
            GameEvents.Instance.CombatTriggered += OnCombatTriggered;
    }

    public override void _ExitTree()
    {
        if (GameEvents.Instance != null)
            GameEvents.Instance.CombatTriggered -= OnCombatTriggered;
    }

    private void OnCombatTriggered(string enemyId)
    {
        PackedScene scene = GlobalScript.Instance.EnemyDatabase.Get(enemyId);
        if (scene == null) return;

        if (GetTree().GetFirstNodeInGroup("player") is not Node3D player)
        {
            GD.PrintErr("EnemySpawner: no node in group 'player'");
            return;
        }

        var enemy = scene.Instantiate<Node3D>();
        AddChild(enemy);                                   // add into the tree first
        enemy.GlobalPosition = FindSpawnPosition(player);  // then position it
    }

    private Vector3 FindSpawnPosition(Node3D player)
    {
        Rid navMap = GetWorld3D().NavigationMap;  // get the navigation map for the world
        Vector3 forward = -player.GlobalTransform.Basis.Z;  // make enemy spawn in front of the player, not behind them

        // Fan outwards from straight ahead until a candidate lands far enough away.
        for (int i = 0; i < 8; ++i)
        {
            float angle = (i / 2) * Mathf.Pi / 6f * (i % 2 == 0 ? 1 : -1);  // alternate left and right of the player
            Vector3 dir = forward.Rotated(Vector3.Up, angle);  // direction to spawn in
            Vector3 candidate = player.GlobalPosition + dir * _spawnDistance;  // candidate spawn position
            Vector3 snapped = NavigationServer3D.MapGetClosestPoint(navMap, candidate);  // snap to navmesh

            if (snapped.DistanceTo(player.GlobalPosition) >= _minSpawnDistance)
                return snapped;
        }

        return NavigationServer3D.MapGetClosestPoint(navMap, player.GlobalPosition);  // fallback to the player's position if no valid spawn point is found
    }
}