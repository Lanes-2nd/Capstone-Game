
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;

    public float moveSpeed = 2f;

    private bool movingToB = true;

    void Update()
    {
        Transform target = movingToB ? pointB : pointA;

        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            moveSpeed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, target.position) < 0.01f)
        {
            movingToB = !movingToB;
        }
    }

    public void ResetPlatform()
    {
        transform.position = pointA.position;
        movingToB = true;
    }
}
