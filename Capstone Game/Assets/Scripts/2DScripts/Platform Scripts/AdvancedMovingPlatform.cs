
using UnityEngine;

public class AdvancedMovingPlatform : MonoBehaviour
{
    [Header("Movement")]
    public Transform pointA;
    public Transform pointB;
    public float moveSpeed = 2f;

    [Header("Advanced Settings")]
    public float acceleration = 2f;
    public float maxSpeed = 4f;
    public float pauseAtPoint = 1f;

    private bool playerOnPlatform = false;
    private bool movingToB = true;
    private bool waiting = false;

    private float currentSpeed = 0f;
    private float waitTimer = 0f;

    private Rigidbody2D rb;
    private Vector3 startingPosition;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        startingPosition = transform.position;
    }

    private void Update()
    {
        if (!playerOnPlatform)
        {
            currentSpeed = 0f;
            return;
        }

        if (waiting)
        {
            waitTimer += Time.deltaTime;

            if (waitTimer >= pauseAtPoint)
            {
                waiting = false;
                waitTimer = 0f;
            }

            return;
        }

        MovePlatform();
    }

    private void MovePlatform()
    {
        Transform target = movingToB ? pointB : pointA;

        float distance = Vector3.Distance(transform.position, target.position);

        float targetSpeed = Mathf.Min(moveSpeed, maxSpeed);

        // Slow down as the platform approaches its destination.
        if (distance < 1f)
        {
            targetSpeed *= distance;
        }

        currentSpeed = Mathf.MoveTowards(
            currentSpeed,
            targetSpeed,
            acceleration * Time.deltaTime
        );

        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            currentSpeed * Time.deltaTime
        );

        if (distance < 0.05f)
        {
            transform.position = target.position;
            movingToB = !movingToB;
            waiting = true;
            waitTimer = 0f;
            currentSpeed = 0f;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name == "2DPlatformPlayer")
        {
            playerOnPlatform = true;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.name == "2DPlatformPlayer")
        {
            playerOnPlatform = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.name == "2DPlatformPlayer")
        {
            playerOnPlatform = false;
        }
    }

    public void ResetPlatform()
    {
        playerOnPlatform = false;
        movingToB = true;
        waiting = false;
        waitTimer = 0f;
        currentSpeed = 0f;

        transform.position = startingPosition;
    }
}
