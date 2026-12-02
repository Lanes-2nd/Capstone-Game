
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float moveSpeed = 2f;

    private PathManager pathManager;
    private int currentPoint = 0;

    void Start()
    {
        pathManager = FindFirstObjectByType<PathManager>();

        if (pathManager == null || pathManager.pathPoints.Count == 0)
        {
            Debug.LogError("Enemy path is missing!");
            enabled = false;
            return;
        }

        transform.position = pathManager.pathPoints[0];
    }

    void Update()
    {
        if (currentPoint >= pathManager.pathPoints.Count)
            return;

        Vector3 target = pathManager.pathPoints[currentPoint];

        transform.position = Vector3.MoveTowards(
            transform.position,
            target,
            moveSpeed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, target) < 0.02f)
        {
            currentPoint++;

            if (currentPoint >= pathManager.pathPoints.Count)
            {
                ReachEnd();
            }
        }
    }

    void ReachEnd()
    {
        LifeManager lives = FindFirstObjectByType<LifeManager>();

        if (lives != null)
            lives.LoseLife(1);

        TowerDefenseManager manager =
            FindFirstObjectByType<TowerDefenseManager>();

        if (manager != null)
            manager.RegisterEnemyRemoved();

        Destroy(gameObject);
    }
}
