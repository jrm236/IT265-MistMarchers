using UnityEngine;
using System.Collections.Generic;

public class GridManager : MonoBehaviour
{
    [Header("Grid Size Settings")]
    public int gridWidth = 6;
    public int gridHeight = 6;

    public float cellSize = 1f;

    [Header("Cell Prefab Settings")]
    public GridCell cellPrefab;
    private GridCell[,] cells;
    private Vector3 gridOrigin;

    private void Awake()
    {
        CreateGrid();
    }

    private void CreateGrid()
    {
        cells = new GridCell[gridWidth, gridHeight];
        gridOrigin = transform.position;

        gridOrigin.x -= (gridWidth - 1) * cellSize / 2f;
        gridOrigin.y -= (gridHeight - 1) * cellSize / 2f;

        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                Vector3 worldPosition = gridOrigin + new Vector3(x * cellSize, y * cellSize, 0);
                GridCell newCell = Instantiate(cellPrefab, worldPosition, Quaternion.identity, transform);

                newCell.Setup(new Vector2Int(x, y));
                cells[x, y] = newCell;
            }
        }
    }

    public GridCell GetCell(Vector2Int position)
    {
        if (position.x < 0 || position.x >= gridWidth || position.y < 0 || position.y >= gridHeight)
        {
            return null;
        }

        return cells[position.x, position.y];
    }

    public GridCell GetCellFromWorld(Vector3 worldPosition)
    {
        int x = Mathf.RoundToInt((worldPosition.x - gridOrigin.x) / cellSize);
        int y = Mathf.RoundToInt((worldPosition.y - gridOrigin.y) / cellSize);

        return GetCell(new Vector2Int(x, y));
    }

    public List<GridCell> GetReachableCells(GridCell startCell, int movementRange, UnitToken movingUnit)
    {
        List<GridCell> reachableCells = new List<GridCell>();
        Queue<GridCell> checkCells = new Queue<GridCell>();

        Dictionary<GridCell, int> distance = new Dictionary<GridCell, int>();
        checkCells.Enqueue(startCell);
        distance[startCell] = 0;

        while (checkCells.Count > 0)
        {
            GridCell currentCell = checkCells.Dequeue();
            reachableCells.Add(currentCell);
            int currentDistance = distance[currentCell];

            if (currentDistance >= movementRange)
            {
            continue;
            }

            Vector2Int[] directions = {Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right};

            foreach (Vector2Int direction in directions)
            {
                Vector2Int nextPosition = currentCell.gridPosition + direction;

                GridCell nextCell = GetCell(nextPosition);

                if (nextCell == null)
                {
                    continue;
                }

                if (!nextCell.IsAvailable(movingUnit))
                {
                    continue;
                }

                if (distance.ContainsKey(nextCell))
                {
                    continue;
                }

                distance[nextCell] = currentDistance + 1;

                checkCells.Enqueue(nextCell);
            }
        }

        return reachableCells;
    }

    public List<GridCell> GetAttackableCells(GridCell startCell, int attackRange)
    {
        List<GridCell> attackCells = new List<GridCell>();

        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                GridCell cell = cells[x,y];
                
                int distance = Mathf.Abs(cell.gridPosition.x - startCell.gridPosition.x) + Mathf.Abs(cell.gridPosition.y - startCell.gridPosition.y);

                if (distance > 0 && distance <= attackRange)
                {
                    attackCells.Add(cell);
                }
            }
        }

        return attackCells;
    }

    public List<GridCell> GetPlacementCells(PlayerID player)
    {
        List<GridCell> placementCells = new List<GridCell>();

        int placementRow;

        if (player == PlayerID.Player1)
        {
            placementRow = 0;
        }
        else
        {
            placementRow = gridHeight - 1;
        }

        for (int x = 0; x < gridWidth; x++)
        {
            GridCell cell = cells[x, placementRow];

            if (cell.occupyingUnit == null)
            {
                placementCells.Add(cell);
            }
        }

        return placementCells;
    }
}
