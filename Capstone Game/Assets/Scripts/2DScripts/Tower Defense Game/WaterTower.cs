
using UnityEngine;

public class WaterTower : TowerBase
{
    public LineRenderer beam;

    public float damagePerSecond = 10f;
    public float rampMultiplier = 2f;
    public float rampTime = 3f;

    private EnemyHealth currentTarget;
    private float targetTime;

    void Update()
    {
        EnemyHealth target = FindTarget();

        if (target == null)
        {
            currentTarget = null;
            targetTime = 0f;

            if (beam != null)
                beam.enabled = false;

            return;
        }

        if (target != currentTarget)
        {
            currentTarget = target;
            targetTime = 0f;
        }

        targetTime += Time.deltaTime;

        float multiplier = Mathf.Lerp(
            1f,
            rampMultiplier,
            targetTime / rampTime
        );

        float damage = damagePerSecond *
            multiplier *
            Time.deltaTime;

        target.TakeDamage(damage, DamageType.Water);

        if (beam != null)
        {
            beam.enabled = true;
            beam.SetPosition(0, transform.position);
            beam.SetPosition(1, target.transform.position);
        }
    }
}
