
using UnityEngine;
using System.Collections.Generic;

public class Spike : MonoBehaviour
{
    public float damage = 10f;
    public int hitsPerEnemy = 2;
    public float destroyTime = 20f;

    private Dictionary<EnemyHealth, int> enemyHits =
        new Dictionary<EnemyHealth, int>();

    public void SetDamage(float newDamage)
    {
        damage = newDamage;
    }

    void Start()
    {
        Destroy(gameObject, destroyTime);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        EnemyHealth enemy = collision.GetComponent<EnemyHealth>();

        if (enemy == null)
            return;

        if (!enemyHits.ContainsKey(enemy))
            enemyHits.Add(enemy, 0);

        enemyHits[enemy]++;

        enemy.TakeDamage(damage, DamageType.Spike);

        if (enemyHits[enemy] >= hitsPerEnemy)
        {
            Destroy(gameObject);
        }
    }
}
