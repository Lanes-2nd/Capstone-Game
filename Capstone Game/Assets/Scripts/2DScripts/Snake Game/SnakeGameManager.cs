
using UnityEngine;
using TMPro;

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

    [Header("UI")]
    public TMP_Text scoreText;
    public TMP_Text gameOverText;

    private GameObject currentFood;
    private Vector2Int foodPosition;

    private int score = 0;
    private bool gameOver = false;

    public bool IsGameOver
    {
        get { return gameOver; }
    }

    void Start()
    {
        if (snakeController == null || foodPrefab == null)
        {
            Debug.LogError("SnakeGameManager is missing references!");
            enabled = false;
            return;
        }

        if (gameOverText != null)
            gameOverText.gameObject.SetActive(false);

        score = 0;
        UpdateScore();

        snakeController.Initialize(this);
        SpawnFood();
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

        score += 1;
        UpdateScore();

        if (currentFood != null)
            Destroy(currentFood);

        currentFood = null;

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
    }

    void UpdateScore()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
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
    }

    void WinGame()
    {
        gameOver = true;

        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(true);
            gameOverText.text = "YOU WIN!";
        }

        Debug.Log("Snake filled the entire board!");
    }

    public void RestartGame()
    {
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
