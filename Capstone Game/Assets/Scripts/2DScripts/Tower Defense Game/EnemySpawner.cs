
using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    [Header("Level Settings")]
    public LevelConfiguration levelConfig;
    public Transform spawnPoint;

    public bool SpawningFinished { get; private set; }

    public void BeginSpawning(LevelConfiguration config)
    {
        if (config == null)
        {
            Debug.LogError("EnemySpawner received a missing level configuration!");
            return;
        }

        if (spawnPoint == null)
        {
            Debug.LogError("EnemySpawner is missing its Spawn Point!");
            return;
        }

        levelConfig = config;

        StopAllCoroutines();
        StartCoroutine(SpawnEnemies());
    }

    IEnumerator SpawnEnemies()
    {
        SpawningFinished = false;

        if (levelConfig.enemies == null)
        {
            Debug.LogError("No enemy spawn entries assigned to this level!");
            SpawningFinished = true;
            yield break;
        }

        foreach (EnemySpawnEntry entry in levelConfig.enemies)
        {
            if (entry == null || entry.enemyPrefab == null)
            {
                Debug.LogError("An enemy spawn entry is missing its prefab!");
                continue;
            }

            for (int i = 0; i < entry.amount; i++)
            {
                GameObject enemy = Instantiate(
                    entry.enemyPrefab,
                    spawnPoint.position,
                    Quaternion.identity
                );

                TowerDefenseManager manager =
                    FindFirstObjectByType<TowerDefenseManager>();

                if (manager != null)
                {
                    manager.RegisterEnemySpawned();
                }

                yield return new WaitForSeconds(levelConfig.spawnInterval);
            }
        }

        SpawningFinished = true;

        Debug.Log("All enemies have been spawned!");
    }
}
