// Подключаем типы Unity.
using UnityEngine;

// Класс управляет игровым полем.
public class Board : MonoBehaviour
{
    // Префаб клетки из Inspector.
    public GameObject cellPrefab;
    // Массив закреплённых клеток: null означает пустую ячейку.
    private readonly Transform[,] grid = new Transform[10, 20];
    // Признак окончания игры.
    private bool gameOver;
    // Признак запуска игры.
    private bool started;
    // Ссылка на менеджер игры.
    private GameManager gameManager;

    // Метод вызывается при создании объекта.
    private void Awake()
    {
        // Получаем менеджер с того же объекта.
        gameManager = GetComponent<GameManager>();
    }

    // Запускаем игру.
    public void StartGame()
    {
        // Запоминаем, что игра началась.
        started = true;
        // Создаём первую фигуру.
        CreateFigure();
    }

    // Создаём новую фигуру.
    private void CreateFigure()
    {
        // Случайно выбираем форму.
        int shape = Random.Range(0, TetrominoDefinitions.Count);
        // Получаем копию её координат.
        Vector2Int[] cells = TetrominoDefinitions.GetCells(shape);

        // Задаём позицию появления сверху по центру.
        Vector2Int spawnPosition = new Vector2Int(4, 20);
        // Проверяем, свободна ли позиция появления.
        if (!IsValid(spawnPosition, cells))
        {
            // Завершаем игру при занятой позиции.
            EndGame();
            // Прекращаем создание фигуры.
            return;
        }

        // Создаём родительский объект фигуры.
        GameObject figure = new GameObject("Tetromino");
        // Добавляем компонент управления.
        Tetromino tetromino = figure.AddComponent<Tetromino>();
        // Создаём массив ссылок на клетки.
        Transform[] cellTransforms = new Transform[cells.Length];
        // Перебираем координаты клеток.
        for (int i = 0; i < cells.Length; i++)
        {
            // Создаём клетку дочерним объектом фигуры.
            cellTransforms[i] = Instantiate(cellPrefab, figure.transform).transform;
            // Назначаем клетке цвет выбранной формы.
            cellTransforms[i].GetComponent<SpriteRenderer>().color = TetrominoDefinitions.GetColor(shape);
        }

        // Передаём фигуре её данные; индекс 1 обозначает квадрат.
        tetromino.Initialize(this, gameManager, spawnPosition, cells, cellTransforms, shape == 1);
    }

    // Закрепляем остановившуюся фигуру.
    public void LockFigure(Tetromino figure, Vector2Int position, Vector2Int[] offsets, Transform[] cells)
    {
        // Проверяем каждое смещение.
        foreach (Vector2Int offset in offsets)
        {
            // Проверяем, не находится ли клетка над полем.
            if ((position + offset).y >= 20)
            {
                // Удаляем фигуру.
                Destroy(figure.gameObject);
                // Завершаем игру.
                EndGame();
                // Прекращаем фиксацию.
                return;
            }
        }

        // Перебираем клетки фигуры.
        for (int i = 0; i < offsets.Length; i++)
        {
            // Находим координаты клетки на поле.
            Vector2Int cell = position + offsets[i];
            // Записываем клетку в массив.
            grid[cell.x, cell.y] = cells[i];
            // Отсоединяем клетку, сохраняя её мировые координаты.
            cells[i].SetParent(null, true);
        }

        // Удаляем пустой объект фигуры.
        Destroy(figure.gameObject);
        // Удаляем заполненные линии и начисляем очки.
        gameManager.AddClearedLines(ClearLines());
        // Создаём следующую фигуру.
        CreateFigure();
    }

    // Удаляем заполненные линии и возвращаем их количество.
    private int ClearLines()
    {
        // Счётчик удалённых линий.
        int cleared = 0;
        // Проверяем ряды сверху вниз.
        for (int y = 19; y >= 0; y--)
        {
            // Считаем ряд заполненным до обнаружения пустой клетки.
            bool full = true;
            // Перебираем клетки ряда.
            for (int x = 0; x < 10; x++)
                // При пустой клетке прекращаем проверку ряда.
                if (grid[x, y] == null) { full = false; break; }
            // Пропускаем незаполненный ряд.
            if (!full) continue;

            // Перебираем клетки заполненного ряда.
            for (int x = 0; x < 10; x++)
            {
                // Удаляем объект клетки.
                Destroy(grid[x, y].gameObject);
                // Очищаем ячейку массива.
                grid[x, y] = null;
            }
            // Перебираем ряды выше удалённого.
            for (int above = y + 1; above < 20; above++)
                // Перебираем клетки каждого ряда.
                for (int x = 0; x < 10; x++)
                {
                    // Переносим ссылку на ряд ниже.
                    grid[x, above - 1] = grid[x, above];
                    // Очищаем прежнюю ячейку.
                    grid[x, above] = null;
                    // Проверяем наличие перенесённой клетки.
                    if (grid[x, above - 1] != null)
                        // Сдвигаем её объект вниз.
                        grid[x, above - 1].position += Vector3.down;
                }
            // Увеличиваем счётчик удалённых линий.
            cleared++;
        }
        // Возвращаем число удалённых линий.
        return cleared;
    }

    // Завершаем игру.
    private void EndGame()
    {
        // Запоминаем конец игры.
        gameOver = true;
        // Сообщаем менеджеру об окончании.
        gameManager.EndGame();
        // Выводим сообщение в консоль.
        Debug.Log("Game Over", this);
    }

    // Проверяем допустимость положения фигуры.
    public bool IsValid(Vector2Int position, Vector2Int[] offsets)
    {
        // Перебираем её клетки.
        foreach (Vector2Int offset in offsets)
        {
            // Вычисляем координаты клетки.
            Vector2Int cell = position + offset;
            // Проверяем боковые и нижнюю границы.
            if (cell.x < 0 || cell.x >= 10 || cell.y < 0)
                // Отклоняем недопустимую позицию.
                return false;
            // Внутри поля проверяем занятость; выше поля массив не индексируем.
            if (cell.y < 20 && grid[cell.x, cell.y] != null)
                // Отклоняем занятую позицию.
                return false;
        }

        // Все клетки расположены допустимо.
        return true;
    }
}
