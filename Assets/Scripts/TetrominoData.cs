using UnityEngine;

public class TetrominoData
{
    public static int Count => Shapes.GetLength(0);

    public static readonly Vector2Int[,] Shapes = new Vector2Int[,]
    {
        // O
        {
        new Vector2Int(0, 0), 
        new Vector2Int(1, 0), 
        new Vector2Int(0, 1), 
        new Vector2Int(1, 1)
        },

        // I
        {
            new Vector2Int(0, 0),
            new Vector2Int(-1, 0),
            new Vector2Int(1, 0),
            new Vector2Int(2, 0)
        },

        // T
        {
            new Vector2Int(0, 0),
            new Vector2Int(-1, 0),
            new Vector2Int(1, 0),
            new Vector2Int(0, 1)
        },

        // S
        {
            new Vector2Int(0, 0),
            new Vector2Int(1, 0),
            new Vector2Int(-1, 1),
            new Vector2Int(0, 1)
        },

        // z
        {
            new Vector2Int(0, 0),
            new Vector2Int(-1, 0),
            new Vector2Int(0, 1),
            new Vector2Int(1, 1)
        },

        // J
        {
            new Vector2Int(0, 0),
            new Vector2Int(-1, 0),
            new Vector2Int(1, 0),
            new Vector2Int(-1, 1)
        },

        // L
        {
            new Vector2Int(0, 0),
            new Vector2Int(-1, 0),
            new Vector2Int(1, 0),
            new Vector2Int(1, 1)
        }
    };

    public static readonly Color[] colors = new Color[]
    {
        Color.yellow,                     // O
        Color.cyan,                       // I
        Color.purple,                     // T
        Color.green,                      // S
        Color.red,                        // Z
        Color.blue,                       // J
        Color.orange                      // L 
    };
}
