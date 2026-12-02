
using UnityEngine;

public class AIPaddle : MonoBehaviour
{
    public Transform ball;

    public float moveSpeed = 5f;
    public float upperLimit = 4f;
    public float lowerLimit = -4f;

    public float reactionDelay = 0.15f;

    private float targetY;
    private float reactionTimer;

    void Start()
    {
        targetY = transform.position.y;
    }

    void Update()
    {
        reactionTimer += Time.deltaTime;

        if (reactionTimer >= reactionDelay)
        {
            targetY = ball.position.y;
            reactionTimer = 0f;
        }
    }

    void FixedUpdate()
    {
        float newY = Mathf.MoveTowards(
            transform.position.y,
            targetY,
            moveSpeed * Time.fixedDeltaTime
        );

        newY = Mathf.Clamp(newY, lowerLimit, upperLimit);

        transform.position = new Vector3(
            transform.position.x,
            newY,
            transform.position.z
        );
    }
}
