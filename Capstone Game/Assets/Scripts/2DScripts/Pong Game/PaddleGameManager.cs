
using UnityEngine;
using TMPro;
using System.Collections;

public class PaddleGameManager : MonoBehaviour
{
    [Header("References")]
    public PaddleBall ball;
    public ComputerManager computerManager;

    public Transform playerPaddle;
    public Transform aiPaddle;

    private Vector3 playerPaddleStart;
    private Vector3 aiPaddleStart;

    [Header("Score UI")]
    public TMP_Text playerScoreText;
    public TMP_Text aiScoreText;
    public TMP_Text messageText;

    [Header("Daily Score Requirements")]
    public int day1Target = 5;
    public int day2Target = 10;
    public int day3Target = 15;

    [Header("Win Screen")]
    public GameObject winScreen;
    public float winScreenDuration = 3f;

    private int playerScore = 0;
    private int aiScore = 0;

    public bool gameOver = false;
    private bool hasWon = false;

    [Header("Lose Screen")]
    public float loseRestartDelay = 3f;



    void OnEnable()
    {
        playerScore = 0;
        aiScore = 0;
        gameOver = false;
        hasWon = false;

        UpdateScore();

        if (messageText != null)
            messageText.text = "";

        if (winScreen != null)
            winScreen.SetActive(false);

        if (ball != null)
            ball.ResetAndServe(Vector2.right);

        if (playerPaddle != null)
            playerPaddleStart = playerPaddle.position;

        if (aiPaddle != null)
            aiPaddleStart = aiPaddle.position;
    }

    int GetDailyTarget()
    {
        if (computerManager == null)
            return day1Target;

        switch (computerManager.currentDay)
        {
            case 1:
                return day1Target;
            case 2:
                return day2Target;
            case 3:
                return day3Target;
            default:
                return day3Target;
        }
    }

    public void ScorePoint(bool playerScored)
    {
        if (gameOver)
            return;

        if (playerScored)
            playerScore++;
        else
            aiScore++;

        UpdateScore();

        int target = GetDailyTarget();

        if (playerScore >= target)
        {
            WinGame();
            return;
        }

        if (aiScore >= target)
        {
            gameOver = true;

            if (messageText != null)
                messageText.text = "AI WINS!";

            StartCoroutine(LoseSequence());
            return;
        }

        Vector2 serveDirection = playerScored
            ? Vector2.right
            : Vector2.left;

        ball.ResetAndServe(serveDirection);
    }

    void UpdateScore()
    {
        if (playerScoreText != null)
            playerScoreText.text = playerScore.ToString();

        if (aiScoreText != null)
            aiScoreText.text = aiScore.ToString();
    }

    void WinGame()
    {
        if (hasWon)
            return;

        hasWon = true;
        gameOver = true;

        if (messageText != null)
            messageText.text = "";

        if (winScreen != null)
            winScreen.SetActive(true);

        if (computerManager != null)
            computerManager.CompletePong();

        StartCoroutine(WinSequence());
    }

    IEnumerator WinSequence()
    {
        yield return new WaitForSeconds(winScreenDuration);

        if (computerManager != null)
            computerManager.ReturnToDesktop();
    }

    public void RestartGame()
    {
        if (hasWon)
            return;

        playerScore = 0;
        aiScore = 0;
        gameOver = false;

        UpdateScore();

        if (messageText != null)
            messageText.text = "";

        // Reset player paddle
        if (playerPaddle != null)
            playerPaddle.position = playerPaddleStart;

        // Reset AI paddle
        if (aiPaddle != null)
            aiPaddle.position = aiPaddleStart;

        // Reset ball
        if (ball != null)
            ball.ResetAndServe(Vector2.right);
    }

    IEnumerator LoseSequence()
    {
        yield return new WaitForSeconds(loseRestartDelay);

        RestartGame();
    }
}
