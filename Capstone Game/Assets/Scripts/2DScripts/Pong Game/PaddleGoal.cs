
using UnityEngine;

public class PaddleGoal : MonoBehaviour
{
    public PaddleGameManager gameManager;

    public bool isPlayerGoal;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<PaddleBall>() != null)
        {
            // If the ball enters the player's goal,
            // the AI gets a point.
            gameManager.ScorePoint(!isPlayerGoal);
        }
    }
}
