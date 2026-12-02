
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
            shootTimer += Time.deltaTime;

            if (!preparingShot)
            {
                trackingTimer = 0f;
                preparingShot = true;
                targetPosition = player.position;
            }

            trackingTimer += Time.deltaTime;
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

    public void ResetEnemy()
    {
        transform.position = startingPosition;
        movingRight = true;
        shootTimer = 0f;
        trackingTimer = 0f;
        preparingShot = false;
        targetPosition = Vector2.zero;
    }
}
