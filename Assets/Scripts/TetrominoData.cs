using UnityEngine;

public class TetrominoData
{
    public static int Count => Shapes.GetLength(0);
    private const float lightenAmount = 0.4f;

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
        Color.Lerp(Color.yellow, Color.white, lightenAmount),                     // O
        Color.Lerp(Color.cyan, Color.white, lightenAmount),                       // I
        Color.Lerp(Color.purple, Color.white, lightenAmount),                     // T
        Color.Lerp(Color.green, Color.white, lightenAmount),                      // S
        Color.Lerp(Color.red, Color.white, lightenAmount),                        // Z
        Color.Lerp(Color.blue, Color.white, lightenAmount),                       // J
        Color.Lerp(Color.orange, Color.white, lightenAmount),                     // L
    };
}
