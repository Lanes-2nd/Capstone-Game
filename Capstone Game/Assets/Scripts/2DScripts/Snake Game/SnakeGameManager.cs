
using UnityEngine;
using TMPro;
using System.Collections;

public class SnakeGameManager : MonoBehaviour
{
    [Header("Game Board")]
    public Vector2Int boardSize = new Vector2Int(20, 20);
    public float cellSize = 1f;
    public Vector2 boardOrigin = new Vector2(-9.5f, -9.5f);

    [Header("Snake")]
    public SnakeController snakeController;

    [Header("Food")]
    public GameObject foodPrefab;
    public int pointsPerFood = 1;

    [Header("Daily Score Requirements")]
    public int day1Target = 5;
    public int day2Target = 10;
    public int day3Target = 15;

    [Header("UI")]
    public TMP_Text scoreText;
    public TMP_Text gameOverText;

    [Header("Game Settings")]
    public float loseRestartDelay = 3f;
    public float winScreenDuration = 3f;

    [Header("References")]
    public ComputerManager computerManager;

    private GameObject currentFood;
    private Vector2Int foodPosition;

    private int score = 0;
    private bool gameOver = false;
    private bool hasWon = false;

    public bool IsGameOver
    {
        get { return gameOver; }
    }

    void OnEnable()
    {
        if (snakeController == null || foodPrefab == null)
        {
            Debug.LogError("SnakeGameManager is missing references!");
            return;
        }

        score = 0;
        gameOver = false;
        hasWon = false;

        UpdateScore();

        if (gameOverText != null)
            gameOverText.gameObject.SetActive(false);

        if (currentFood != null)
            Destroy(currentFood);

        currentFood = null;

        snakeController.Initialize(this);
        SpawnFood();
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

    public Vector3 CellToWorld(Vector2Int cell)
    {
        return new Vector3(
            boardOrigin.x + cell.x * cellSize,
            boardOrigin.y + cell.y * cellSize,
            0f
        );
    }

    public bool IsInsideBoard(Vector2Int cell)
    {
        return cell.x >= 0 &&
               cell.x < boardSize.x &&
               cell.y >= 0 &&
               cell.y < boardSize.y;
    }

    public bool IsFoodAt(Vector2Int cell)
    {
        return currentFood != null && cell == foodPosition;
    }

    public void EatFood()
    {
        if (gameOver)
            return;

        score += pointsPerFood;
        UpdateScore();

        if (currentFood != null)
            Destroy(currentFood);

        currentFood = null;

        if (score >= GetDailyTarget())
        {
            WinGame();
            return;
        }

        SpawnFood();
    }

    void SpawnFood()
    {
        int availableCells = 0;

        for (int x = 0; x < boardSize.x; x++)
        {
            for (int y = 0; y < boardSize.y; y++)
            {
                if (!snakeController.IsCellOccupied(
                    new Vector2Int(x, y)))
                {
                    availableCells++;
                }
            }
        }

        if (availableCells == 0)
        {
            WinGame();
            return;
        }

        Vector2Int newPosition;

        do
        {
            newPosition = new Vector2Int(
                Random.Range(0, boardSize.x),
                Random.Range(0, boardSize.y)
            );
        }
        while (snakeController.IsCellOccupied(newPosition));

        foodPosition = newPosition;

        currentFood = Instantiate(
           foodPrefab,
           CellToWorld(foodPosition),
           Quaternion.identity
        );

        currentFood.layer = gameObject.layer;
    }

    void UpdateScore()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }

    public void GameOver()
    {
        if (gameOver)
            return;

        gameOver = true;

        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(true);
            gameOverText.text = "GAME OVER";
        }

        Debug.Log("Snake Game Over! Final Score: " + score);

        StartCoroutine(LoseSequence());
    }

    void WinGame()
    {
        if (hasWon)
            return;

        hasWon = true;
        gameOver = true;

        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(true);
            gameOverText.text = "YOU WIN!";
        }

        if (computerManager != null)
            computerManager.CompleteSnake();

        Debug.Log("Snake completed for the day!");

        StartCoroutine(WinSequence());
    }

    IEnumerator LoseSequence()
    {
        yield return new WaitForSeconds(loseRestartDelay);

        RestartGame();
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

        if (currentFood != null)
            Destroy(currentFood);

        currentFood = null;

        score = 0;
        gameOver = false;

        UpdateScore();

        if (gameOverText != null)
            gameOverText.gameObject.SetActive(false);

        snakeController.ResetSnake();
        SpawnFood();
    }
}
