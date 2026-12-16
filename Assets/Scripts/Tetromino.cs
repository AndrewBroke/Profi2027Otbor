// Подключаем типы Unity.
using UnityEngine;

// Класс управляет падающей фигурой.
public class Tetromino : MonoBehaviour
{
    // Ссылка на поле.
    private Board board;
    // Ссылка на менеджер игры.
    private GameManager gameManager;
    // Позиция фигуры в сетке.
    private Vector2Int position;
    // Смещения клеток относительно позиции фигуры.
    private Vector2Int[] offsets;
    // Объекты клеток фигуры.
    private Transform[] cells;
    // Таймер падения.
    private float fallTimer;
    // Признак фиксации фигуры.
    private bool locked;
    // Признак квадратной фигуры.
    private bool isSquare;

    // Получаем данные при создании фигуры.
    public void Initialize(Board board, GameManager gameManager, Vector2Int position, Vector2Int[] offsets, Transform[] cells, bool isSquare)
    {
        // Сохраняем поле.
        this.board = board;
        // Сохраняем менеджер.
        this.gameManager = gameManager;
        // Сохраняем позицию.
        this.position = position;
        // Сохраняем смещения.
        this.offsets = offsets;
        // Сохраняем объекты клеток.
        this.cells = cells;
        // Запоминаем, является ли фигура квадратом.
        this.isSquare = isSquare;
        // Обновляем положение объектов.
        UpdateTransforms();
    }

    // Обрабатываем ввод и падение каждый кадр.
    private void Update()
    {
        // Не обрабатываем уже закреплённую фигуру.
        if (locked)
            // Выходим из метода.
            return;

        // Проверяем нажатие влево.
        if (Input.GetKeyDown(KeyCode.LeftArrow))
            // Пробуем переместиться влево.
            TryMove(Vector2Int.left);
        // Проверяем нажатие вправо.
        if (Input.GetKeyDown(KeyCode.RightArrow))
            // Пробуем переместиться вправо.
            TryMove(Vector2Int.right);
        // Проверяем нажатие вверх или W.
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
            // Пробуем повернуть фигуру.
            TryRotate();

        // Накапливаем прошедшее время.
        fallTimer += Time.deltaTime;
        // При удержании вниз ускоряем падение.
        float interval = Input.GetKey(KeyCode.DownArrow) ? 0.05f : gameManager.FallInterval;
        // Проверяем, настало ли время шага.
        if (fallTimer >= interval)
        {
            // Сбрасываем таймер.
            fallTimer = 0f;
            // Пробуем переместиться вниз.
            if (!TryMove(Vector2Int.down))
            {
                // Отмечаем фигуру закреплённой.
                locked = true;
                // Передаём фигуру полю для фиксации.
                board.LockFigure(this, position, offsets, cells);
                // Прекращаем обработку кадра.
                return;
            }
        }
        // Сообщаем менеджеру время до следующего шага.
        gameManager.SetTimeToNextStep(Mathf.Max(0f, interval - fallTimer));
    }

    // Пробуем переместить фигуру.
    private bool TryMove(Vector2Int direction)
    {
        // Вычисляем новую позицию.
        Vector2Int candidate = position + direction;
        // Проверяем, допустима ли она.
        if (!board.IsValid(candidate, offsets))
            // Отклоняем недопустимое перемещение.
            return false;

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
        if (!board.IsValid(position, rotated))
            // Отклоняем недопустимый поворот.
            return;

        // Применяем новые смещения.
        offsets = rotated;
        // Обновляем положение клеток.
        UpdateTransforms();
    }

    // Обновляем координаты объектов фигуры.
    private void UpdateTransforms()
    {
        // Устанавливаем позицию родительского объекта.
        transform.position = new Vector3(position.x, position.y, 0);
        // Перебираем клетки.
        for (int i = 0; i < offsets.Length; i++)
            // Устанавливаем локальную позицию каждой клетки.
            cells[i].localPosition = new Vector3(offsets[i].x, offsets[i].y, 0);
    }
}
