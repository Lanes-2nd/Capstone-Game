
using UnityEngine;

public class StationaryEnemyShooter : MonoBehaviour
{
    public Transform player;
    public GameObject projectile;

    public float detectionRange = 5f;
    public float shootingCooldown = 2f;
    public float trackingDelay = 1f;

    public int maxProjectiles = 2;

    private float shootTimer = 0f;
    private float trackingTimer = 0f;
    private bool preparingShot = false;
    private int activeProjectiles = 0;

    private Vector3 startingPosition;

    void Start()
    {
        startingPosition = transform.position;
    }

    void Update()
    {
        float distanceToPlayer = Vector2.Distance(
            transform.position,
            player.position
        );

        if (distanceToPlayer <= detectionRange)
        {
            if (activeProjectiles >= maxProjectiles)
                return;

            shootTimer += Time.deltaTime;
            trackingTimer += Time.deltaTime;

            if (!preparingShot)
            {
                preparingShot = true;
                trackingTimer = 0f;
            }

            if (trackingTimer >= trackingDelay &&
                shootTimer >= shootingCooldown)
            {
                Shoot();

                shootTimer = 0f;
                trackingTimer = 0f;
            }

            return;
        }

        preparingShot = false;
        trackingTimer = 0f;
        shootTimer = 0f;
    }

    void Shoot()
    {
        GameObject newProjectile = Instantiate(
            projectile,
            transform.position,
            Quaternion.identity
        );

        Starbullet bullet = newProjectile.GetComponent<Starbullet>();

        if (bullet != null)
        {
            bullet.SetTarget(player);
            activeProjectiles++;

            bullet.OnProjectileDestroyed += RemoveProjectile;
        }
    }

    void RemoveProjectile()
    {
        activeProjectiles--;
    }

    public void ResetEnemy()
    {
        transform.position = startingPosition;
        shootTimer = 0f;
        trackingTimer = 0f;
        preparingShot = false;
        activeProjectiles = 0;
    }
}
