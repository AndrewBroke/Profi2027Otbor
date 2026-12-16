using System.Collections;
using System.Numerics;
using UnityEngine;

public class Tetromino : MonoBehaviour
{
    private Board board;
    private GameManager gameManager;
    private Vector2Int position;
    private Vector2Int[] offsets;
    private bool isSquare;

    public void Initialize(Board sceneBoard, GameManager sceneGameManager, bool isFigureSquare, Vector2Int figPos, Vector2Int[] figOffsets)
    {
        board = sceneBoard;
        isSquare = isFigureSquare;
        position = figPos;
        offsets = figOffsets;
        gameManager = sceneGameManager;

        StartCoroutine("Fall");
    }

    private IEnumerator Fall()
    {
        while (true)
        {
            if (Input.GetKey(KeyCode.DownArrow))
            {
                yield return new WaitForSeconds(0.05f);
            }
            else
            {
                yield return new WaitForSeconds(gameManager, FallInterval);
            }
            

            if (!TryMove(Vector2Int.down))
            {
                board.LockFigure(this.position, offsets);
                yield break;
            }
        }
    }

    public void CreateFigure()
    {
        int shape = Random.Range(0, 7);
        Vector2Int[] figure = TetrominoDefinitions.GetFigure(shape);
        Vector2Int spawnPosition = new Vector2Int(4, 20);

        if (!IsValidPosition(spawnPosition, figure))
        {
            EndGame();
            return;
        }

        GameObject figureParent = new GameObject("Tetromino");
        figureParent.transform.position = new Vector3(spawnPosition.x, spawnPosition.y, 0);
        currentFigure = figureParent.AddComponent<Tetromino>();

        for (int i = 0; i < figure.Length; i++)
        {
            GameObject cell = Instantiate(cellPrefab, figureParent.transform);
            cell.transform.localPosition = new Vector3(figure[i].x, figure[i].y);
            cell.GetComponent<SpriteRenderer>().color = TetrominoDefinitions.GetColor(shape);
        }

        currentFigure.Initialize(this, gameManager, shape == 1, spawnPosition, figure);
    }

    private void UpdateTransforms()
    {
        transform.position = new Vector3(position.x, position.y, 0);
        for (int i = 0; i < offsets.Length; i++)
        {
            transform.GetChild(i).localPosition = new Vector3(offsets[i].x, offsets[i].y, 0);
        }
    }

    private bool TryMove(Vector2Int direction)
    {
        Vector2Int candidate = position + direction;
        if (!Board.IsValidPosition(candidate, offsets))
        {
            return false;
        }
        position = candidate;
        UpdateTransforms();
        return true;
    }

    private void TryRotate()
    {
        if (isSquare) return;
        Vector2Int[] rotated = new Vector2Int[offsets.Length];
        for (int i = 0; i < offsets.Length; i++)
            rotated[i] = new Vector2Int(-offsets[i].y, offsets[i].x);
        if (!board.IsValidPosition(position, rotated)) return;
        offsets = rotated;
        UpdateTransforms();
    }


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        TryMove(Vector2Int.left);

        if(Input.GetKeyDown(KeyCode.RightArrow))
        TryMove(Vector2Int.right);

        if(Input.GetKeyDown(KeyCode.DownArrow))
        TryMove(Vector2Int.down);

        if(Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.w))
        TryMove(Vector2Int.down);
    }
}
