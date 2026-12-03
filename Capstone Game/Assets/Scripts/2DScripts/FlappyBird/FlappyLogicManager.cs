
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FlappyLogicManager : MonoBehaviour
{
    [Header("Score")]
    public int playerScore;
    public Text scoreText;

    [Header("Daily Score Requirements")]
    public int day1Target = 15;
    public int day2Target = 25;
    public int day3Target = 35;

    [Header("Win Screen")]
    public GameObject winScreen;
    public float winScreenDuration = 3f;
    public ComputerManager computerManager;

    [Header("Restart References")]
    public Bird_Script bird;
    public PipeSpawnerScript pipeSpawner;

    public BackgroundScroll[] backgrounds;

    public bool gameIsOver = false;

    private bool hasWon = false;

    private void OnEnable()
    {
        playerScore = 0;
        gameIsOver = false;
        hasWon = false;

        if (scoreText != null)
            scoreText.text = "0";

        if (winScreen != null)
            winScreen.SetActive(false);
    }

    public void addScore(int scoreToAdd)
    {
        if (gameIsOver)
            return;

        playerScore += scoreToAdd;

        if (scoreText != null)
            scoreText.text = playerScore.ToString();

        if (playerScore >= GetDailyTarget())
            WinGame();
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

    void WinGame()
    {
        if (hasWon)
            return;

        hasWon = true;
        gameIsOver = true;

        if (bird != null)
            bird.StopBird();

        if (winScreen != null)
            winScreen.SetActive(true);

        if (computerManager != null)
            computerManager.CompleteFlappyBird();

        StartCoroutine(WinSequence());
    }

    IEnumerator WinSequence()
    {
        yield return new WaitForSeconds(winScreenDuration);

        if (computerManager != null)
            computerManager.ReturnToDesktop();
    }

    public void gameOver()
    {
        if (gameIsOver || hasWon)
            return;

        gameIsOver = true;
        StartCoroutine(AutomaticRestart());
    }

    IEnumerator AutomaticRestart()
    {
        yield return new WaitForSeconds(1f);

        if (hasWon)
            yield break;

        playerScore = 0;
        gameIsOver = false;

        if (scoreText != null)
            scoreText.text = "0";

        if (pipeSpawner != null)
            pipeSpawner.RestartSpawning();

        if (bird != null)
            bird.ResetBird(bird.restartIntroductionTime);

        if (backgrounds != null)
        {
            foreach (BackgroundScroll background in backgrounds)
            {
                if (background != null)
                    background.ResetBackground();
            }
        }
    }
}
