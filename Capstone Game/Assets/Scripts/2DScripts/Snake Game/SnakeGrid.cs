
using UnityEngine;

public class SnakeGrid : MonoBehaviour
{
    public SnakeGameManager gameManager;

    public Color gridColor = new Color(0.3f, 0.3f, 0.3f, 1f);
    public float lineThickness = 0.025f;

    void Start()
    {
        if (gameManager == null)
        {
            Debug.LogError("SnakeGrid is missing its GameManager!");
            return;
        }

        CreateGrid();
    }

    void CreateGrid()
    {
        int width = gameManager.boardSize.x;
        int height = gameManager.boardSize.y;
        float cell = gameManager.cellSize;

        float left = gameManager.boardOrigin.x - cell / 2f;
        float bottom = gameManager.boardOrigin.y - cell / 2f;

        float boardWidth = width * cell;
        float boardHeight = height * cell;

        // Vertical lines
        for (int x = 0; x <= width; x++)
        {
            float xPos = left + x * cell;

            CreateLine(
                new Vector3(xPos, bottom + boardHeight / 2f, -0.1f),
                new Vector3(lineThickness, boardHeight, 1f)
            );
        }

        // Horizontal lines
        for (int y = 0; y <= height; y++)
        {
            float yPos = bottom + y * cell;

            CreateLine(
                new Vector3(left + boardWidth / 2f, yPos, -0.1f),
                new Vector3(boardWidth, lineThickness, 1f)
            );
        }
    }

    void CreateLine(Vector3 position, Vector3 scale)
    {
        GameObject line = new GameObject("Grid Line");

        line.transform.SetParent(transform, true);
        line.transform.position = position;
        line.transform.rotation = Quaternion.identity;
        line.transform.localScale = scale;

        line.layer = gameObject.layer;

        SpriteRenderer renderer = line.AddComponent<SpriteRenderer>();

        Texture2D texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();

        renderer.sprite = Sprite.Create(
            texture,
            new Rect(0, 0, 1, 1),
            new Vector2(0.5f, 0.5f),
            1f
        );

        renderer.color = gridColor;
        renderer.sortingOrder = 5;
    }
}
