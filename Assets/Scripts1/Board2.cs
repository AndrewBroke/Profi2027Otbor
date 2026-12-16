using UnityEngine;

public class Board2 : MonoBehaviour
{

    // Префаб клетки
    public GameObject cellPrefab;

    // Двумерный Массив закреплённых клеток: null означает пустую ячейку.
    private readonly Transform[,] grid = new Transform[10, 20];

    // Ссылка на менеджер игры.
    [SerializeField] private GameManager2 gameManager;

    // Текущая фигура
    Tetromino2 currentFigure;

    public void StartGame()
    {
        // Создаём первую фигуру.
        CreateFigure();
    }

    // Создаём новую фигуру.
    public void CreateFigure()
    {
        // Случайно выбираем форму.
        int shape = Random.Range(0, 7);
        // Получаем фигуру
        Vector2Int[] figure = TetrominoDefinitions2.GetFigure(shape);
        // Задаём позицию появления сверху по центру.
        Vector2Int spawnPosition = new Vector2Int(4, 20);

        // Проверяем, свободна ли позиция появления.
        if (!IsValidPosition(spawnPosition, figure))
        {
            // Завершаем игру при занятой позиции.
            EndGame();
            // Прекращаем создание фигуры.
            return;
        }

        // Создаём родительский объект фигуры.
        GameObject figureParent = new GameObject("Tetromino");
        // Ставим в нужное место
        figureParent.transform.position = new Vector3(spawnPosition.x, spawnPosition.y, 0);
        // Добавляем компонент управления.
        currentFigure = figureParent.AddComponent<Tetromino2>();

        for (int i = 0; i < figure.Length; i++)
        {
            // Спавним клетки в родителе
            GameObject cell = Instantiate(cellPrefab, figureParent.transform);
            // Ставим нужные координаты
            cell.transform.localPosition = new Vector3(figure[i].x, figure[i].y);

            // Ставим цвет
            cell.GetComponent<SpriteRenderer>().color = TetrominoDefinitions2.GetColor(shape);
        }

        // Передаём поле, тип фигуры, позицию и координаты её клеток.
        currentFigure.Initialize(this, gameManager, shape == 1, spawnPosition, figure);
    }

    // Закрепляем фигуру
    public void LockFigure(Tetromino2 figure, Vector2Int position, Vector2Int[] offsets)
    {
        // Сначала проверяем, что все клетки помещаются внутри поля.
        foreach (Vector2Int offset in offsets)
        {
            Vector2Int cellPosition = position + offset;

            if (cellPosition.y >= 20)
            {
                // Фигура остановилась частично над полем.
                Destroy(figure.gameObject);
                EndGame();
                return;
            }
        }

        // Записываем клетки остановившейся фигуры в игровое поле.
        for (int i = 0; i < offsets.Length; i++)
        {
            Vector2Int cellPosition = position + offsets[i];

            grid[cellPosition.x, cellPosition.y] =
                figure.transform.GetChild(i);
        }

        // Фигура больше не обрабатывает управление.
        figure.enabled = false;

        // Очищаем линии
        int cleared = ClearLines();
        gameManager.AddLines(cleared);

        // После закрепления сразу создаём следующую фигуру.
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
            {
                // При пустой клетке прекращаем проверку ряда.
                if (grid[x, y] == null) 
                { 
                    full = false; break; 
                }
            }
                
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
                    {
                        // Сдвигаем её объект вниз.
                        grid[x, above - 1].position += Vector3.down;
                    }
                        
                }
            // Увеличиваем счётчик удалённых линий.
            cleared++;
        }
        // Возвращаем число удалённых линий.
        return cleared;
    }

    // Завершаем игру
    private void EndGame()
    {
        gameManager.EndGame();
    }

    // Проверяем допустимость положения фигуры.
    public bool IsValidPosition(Vector2Int position, Vector2Int[] offsets)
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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
