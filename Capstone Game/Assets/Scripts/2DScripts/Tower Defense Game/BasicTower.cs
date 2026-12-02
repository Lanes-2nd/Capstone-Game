
using UnityEngine;

public class BasicTower : TowerBase
{
    public GameObject projectilePrefab;
    public Transform firePoint;

    public float damage = 10f;
    public float fireRate = 1f;
    public float projectileSpeed = 7f;

    private float fireTimer;

    void Update()
    {
        fireTimer += Time.deltaTime;

        EnemyHealth target = FindTarget();

        if (target == null)
            return;

        if (fireTimer >= fireRate)
        {
            Shoot(target);
            fireTimer = 0f;
        }
    }

    void Shoot(EnemyHealth target)
    {
        GameObject bullet = Instantiate(
            projectilePrefab,
            firePoint.position,
            Quaternion.identity
        );

        TowerProjectile projectile =
            bullet.GetComponent<TowerProjectile>();

        projectile.SetTarget(
            target,
            damage,
            projectileSpeed,
            DamageType.Normal
        );
    }
}
