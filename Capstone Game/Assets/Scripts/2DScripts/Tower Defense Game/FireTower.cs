
using UnityEngine;

public class FireTower : TowerBase
{
    public GameObject projectilePrefab;
    public Transform firePoint;

    public float damage = 8f;
    public float fireRate = 1.5f;
    public float projectileSpeed = 6f;

    public float burnDamage = 5f;
    public float burnDuration = 3f;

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
            DamageType.Fire
        );

        projectile.SetBurn(burnDamage, burnDuration);
    }
}
