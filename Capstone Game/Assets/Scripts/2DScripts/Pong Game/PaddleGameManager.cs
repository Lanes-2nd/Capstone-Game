
using UnityEngine;
using TMPro;

public class PaddleGameManager : MonoBehaviour
{
    public PaddleBall ball;

    public TMP_Text playerScoreText;
    public TMP_Text aiScoreText;
    public TMP_Text messageText;

    public int winningScore = 5;

    private int playerScore = 0;
    private int aiScore = 0;

    public bool gameOver = false;

    void Start()
    {
        UpdateScore();

        if (messageText != null)
            messageText.text = "";

        ball.ResetAndServe(Vector2.right);
    }

    public void ScorePoint(bool playerScored)
    {
        if (gameOver)
            return;

        if (playerScored)
        {
            playerScore++;
        }
        else
        {
            aiScore++;
        }

        UpdateScore();

        if (playerScore >= winningScore)
        {
            EndGame("YOU WIN!");
            return;
        }

        if (aiScore >= winningScore)
        {
            EndGame("AI WINS!");
            return;
        }

        // Serve toward the side that lost the point
        Vector2 serveDirection = playerScored
            ? Vector2.right
            : Vector2.left;

        ball.ResetAndServe(serveDirection);
    }

    void UpdateScore()
    {
        playerScoreText.text = playerScore.ToString();
        aiScoreText.text = aiScore.ToString();
    }

    void EndGame(string result)
    {
        gameOver = true;

        if (messageText != null)
            messageText.text = result;
    }

    public void RestartGame()
    {
        playerScore = 0;
        aiScore = 0;
        gameOver = false;

        UpdateScore();

        if (messageText != null)
            messageText.text = "";

        ball.ResetAndServe(Vector2.right);
    }
}
