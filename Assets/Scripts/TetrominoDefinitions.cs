// Подключаем типы Unity.
using UnityEngine;

// Класс хранит формы и цвета фигур.
public static class TetrominoDefinitions
{
    // Массивы координат клеток для семи форм.
    private static readonly Vector2Int[][] Shapes =
    {
        // Фигура I.
        new[] { new Vector2Int(-1, -1), new Vector2Int(0, -1), new Vector2Int(1, -1), new Vector2Int(2, -1) },
        // Фигура O.
        new[] { new Vector2Int(0, -1), new Vector2Int(1, -1), new Vector2Int(0, 0), new Vector2Int(1, 0) },
        // Фигура T.
        new[] { new Vector2Int(-1, -1), new Vector2Int(0, -1), new Vector2Int(1, -1), new Vector2Int(0, 0) },
        // Фигура S.
        new[] { new Vector2Int(-1, -1), new Vector2Int(0, -1), new Vector2Int(0, 0), new Vector2Int(1, 0) },
        // Фигура Z.
        new[] { new Vector2Int(-1, 0), new Vector2Int(0, 0), new Vector2Int(0, -1), new Vector2Int(1, -1) },
        // Фигура J.
        new[] { new Vector2Int(-1, 0), new Vector2Int(-1, -1), new Vector2Int(0, -1), new Vector2Int(1, -1) },
        // Фигура L.
        new[] { new Vector2Int(1, 0), new Vector2Int(-1, -1), new Vector2Int(0, -1), new Vector2Int(1, -1) }
    };

    // Цвета в том же порядке, что и формы.
    private static readonly Color[] Colors =
    {
        // Цвета фигур I, O, T и S.
        Color.cyan, Color.yellow, new Color(0.65f, 0.25f, 0.9f), Color.green,
        // Цвета фигур Z, J и L.
        Color.red, Color.blue, new Color(1f, 0.5f, 0f)
    };

    // Возвращаем количество форм.
    public static int Count => Shapes.Length;
    // Возвращаем копию координат выбранной формы.
    public static Vector2Int[] GetCells(int index) => (Vector2Int[])Shapes[index].Clone();
    // Возвращаем цвет выбранной формы.
    public static Color GetColor(int index) => Colors[index];
}
