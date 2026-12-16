using UnityEngine;
using System.Collections;

public class Tetromino2 : MonoBehaviour
{
    private Board2 board;
    private GameManager2 gameManager;
    // Хранит позицию всей фигуры
    private Vector2Int position;
    // Хранит координаты клеток фигуры
    private Vector2Int[] offsets;
    private bool isSquare;


    // Получаем данные фигуры после её создания.
    public void Initialize(Board2 sceneBoard, GameManager2 sceneGameManager, bool isFigureSquare, Vector2Int figPos, Vector2Int[] figOffsets)
    {
        board = sceneBoard;
        isSquare = isFigureSquare;
        position = figPos;
        offsets = figOffsets;
        gameManager = sceneGameManager;


        StartCoroutine("Fall"); // Включаем падение
    }

    // Пробуем переместить фигуру.
    private bool TryMove(Vector2Int direction)
    {
        // Вычисляем новую позицию.
        Vector2Int candidate = position + direction;
        // Проверяем, допустима ли она.
        if (!board.IsValidPosition(candidate, offsets))
        {
            // Отклоняем недопустимое перемещение.
            return false;
        }
        // Сохраняем новую позицию.
        position = candidate;
        // Обновляем положение объектов.
        UpdateTransforms();
        // Сообщаем об успешном перемещении.
        return true;
    }   

    // Пробуем повернуть фигуру.
    private void TryRotate()
    {
        // Квадрат не вращается.
        if (isSquare)
            // Выходим из метода.
            return;
        // Создаём массив повёрнутых смещений.
        Vector2Int[] rotated = new Vector2Int[offsets.Length];
        // Перебираем клетки.
        for (int i = 0; i < offsets.Length; i++)
            // Поворачиваем каждое смещение на 90 градусов.
            rotated[i] = new Vector2Int(-offsets[i].y, offsets[i].x);

        // Проверяем допустимость поворота.
        if (!board.IsValidPosition(position, rotated))
            // Отклоняем недопустимый поворот.
            return;

        // Применяем новые смещения.
        offsets = rotated;
        // Обновляем положение клеток.
        UpdateTransforms();
    }

    // Обновляем положение фигуры и её клеток.
    private void UpdateTransforms()
    {
       // Обновляем положение всей фигуры на поле.
        transform.position = new Vector3(position.x, position.y, 0);

        // Обновляем положение каждой клетки относительно фигуры.
        for (int i = 0; i < offsets.Length; i++)
        {
            // transform.GetChild(i) - получить дочерний элемент под номером i
            transform.GetChild(i).localPosition =
                new Vector3(offsets[i].x, offsets[i].y, 0);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Обработка движения по стрелкам
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        TryMove(Vector2Int.left);

        if (Input.GetKeyDown(KeyCode.RightArrow))
            TryMove(Vector2Int.right);
        
        if (Input.GetKeyDown(KeyCode.DownArrow))
            TryMove(Vector2Int.down);

        // Вращение
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
            TryRotate();

    }

    // Курутина падения
    private IEnumerator Fall()
    {
        while (true)
        {
            if(Input.GetKey(KeyCode.DownArrow))
            {
                yield return new WaitForSeconds(0.05f);
            }
            else
            {
                yield return new WaitForSeconds(gameManager.FallInterval);
            }
            

            if (!TryMove(Vector2Int.down))
            {
                // Позже здесь будет закрепление фигуры.
                board.LockFigure(this, position, offsets);
                yield break;
            }
        }
    }

}
