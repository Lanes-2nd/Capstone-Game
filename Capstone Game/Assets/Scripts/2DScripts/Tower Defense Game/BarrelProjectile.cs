
using UnityEngine;
using System.Collections.Generic;

public class BarrelProjectile : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float damage = 100f;

    private List<Vector3> path;
    private int currentPoint = 1;

    private HashSet<EnemyHealth> hitEnemies =
        new HashSet<EnemyHealth>();

    public void SetPath(List<Vector3> newPath)
    {
        path = newPath;
    }

    void Update()
    {
        if (path == null || path.Count == 0)
            return;

        if (currentPoint >= path.Count)
        {
            Destroy(gameObject);
            return;
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            path[currentPoint],
            moveSpeed * Time.deltaTime
        );

        if (Vector3.Distance(
            transform.position,
            path[currentPoint]) < 0.02f)
        {
            currentPoint++;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        EnemyHealth enemy = collision.GetComponent<EnemyHealth>();

        if (enemy == null || hitEnemies.Contains(enemy))
            return;

        hitEnemies.Add(enemy);

        enemy.TakeDamage(damage, DamageType.Barrel);
    }
}
