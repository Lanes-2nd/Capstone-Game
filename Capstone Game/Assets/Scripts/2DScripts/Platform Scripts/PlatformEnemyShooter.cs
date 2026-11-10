
using UnityEngine;

public class PlatformEnemyShooter : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public Transform player;
    public GameObject projectile;

    public float moveSpeed = 2f;
    public float detectionRange = 5f;
    public float shootingCooldown = 2f;
    public float trackingDelay = 1f;

    private bool movingRight = true;
    private float shootTimer = 0f;
    private bool preparingShot = false;
    private float trackingTimer = 0f;
    private Vector2 targetPosition;

    void Update()
    {
        float distanceToPlayer = Vector2.Distance(
            transform.position,
            player.position
        );

        if (distanceToPlayer <= detectionRange)
        {
            shootTimer += Time.deltaTime;

            if (!preparingShot)
            {
                trackingTimer = 0f;
                preparingShot = true;
                targetPosition = player.position;
            }

            trackingTimer += Time.deltaTime;

            // Keep updating the player's position during the delay
            targetPosition = player.position;

            if (trackingTimer >= trackingDelay &&
                shootTimer >= shootingCooldown)
            {
                Shoot();
                shootTimer = 0f;
                preparingShot = false;
            }

            return;
        }

        // Player left detection range
        preparingShot = false;
        trackingTimer = 0f;
        shootTimer = 0f;

        Patrol();
    }

    void Patrol()
    {
        float targetX = movingRight ? pointB.position.x : pointA.position.x;

        float newX = Mathf.MoveTowards(
            transform.position.x,
            targetX,
            moveSpeed * Time.deltaTime
        );

        transform.position = new Vector3(
            newX,
            transform.position.y,
            transform.position.z
        );

        if (Mathf.Abs(transform.position.x - targetX) < 0.01f)
        {
            movingRight = !movingRight;
        }
    }

    void Shoot()
    {
        Vector2 direction = (targetPosition - (Vector2)transform.position).normalized;

        GameObject newProjectile = Instantiate(
            projectile,
            transform.position,
            Quaternion.identity
        );

        newProjectile.GetComponent<EnemyProjectileOne>().SetDirection(direction);
    }
}
