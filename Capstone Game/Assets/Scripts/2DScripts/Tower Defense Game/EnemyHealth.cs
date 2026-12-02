
using UnityEngine;

public enum EnemyType
{
    Enemy1,
    Enemy2,
    Enemy3,
    Enemy4
}

public enum DamageType
{
    Normal,
    Spike,
    Water,
    Fire,
    Barrel
}

public class EnemyHealth : MonoBehaviour
{
    public EnemyType enemyType;

    public float maxHealth = 30f;
    public int killReward = 10;

    private float currentHealth;
    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage, DamageType damageType)
    {
        if (isDead)
            return;

        float multiplier = 1f;

        if (enemyType == EnemyType.Enemy2 &&
            damageType == DamageType.Spike)
        {
            multiplier = 2f;
        }

        if (enemyType == EnemyType.Enemy3 &&
            damageType == DamageType.Water)
        {
            multiplier = 0.5f;
        }

        currentHealth -= damage * multiplier;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (isDead)
            return;

        isDead = true;

        EnemyExplosion explosion = GetComponent<EnemyExplosion>();

        if (explosion != null)
            explosion.Explode();

        MoneyManager money =
            FindFirstObjectByType<MoneyManager>();

        if (money != null)
            money.AddMoney(killReward);

        TowerDefenseManager manager =
            FindFirstObjectByType<TowerDefenseManager>();

        if (manager != null)
            manager.RegisterEnemyKilled();

        Destroy(gameObject);
    }
}
