
using UnityEngine;
using System.Collections;

public class PaddleBall : MonoBehaviour
{
    public Rigidbody2D rb;

    public float ballSpeed = 5f;
    public float maxBallSpeed = 10f;
    public float speedIncrease = 0.3f;
    public float serveDelay = 1f;

    private Vector3 startingPosition;

    void Awake()
    {
        startingPosition = transform.position;
    }

    public void ResetAndServe(Vector2 direction)
    {
        StopAllCoroutines();

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        transform.position = startingPosition;

        StartCoroutine(ServeBall(direction));
    }

    IEnumerator ServeBall(Vector2 direction)
    {
        yield return new WaitForSeconds(serveDelay);

        rb.linearVelocity = direction.normalized * ballSpeed;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if the ball hit a paddle
        if (collision.gameObject.GetComponent<PlayerPaddle>() != null ||
            collision.gameObject.GetComponent<AIPaddle>() != null)
        {
            BounceOffPaddle(collision.transform);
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

        ballSpeed = Mathf.Min(
            ballSpeed + speedIncrease,
            maxBallSpeed
        );

        rb.linearVelocity = direction * ballSpeed;
    }

    public void BounceOffWall()
    {
        Vector2 velocity = rb.linearVelocity;

        velocity.y = -velocity.y;

        rb.linearVelocity = velocity;
    }
}
