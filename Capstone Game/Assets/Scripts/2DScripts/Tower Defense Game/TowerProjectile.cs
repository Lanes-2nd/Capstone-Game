
using UnityEngine;

public class TowerProjectile : MonoBehaviour
{
    public float destroyTime = 5f;

    private Transform target;
    private float damage;
    private float speed;
    private DamageType damageType;

    private bool appliesBurn;
    private float burnDamage;
    private float burnDuration;

    public void SetTarget(
        EnemyHealth newTarget,
        float newDamage,
        float newSpeed,
        DamageType newDamageType)
    {
        target = newTarget.transform;
        damage = newDamage;
        speed = newSpeed;
        damageType = newDamageType;
    }

    public void SetBurn(float damagePerSecond, float duration)
    {
        appliesBurn = true;
        burnDamage = damagePerSecond;
        burnDuration = duration;
    }

    void Start()
    {
        Destroy(gameObject, destroyTime);
    }

    void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        transform.position = Vector2.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        if (Vector2.Distance(transform.position, target.position) < 0.1f)
        {
            HitTarget();
        }
    }

    void HitTarget()
    {
        if (target == null)
            return;

        EnemyHealth enemy = target.GetComponent<EnemyHealth>();

        if (enemy != null)
        {
            enemy.TakeDamage(damage, damageType);

            if (appliesBurn && enemy != null)
            {
                BurnEffect burn = enemy.GetComponent<BurnEffect>();

                if (burn == null)
                    burn = enemy.gameObject.AddComponent<BurnEffect>();

                burn.ApplyBurn(burnDamage, burnDuration);
            }
        }

        Destroy(gameObject);
    }
}
