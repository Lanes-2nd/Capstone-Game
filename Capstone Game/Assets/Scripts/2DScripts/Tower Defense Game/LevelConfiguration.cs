
using UnityEngine;

[System.Serializable]
public class EnemySpawnEntry
{
    public GameObject enemyPrefab;
    public int amount;
}

[CreateAssetMenu(fileName = "NewLevel", menuName = "Tower Defense/Level")]
public class LevelConfiguration : ScriptableObject
{
    [Header("Level Information")]
    public string sceneName;

    [Header("Starting Resources")]
    public int startingMoney = 500;
    public int startingLives = 20;

    [Header("Enemy Spawning")]
    public float spawnInterval = 3f;
    public EnemySpawnEntry[] enemies;

    [Header("Level Completion")]
    public int requiredKills = 25;

    public int TotalEnemies
    {
        get
        {
            int total = 0;

            if (enemies == null)
                return total;

            foreach (EnemySpawnEntry entry in enemies)
            {
                if (entry != null)
                    total += entry.amount;
            }

            return total;
        }
    }
}
