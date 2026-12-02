
using UnityEngine;

public class PaddleWall : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D collision)
    {
        PaddleBall ball = collision.gameObject.GetComponent<PaddleBall>();

        if (ball != null)
        {
            ball.BounceOffWall();
        }
    }
}
