using UnityEngine;

public class TetrominoData
{
    public static int Count => Shapes.GetLength(0);
    private const float lightenAmount = 0.4f;

    // SRS(Super Rotation System, TetrisWiki) 기준 모양 데이터
    // [피스 인덱스, 회전상태, 셀 인덱스] -> 회전축 기준 상대좌표 (x 오른쪽 +, y 위쪽 +)
    // 회전상태: 0 = spawn, 1 = R(시계 1번), 2 = 180, 3 = L(반시계 1번)
    //   → 상태 번호가 1 늘어날 때마다 시계방향 90도 회전 (x, y) -> (y, -x)
    //
    // 회전축
    //   J L S T Z : 3x3 박스의 정중앙 = (0,0) 칸. 모든 상태에 (0,0)이 들어 있음
    //   I         : 4x4 박스의 정중앙 = 칸 사이의 점 (0.5, 0.5) → (x, y) -> (y, 1 - x)
    //   O         : 회전 안 함 (4상태 모두 같음)
    public static readonly Vector2Int[,,] Shapes = new Vector2Int[7, 4, 4]
    {
        // O
        //  . X X
        //  . X X      (0,0)이 왼쪽 아래 칸
        {
            { new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(0,1), new Vector2Int(1,1) },
            { new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(0,1), new Vector2Int(1,1) },
            { new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(0,1), new Vector2Int(1,1) },
            { new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(0,1), new Vector2Int(1,1) },
        },
        // I (4x4 박스, x -1~2, y -1~2)
        //  0: . . . .    R: . . X .    2: . . . .    L: . X . .
        //     X X X X       . . X .       . . . .       . X . .
        //     . . . .       . . X .       X X X X       . X . .
        //     . . . .       . . X .       . . . .       . X . .
        {
            { new Vector2Int(-1,1), new Vector2Int(0,1), new Vector2Int(1,1), new Vector2Int(2,1) },
            { new Vector2Int(1,2),  new Vector2Int(1,1), new Vector2Int(1,0), new Vector2Int(1,-1) },
            { new Vector2Int(-1,0), new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(2,0) },
            { new Vector2Int(0,2),  new Vector2Int(0,1), new Vector2Int(0,0), new Vector2Int(0,-1) },
        },
        // T
        //  0: . X .    R: . X .    2: . . .    L: . X .
        //     X X X       . X X       X X X       X X .
        //     . . .       . X .       . X .       . X .
        {
            { new Vector2Int(0,0), new Vector2Int(-1,0), new Vector2Int(1,0),  new Vector2Int(0,1) },
            { new Vector2Int(0,0), new Vector2Int(0,1),  new Vector2Int(0,-1), new Vector2Int(1,0) },
            { new Vector2Int(0,0), new Vector2Int(1,0),  new Vector2Int(-1,0), new Vector2Int(0,-1) },
            { new Vector2Int(0,0), new Vector2Int(0,-1), new Vector2Int(0,1),  new Vector2Int(-1,0) },
        },
        // S (기존 데이터는 S와 Z가 서로 뒤바뀌어 있었음 → 수정)
        //  0: . X X    R: . X .    2: . . .    L: X . .
        //     X X .       . X X       . X X       X X .
        //     . . .       . . X       X X .       . X .
        {
            { new Vector2Int(0,0), new Vector2Int(-1,0), new Vector2Int(0,1),  new Vector2Int(1,1) },
            { new Vector2Int(0,0), new Vector2Int(0,1),  new Vector2Int(1,0),  new Vector2Int(1,-1) },
            { new Vector2Int(0,0), new Vector2Int(1,0),  new Vector2Int(0,-1), new Vector2Int(-1,-1) },
            { new Vector2Int(0,0), new Vector2Int(0,-1), new Vector2Int(-1,0), new Vector2Int(-1,1) },
        },
        // Z
        //  0: X X .    R: . . X    2: . . .    L: . X .
        //     . X X       . X X       X X .       X X .
        //     . . .       . X .       . X X       X . .
        {
            { new Vector2Int(0,0), new Vector2Int(1,0),  new Vector2Int(-1,1), new Vector2Int(0,1) },
            { new Vector2Int(0,0), new Vector2Int(0,-1), new Vector2Int(1,1),  new Vector2Int(1,0) },
            { new Vector2Int(0,0), new Vector2Int(-1,0), new Vector2Int(1,-1), new Vector2Int(0,-1) },
            { new Vector2Int(0,0), new Vector2Int(0,1),  new Vector2Int(-1,-1),new Vector2Int(-1,0) },
        },
        // J
        //  0: X . .    R: . X X    2: . . .    L: . X .
        //     X X X       . X .       X X X       . X .
        //     . . .       . X .       . . X       X X .
        {
            { new Vector2Int(0,0), new Vector2Int(-1,0), new Vector2Int(1,0),  new Vector2Int(-1,1) },
            { new Vector2Int(0,0), new Vector2Int(0,1),  new Vector2Int(0,-1), new Vector2Int(1,1) },
            { new Vector2Int(0,0), new Vector2Int(1,0),  new Vector2Int(-1,0), new Vector2Int(1,-1) },
            { new Vector2Int(0,0), new Vector2Int(0,-1), new Vector2Int(0,1),  new Vector2Int(-1,-1) },
        },
        // L
        //  0: . . X    R: . X .    2: . . .    L: X X .
        //     X X X       . X .       X X X       . X .
        //     . . .       . X X       X . .       . X .
        {
            { new Vector2Int(0,0), new Vector2Int(-1,0), new Vector2Int(1,0),  new Vector2Int(1,1) },
            { new Vector2Int(0,0), new Vector2Int(0,1),  new Vector2Int(0,-1), new Vector2Int(1,-1) },
            { new Vector2Int(0,0), new Vector2Int(1,0),  new Vector2Int(-1,0), new Vector2Int(-1,-1) },
            { new Vector2Int(0,0), new Vector2Int(0,-1), new Vector2Int(0,1),  new Vector2Int(-1,1) },
        },
    };

    // 인덱스 순서: O, I, T, S, Z, J, L (가이드라인 색)
    public static readonly Color[] colors = new Color[]
    {
        Color.Lerp(Color.yellow, Color.white, lightenAmount),               // O
        Color.Lerp(Color.cyan, Color.white, lightenAmount),                 // I
        Color.Lerp(new Color(0.6f, 0f, 0.8f), Color.white, lightenAmount),  // T (purple)
        Color.Lerp(Color.green, Color.white, lightenAmount),                // S
        Color.Lerp(Color.red, Color.white, lightenAmount),                  // Z
        Color.Lerp(Color.blue, Color.white, lightenAmount),                 // J
        Color.Lerp(new Color(1f, 0.5f, 0f), Color.white, lightenAmount),    // L (orange)
    };
}