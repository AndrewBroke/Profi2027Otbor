using UnityEngine;


public class TetrominoDefinitions : MonoBehaviour
{
    static Vector2Int [][] shapes =
    {
        //фигура I
        new[] {new Vector2Int(-1, -1), new Vector2Int(0, -1),new Vector2Int(1, -1), new Vector2Int(2, -1)},
        //фигура O
        new[] {new Vector2Int(0, -1), new Vector2Int(1, -1),new Vector2Int(0, 0), new Vector2Int(1, 0)},
        //фигура T
        new[] {new Vector2Int(-1, -1), new Vector2Int(0, -1),new Vector2Int(1, -1), new Vector2Int(0, 0)},
        //фигура S
        new[] {new Vector2Int(-1, -1), new Vector2Int(0, -1),new Vector2Int(0, 0), new Vector2Int(1, 0)},
        //фигура Z
        new[] {new Vector2Int(-1, 0), new Vector2Int(0, 0),new Vector2Int(0, -1), new Vector2Int(1, -1)},
        //фигура J
        new[] {new Vector2Int(-1, 0), new Vector2Int(-1, -1),new Vector2Int(0, -1), new Vector2Int(1, -1)},
        //фигура L
        new[] {new Vector2Int(-1, 0), new Vector2Int(-1, -1),new Vector2Int(0, -1), new Vector2Int(1, -1)}
    };

    static Color[] colors =
    {
        Color.cyan, Color.yellow, Color.magenta, Color.green, Color.red, Color.blue, Color.white    
    };

    public static Vector2Int[] GetFigure(int index)
    {
        return shapes[index];
    }

    public static Color GetColor(int index)
    {
        return colors[index];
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
