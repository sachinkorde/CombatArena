using UnityEngine;

[CreateAssetMenu(fileName = "LevelData", menuName = "Game/Level Data")]
public class LevelData : ScriptableObject
{
    [field: Header("Prefabs")]
    [field: SerializeField] public Player PlayerPrefab { get; private set; }
    [field: SerializeField] public Enemy EnemyPrefab { get; private set; }

    [field: Header("Spawn")]
    [field: SerializeField] public Vector3 PlayerSpawnPosition { get; private set; } = new Vector3(0f, 1f, -8f);
    [field: SerializeField] public Vector3 EnemySpawnPosition { get; private set; } = new Vector3(0f, 1f, 12f);

    [field: Header("Rules")]
    [field: SerializeField] public int MaxLives { get; private set; } = 3;
    [field: SerializeField] public int PointsPerHit { get; private set; } = 10;
}