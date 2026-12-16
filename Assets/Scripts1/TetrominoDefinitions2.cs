using UnityEngine;

public static class TetrominoDefinitions2
{

    static Vector2Int[][] shapes =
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

    // Цвета
    static Color[] colors =
    {
        // Цвета фигур I, O, T и S.
        Color.cyan, Color.yellow, Color.magenta, Color.green,
        // Цвета фигур Z, J и L.
        Color.red, Color.blue, Color.white
    };

    public static Vector2Int[] GetFigure(int index)
    {
        return shapes[index];
    }

    public static Color GetColor(int index)
    {
        return colors[index];
    }
}
