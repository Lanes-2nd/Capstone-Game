
using UnityEngine;

public class SpikeFactory : TowerBase
{
    public GameObject spikePrefab;
    public PathManager pathManager;

    public float spawnCooldown = 5f;
    public float spikeDamage = 10f;

    private float spawnTimer;

    void Update()
    {
        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnCooldown)
        {
            SpawnSpike();
            spawnTimer = 0f;
        }
    }

    void SpawnSpike()
    {
        if (pathManager == null)
            return;

        Vector3 bestPosition = Vector3.zero;
        float closestDistance = Mathf.Infinity;
        bool foundPath = false;

        foreach (Vector3 point in pathManager.pathPoints)
        {
            float distance = Vector2.Distance(
                transform.position,
                point
            );

            if (distance <= attackRange &&
                distance < closestDistance)
            {
                closestDistance = distance;
                bestPosition = point;
                foundPath = true;
            }
        }

        if (!foundPath)
            return;

        GameObject spike = Instantiate(
            spikePrefab,
            bestPosition,
            Quaternion.identity
        );

        spike.GetComponent<Spike>().SetDamage(spikeDamage);
    }
}
