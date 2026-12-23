using System.Collections.Generic;
using Godot;

public partial class EnemySpawner : Node3D
{
    [Export] private DungeonNavigationBaker _navigation;  // optional: when set, spawns wait for its rebake
    [Export] private float _spawnDistance = 6f;
    [Export] private float _minSpawnDistance = 3f;
    [Export] private float _maxSnapOffset = 1.5f;        // how far snapping to the navmesh may move a candidate sideways
    [Export] private float _maxHeightDifference = 2f;    // reject candidates on another floor
    [Export] private float _maxPathFactor = 2f;          // walking distance may be at most this times the straight distance

    private readonly List<string> _pendingEnemyIds = new();

    public override void _Ready()
    {
        if (GameEvents.Instance != null)
            GameEvents.Instance.CombatTriggered += OnCombatTriggered;
        if (_navigation != null)
            _navigation.NavigationReady += OnNavigationReady;
    }

    public override void _ExitTree()
    {
        if (GameEvents.Instance != null)
            GameEvents.Instance.CombatTriggered -= OnCombatTriggered;
        if (_navigation != null && IsInstanceValid(_navigation))
            _navigation.NavigationReady -= OnNavigationReady;
    }

    private void OnCombatTriggered(string enemyId)
    {
        // The navmesh is not usable until it has been rebaked for this layout: queue until then.
        if (_navigation != null && !_navigation.IsNavigationReady)
        {
            _pendingEnemyIds.Add(enemyId);
            return;
        }
        Spawn(enemyId);
    }

    private void OnNavigationReady()
    {
        foreach (string enemyId in _pendingEnemyIds)
            Spawn(enemyId);
        _pendingEnemyIds.Clear();
    }

    private void Spawn(string enemyId)
    {
        PackedScene scene = GlobalScript.Instance.EnemyDatabase.Get(enemyId);
        if (scene == null) return;

        if (GetTree().GetFirstNodeInGroup("player") is not Node3D player)
        {
            GD.PrintErr("EnemySpawner: no node in group 'player'");
            return;
        }

        var enemy = scene.Instantiate<Node3D>();
        // Position before AddChild: _Ready and the behaviour tree's setup record the
        // enemy's position as its home, so it must already be the spawn point.
        enemy.Position = ToLocal(FindSpawnPosition(player));
        AddChild(enemy);
    }

    private Vector3 FindSpawnPosition(Node3D player)
    {
        Rid navMap = GetWorld3D().NavigationMap;
        Vector3 playerNav = NavigationServer3D.MapGetClosestPoint(navMap, player.GlobalPosition);
        Vector3 forward = -player.GlobalTransform.Basis.Z;  // prefer spawning in front of the player
        forward.Y = 0f;
        forward = forward.LengthSquared() > 0.001f ? forward.Normalized() : Vector3.Forward;

        // Fan outwards from straight ahead (0, ±30, ±60, ... 180 degrees), and in each
        // direction try the full distance first, then closer in.
        float[] distances = { _spawnDistance, (_spawnDistance + _minSpawnDistance) * 0.5f, _minSpawnDistance };
        for (int i = 0; i < 12; ++i)
        {
            float angle = ((i + 1) / 2) * Mathf.Pi / 6f * (i % 2 == 0 ? 1 : -1);
            Vector3 dir = forward.Rotated(Vector3.Up, angle);

            foreach (float distance in distances)
            {
                // Aim at the height of the player's navmesh, not the player's origin.
                Vector3 candidate = playerNav + dir * distance;
                if (TryValidateSpawnPoint(navMap, playerNav, candidate, out Vector3 spawnPoint))
                    return spawnPoint;
            }
        }

        GD.PushWarning("EnemySpawner: no valid spawn point near the player, spawning at the player's position");
        return playerNav;
    }

    private bool TryValidateSpawnPoint(Rid navMap, Vector3 playerNav, Vector3 candidate, out Vector3 spawnPoint)
    {
        spawnPoint = NavigationServer3D.MapGetClosestPoint(navMap, candidate);

        // A candidate inside a wall or over a void snaps somewhere else entirely.
        Vector3 snapOffset = spawnPoint - candidate;
        if (new Vector2(snapOffset.X, snapOffset.Z).Length() > _maxSnapOffset) return false;

        // Another floor above or below.
        if (Mathf.Abs(spawnPoint.Y - playerNav.Y) > _maxHeightDifference) return false;

        Vector3 toPlayer = spawnPoint - playerNav;
        float straight = new Vector2(toPlayer.X, toPlayer.Z).Length();
        if (straight < _minSpawnDistance) return false;

        // Must be reachable from the player, and not just on the other side of a wall.
        Vector3[] path = NavigationServer3D.MapGetPath(navMap, playerNav, spawnPoint, true);
        if (path.Length == 0 || path[^1].DistanceTo(spawnPoint) > 0.5f) return false;

        float walk = 0f;
        for (int i = 1; i < path.Length; ++i)
            walk += path[i - 1].DistanceTo(path[i]);
        return walk <= straight * _maxPathFactor;
    }
}
