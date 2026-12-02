
using UnityEngine;

public class PlatformEnemyOne : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;

    public float moveSpeed = 2f;

    private bool movingRight = true;
    private Vector3 startingPosition;

    void Start()
    {
        startingPosition = transform.position;
    }

    void Update()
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

    public void ResetEnemy()
    {
        transform.position = startingPosition;
        movingRight = true;
    }
}
