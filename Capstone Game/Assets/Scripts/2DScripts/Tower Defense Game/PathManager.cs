
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class PathManager : MonoBehaviour
{
    public Tilemap pathTilemap;
    public Transform startPoint;
    public Transform endPoint;

    public List<Vector3> pathPoints = new List<Vector3>();

    private Vector3Int[] directions =
    {
        Vector3Int.up,
        Vector3Int.down,
        Vector3Int.left,
        Vector3Int.right
    };

    void Awake()
    {
        GeneratePath();
    }

    public void GeneratePath()
    {
        pathPoints.Clear();

        Vector3Int start = pathTilemap.WorldToCell(startPoint.position);
        Vector3Int end = pathTilemap.WorldToCell(endPoint.position);

        Queue<Vector3Int> queue = new Queue<Vector3Int>();

        Dictionary<Vector3Int, Vector3Int> previous =
            new Dictionary<Vector3Int, Vector3Int>();

        queue.Enqueue(start);
        previous[start] = start;

        bool found = false;

        while (queue.Count > 0)
        {
            Vector3Int current = queue.Dequeue();

            if (current == end)
            {
                found = true;
                break;
            }

            foreach (Vector3Int direction in directions)
            {
                Vector3Int next = current + direction;

                if (!pathTilemap.HasTile(next))
                    continue;

                if (previous.ContainsKey(next))
                    continue;

                previous[next] = current;
                queue.Enqueue(next);
            }
        }

        if (!found)
        {
            Debug.LogError("No connected enemy path found!");
            return;
        }

        List<Vector3Int> cells = new List<Vector3Int>();

        Vector3Int position = end;

        while (position != start)
        {
            cells.Add(position);
            position = previous[position];
        }

        cells.Add(start);
        cells.Reverse();

        foreach (Vector3Int cell in cells)
        {
            pathPoints.Add(pathTilemap.GetCellCenterWorld(cell));
        }

        Debug.Log("Enemy path generated: " + pathPoints.Count + " points.");
    }
}
