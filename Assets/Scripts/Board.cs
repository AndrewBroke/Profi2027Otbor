using UnityEngine;

public class Board : MonoBehaviour
{
    public GameObject cellPrefab;

    private readonly Transform[,] grid = new Transform[10, 20];
    [SerializeField] private GameManager gameManager;

    Tetromino currentFigure;

    public void LockFigure(Tetromino figure, Vector2Int position, Vector2Int[] offsets)
    {
        foreach (Vector2Int offset in offsets)
        {
            Vector2Int cellPosition = position + offset;
            if (cellPosition.y >= 20)
            {
                Destroy(figure.gameObject);
                EndGame();
                return;
            }
        }
        for (int i = 0; i < offsets.Length; i++)
        {
            Vector2Int cellPosition = position + offsets[i];
            grid[cellPosition.x, cellPosition.y] = figure.transform.GetChild(i);
        }
        figure.enabled = false;
        int cleared = ClearLines();
        gameManager.AddLines(cleared);
        CreateFigure();
    }
    
    public int ClearLines()
    {
        int cleared = 0;
        for (int y = 19; y >= 0; y--)
        {
            bool full = true;
            for (int x = 0; x < 10; x++)
            {
                if (grid[x, y] == null)
                {
                    full = false; break;
                }
            }
            if (!full) continue;

            for (int x = 0; x < 10; x++)
            {
                //DesignerCategoryAttribute(grid[x, y],GameObject);
                Destroy(grid[x,y].gameObject);
                grid[x, y] = null;
            }

            for (int above = y + 1; above < 20; above++)
            {
                for (int x = 0; x < 10; x++)
                {
                    grid[x, above - 1] = grid[x, above];

                    grid[x, above] = null;
                    if (grid[x, above - 1] != null)
                    {
                        grid[x, above - 1].position += Vector3.down;
                    }
                }
            cleared++;
            }
        }
        return cleared;
    }
    
    public void EndGame()
    {
        gameManager.EndGame();
    }

    public bool IsValidPosition(Vector2Int position, Vector2Int[] offsets)
    {
        foreach (Vector2Int offset in offsets)
        {
            Vector2Int cell = position + offset;
            if (cell.x < 0 || cell.x >= 10 || cell.y < 0) return false;
            if (cell.y < 20 && grid[cell.x, cell.y] != null) return false;
        }
        return true;
    }

    public void StartGame()
    {
        CreateFigure();
    }

    void CreateFigure()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
}
