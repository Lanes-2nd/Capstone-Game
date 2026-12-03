
using UnityEngine;
using System.Collections;

public class PaddleBall : MonoBehaviour
{
    public Rigidbody2D rb;

    [Header("Ball Speed")]
    public float ballSpeed = 8f;
    public float maxBallSpeed = 14f;
    public float speedIncrease = 0.5f;
    public float minimumVerticalSpeed = 3f;
    public float serveDelay = 1f;

    [Header("Stuck Ball Safety")]
    public float stuckCheckTime = 15f;
    public float stuckYThreshold = 0.1f;

    private Vector3 startingPosition;

    private float previousY;
    private float stuckTimer;

    void Awake()
    {
        startingPosition = transform.position;
        previousY = transform.position.y;
    }

    void Update()
    {
        // Check whether the ball has stayed at nearly the same Y position.
        if (Mathf.Abs(transform.position.y - previousY) < stuckYThreshold)
        {
            stuckTimer += Time.deltaTime;
        }
        else
        {
            stuckTimer = 0f;
        }

        previousY = transform.position.y;

        if (stuckTimer >= stuckCheckTime)
        {
            ForceVerticalBounce();
        }
    }

    void ForceVerticalBounce()
    {
        Vector2 velocity = rb.linearVelocity;

        // Positive Y means bounce upward.
        // Negative Y means bounce downward.
        float direction = transform.position.y >= 0 ? 1f : -1f;

        velocity.y = direction * minimumVerticalSpeed;

        rb.linearVelocity = velocity.normalized * ballSpeed;

        stuckTimer = 0f;
        previousY = transform.position.y;

        Debug.Log("Ball safety bounce activated!");
    }

    public void ResetAndServe(Vector2 direction)
    {
        StopAllCoroutines();

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        transform.position = startingPosition;

        stuckTimer = 0f;
        previousY = transform.position.y;

        StartCoroutine(ServeBall(direction));
    }

    IEnumerator ServeBall(Vector2 direction)
    {
        yield return new WaitForSeconds(serveDelay);

        rb.linearVelocity = direction.normalized * ballSpeed;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<PlayerPaddle>() != null ||
            collision.gameObject.GetComponent<AIPaddle>() != null)
        {
            BounceOffPaddle(collision.transform);
        }
        else if (collision.gameObject.GetComponent<PaddleWall>() != null)
        {
            BounceOffWall(collision);
        }
    }

    void BounceOffPaddle(Transform paddle)
    {
        float paddleHeight = paddle.GetComponent<Collider2D>().bounds.size.y;

        float hitPosition =
            (transform.position.y - paddle.position.y) / (paddleHeight / 2f);

        hitPosition = Mathf.Clamp(hitPosition, -1f, 1f);

        float directionX = transform.position.x < paddle.position.x
            ? -1f
            : 1f;

        Vector2 direction = new Vector2(directionX, hitPosition).normalized;

        ballSpeed = Mathf.Min(ballSpeed + speedIncrease, maxBallSpeed);

        if (Mathf.Abs(direction.y) < 0.2f)
            direction.y = direction.y >= 0 ? 0.2f : -0.2f;

        rb.linearVelocity = direction.normalized * ballSpeed;
    }

    void BounceOffWall(Collision2D collision)
    {
        Vector2 velocity = rb.linearVelocity;

        velocity.y = -velocity.y;

        if (Mathf.Abs(velocity.y) < minimumVerticalSpeed)
        {
            float direction = transform.position.y > collision.transform.position.y
                ? 1f
                : -1f;

            velocity.y = direction * minimumVerticalSpeed;
        }

        rb.linearVelocity = velocity.normalized * ballSpeed;
    }
}
