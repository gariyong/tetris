using UnityEngine;

public class TetrominoData
{
    public static int Count => Shapes.GetLength(0);
    private const float lightenAmount = 0.4f;

    // [피스 인덱스, 회전상태(0=spawn,1=R,2=180,3=L), 셀 인덱스] -> 피벗/기준점 기준 상대좌표
    public static readonly Vector2Int[,,] Shapes = new Vector2Int[7, 4, 4]
    {
        // O
        {
            { new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(0,1), new Vector2Int(1,1) },
            { new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(0,1), new Vector2Int(1,1) },
            { new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(0,1), new Vector2Int(1,1) },
            { new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(0,1), new Vector2Int(1,1) },
        },
        // I
        {
            { new Vector2Int(-1,1), new Vector2Int(0,1), new Vector2Int(1,1), new Vector2Int(2,1) },
            { new Vector2Int(1,2),  new Vector2Int(1,1), new Vector2Int(1,0), new Vector2Int(1,-1) },
            { new Vector2Int(-1,0), new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(2,0) },
            { new Vector2Int(0,2),  new Vector2Int(0,1), new Vector2Int(0,0), new Vector2Int(0,-1) },
        },
        // T
        {
            { new Vector2Int(0,0), new Vector2Int(-1,0), new Vector2Int(1,0),  new Vector2Int(0,1) },
            { new Vector2Int(0,0), new Vector2Int(0,1),  new Vector2Int(0,-1), new Vector2Int(1,0) },
            { new Vector2Int(0,0), new Vector2Int(1,0),  new Vector2Int(-1,0), new Vector2Int(0,-1) },
            { new Vector2Int(0,0), new Vector2Int(0,-1), new Vector2Int(0,1),  new Vector2Int(-1,0) },
        },
        // S
        {
            { new Vector2Int(0,0), new Vector2Int(1,0),  new Vector2Int(-1,1), new Vector2Int(0,1) },   // 0 (변경 없음)
            { new Vector2Int(0,0), new Vector2Int(0,-1), new Vector2Int(1,1),  new Vector2Int(1,0) },   // R (수정됨)
            { new Vector2Int(0,0), new Vector2Int(-1,0), new Vector2Int(1,-1), new Vector2Int(0,-1) },  // 2 (변경 없음)
            { new Vector2Int(0,0), new Vector2Int(0,1),  new Vector2Int(-1,-1),new Vector2Int(-1,0) },  // L (수정됨)
        },
        // Z
        {
            { new Vector2Int(0,0), new Vector2Int(-1,0), new Vector2Int(0,1),  new Vector2Int(1,1) },   // 0 (변경 없음)
            { new Vector2Int(0,0), new Vector2Int(0,1),  new Vector2Int(1,0),  new Vector2Int(1,-1) },  // R (수정됨)
            { new Vector2Int(0,0), new Vector2Int(1,0),  new Vector2Int(0,-1), new Vector2Int(-1,-1) }, // 2 (변경 없음)
            { new Vector2Int(0,0), new Vector2Int(0,-1), new Vector2Int(-1,0), new Vector2Int(-1,1) },  // L (수정됨)
        },
        // J
        {
            { new Vector2Int(0,0), new Vector2Int(-1,0), new Vector2Int(1,0),  new Vector2Int(-1,1) },
            { new Vector2Int(0,0), new Vector2Int(0,1),  new Vector2Int(0,-1), new Vector2Int(1,1) },
            { new Vector2Int(0,0), new Vector2Int(1,0),  new Vector2Int(-1,0), new Vector2Int(1,-1) },
            { new Vector2Int(0,0), new Vector2Int(0,-1), new Vector2Int(0,1),  new Vector2Int(-1,-1) },
        },
        // L
        {
            { new Vector2Int(0,0), new Vector2Int(-1,0), new Vector2Int(1,0),  new Vector2Int(1,1) },
            { new Vector2Int(0,0), new Vector2Int(0,1),  new Vector2Int(0,-1), new Vector2Int(1,-1) },
            { new Vector2Int(0,0), new Vector2Int(1,0),  new Vector2Int(-1,0), new Vector2Int(-1,-1) },
            { new Vector2Int(0,0), new Vector2Int(0,-1), new Vector2Int(0,1),  new Vector2Int(-1,1) },
        },
    };

    public static readonly Color[] colors = new Color[]
    {
        Color.Lerp(Color.yellow, Color.white, lightenAmount),
        Color.Lerp(Color.cyan, Color.white, lightenAmount),
        Color.Lerp(new Color(0.6f, 0f, 0.8f), Color.white, lightenAmount),  // T (purple → 직접 정의)
        Color.Lerp(Color.green, Color.white, lightenAmount),
        Color.Lerp(Color.red, Color.white, lightenAmount),
        Color.Lerp(Color.blue, Color.white, lightenAmount),
        Color.Lerp(new Color(1f, 0.5f, 0f), Color.white, lightenAmount),   // L (orange → 직접 정의)
    };
}