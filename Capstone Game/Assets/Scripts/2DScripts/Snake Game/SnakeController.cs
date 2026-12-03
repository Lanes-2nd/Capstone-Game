
using UnityEngine;
using System.Collections.Generic;

public class SnakeController : MonoBehaviour
{
    [Header("Movement")]
    public float moveInterval = 0.2f;
    public int startingLength = 3;

    [Header("Snake Appearance")]
    public Color headColor = Color.green;
    public Color bodyColor = new Color(0.1f, 0.5f, 0.1f);

    private List<Vector2Int> snakePositions =
        new List<Vector2Int>();

    private List<GameObject> snakeSegments =
        new List<GameObject>();

    private SnakeGameManager gameManager;

    private Vector2Int direction = Vector2Int.right;
    private Vector2Int nextDirection = Vector2Int.right;

    private float moveTimer;
    private bool initialized = false;

    public void Initialize(SnakeGameManager manager)
    {
        gameManager = manager;
        ResetSnake();
    }

    void Update()
    {
        if (!initialized || gameManager == null)
            return;

        if (gameManager.IsGameOver)
            return;

        HandleInput();

        moveTimer += Time.deltaTime;

        if (moveTimer >= moveInterval)
        {
            moveTimer = 0f;
            MoveSnake();
        }
    }

    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow) ||
            Input.GetKeyDown(KeyCode.W))
        {
            SetDirection(Vector2Int.up);
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow) ||
                 Input.GetKeyDown(KeyCode.S))
        {
            SetDirection(Vector2Int.down);
        }
        else if (Input.GetKeyDown(KeyCode.LeftArrow) ||
                 Input.GetKeyDown(KeyCode.A))
        {
            SetDirection(Vector2Int.left);
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow) ||
                 Input.GetKeyDown(KeyCode.D))
        {
            SetDirection(Vector2Int.right);
        }
    }

    void SetDirection(Vector2Int newDirection)
    {
        // Prevent the snake from reversing into itself.
        if (newDirection + direction == Vector2Int.zero)
            return;

        nextDirection = newDirection;
    }

    void MoveSnake()
    {
        direction = nextDirection;

        Vector2Int newHead =
            snakePositions[0] + direction;

        // Check wall collision.
        if (!gameManager.IsInsideBoard(newHead))
        {
            gameManager.GameOver();
            return;
        }

        bool eatingFood = gameManager.IsFoodAt(newHead);

        // Check collision with the snake's own body.
        for (int i = 1; i < snakePositions.Count; i++)
        {
            // The tail moves away during a normal move,
            // so moving into its current cell is allowed.
            if (!eatingFood && i == snakePositions.Count - 1)
                continue;

            if (snakePositions[i] == newHead)
            {
                gameManager.GameOver();
                return;
            }
        }

        // Add the new head.
        snakePositions.Insert(0, newHead);

        if (eatingFood)
        {
            // Keep the tail, making the snake grow.
            CreateSegment();
            gameManager.EatFood();
        }
        else
        {
            // Remove the tail during normal movement.
            snakePositions.RemoveAt(snakePositions.Count - 1);
        }

        UpdateSegmentPositions();
    }

    void CreateSegment()
    {
        GameObject segment = new GameObject("Snake Segment");

        segment.layer = gameObject.layer;

        SpriteRenderer spriteRenderer =
            segment.AddComponent<SpriteRenderer>();

        spriteRenderer.sprite = CreateSquareSprite();

        spriteRenderer.color =
            snakeSegments.Count == 0 ? headColor : bodyColor;

        segment.transform.localScale =
            Vector3.one * gameManager.cellSize * 0.9f;

        snakeSegments.Add(segment);
    }

    Sprite CreateSquareSprite()
    {
        Texture2D texture = new Texture2D(1, 1);

        texture.SetPixel(0, 0, Color.white);
        texture.Apply();

        return Sprite.Create(
            texture,
            new Rect(0, 0, 1, 1),
            new Vector2(0.5f, 0.5f),
            1f
        );
    }

    void UpdateSegmentPositions()
    {
        for (int i = 0; i < snakeSegments.Count; i++)
        {
            snakeSegments[i].transform.position =
                gameManager.CellToWorld(snakePositions[i]);

            SpriteRenderer renderer =
                snakeSegments[i].GetComponent<SpriteRenderer>();

            if (renderer != null)
            {
                renderer.color =
                    i == 0 ? headColor : bodyColor;
            }
        }
    }

    public bool IsCellOccupied(Vector2Int cell)
    {
        return snakePositions.Contains(cell);
    }

    public void ResetSnake()
    {
        // Destroy the old snake.
        foreach (GameObject segment in snakeSegments)
        {
            if (segment != null)
                Destroy(segment);
        }

        snakeSegments.Clear();
        snakePositions.Clear();

        direction = Vector2Int.right;
        nextDirection = Vector2Int.right;
        moveTimer = 0f;

        if (gameManager == null)
            return;

        // Start the snake in the middle of the board.
        Vector2Int startingPosition = new Vector2Int(
            gameManager.boardSize.x / 2,
            gameManager.boardSize.y / 2
        );

        for (int i = 0; i < startingLength; i++)
        {
            Vector2Int position =
                startingPosition - new Vector2Int(i, 0);

            snakePositions.Add(position);
            CreateSegment();
        }

        UpdateSegmentPositions();

        initialized = true;
    }

    void OnDestroy()
    {
        foreach (GameObject segment in snakeSegments)
        {
            if (segment != null)
                Destroy(segment);
        }
    }
}
