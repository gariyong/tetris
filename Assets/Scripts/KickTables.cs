using System.Collections.Generic;
using UnityEngine;

// SRS 월킥 테이블 (TetrisWiki 기준, y 위쪽 +)
// 회전 후 그 자리가 막혀 있으면 이 오프셋들을 순서대로 시험해서 처음 들어가는 곳으로 이동
// key: (fromState, toState) — 0 = spawn, 1 = R, 2 = 180, 3 = L
public static class KickTables
{
    public static readonly Dictionary<(int, int), Vector2Int[]> JLSTZ = new Dictionary<(int, int), Vector2Int[]>
    {
        // 시계방향
        { (0, 1), new[] { new Vector2Int(0,0), new Vector2Int(-1,0), new Vector2Int(-1,1),  new Vector2Int(0,-2), new Vector2Int(-1,-2) } },
        { (1, 2), new[] { new Vector2Int(0,0), new Vector2Int(1,0),  new Vector2Int(1,-1),  new Vector2Int(0,2),  new Vector2Int(1,2)   } },
        { (2, 3), new[] { new Vector2Int(0,0), new Vector2Int(1,0),  new Vector2Int(1,1),   new Vector2Int(0,-2), new Vector2Int(1,-2)  } },
        { (3, 0), new[] { new Vector2Int(0,0), new Vector2Int(-1,0), new Vector2Int(-1,-1), new Vector2Int(0,2),  new Vector2Int(-1,2)  } },
        // 반시계방향
        { (1, 0), new[] { new Vector2Int(0,0), new Vector2Int(1,0),  new Vector2Int(1,-1),  new Vector2Int(0,2),  new Vector2Int(1,2)   } },
        { (2, 1), new[] { new Vector2Int(0,0), new Vector2Int(-1,0), new Vector2Int(-1,1),  new Vector2Int(0,-2), new Vector2Int(-1,-2) } },
        { (3, 2), new[] { new Vector2Int(0,0), new Vector2Int(-1,0), new Vector2Int(-1,-1), new Vector2Int(0,2),  new Vector2Int(-1,2)  } },
        { (0, 3), new[] { new Vector2Int(0,0), new Vector2Int(1,0),  new Vector2Int(1,1),   new Vector2Int(0,-2), new Vector2Int(1,-2)  } },
    };

    public static readonly Dictionary<(int, int), Vector2Int[]> I = new Dictionary<(int, int), Vector2Int[]>
    {
        // 시계방향
        { (0, 1), new[] { new Vector2Int(0,0), new Vector2Int(-2,0), new Vector2Int(1,0),  new Vector2Int(-2,-1), new Vector2Int(1,2)   } },
        { (1, 2), new[] { new Vector2Int(0,0), new Vector2Int(-1,0), new Vector2Int(2,0),  new Vector2Int(-1,2),  new Vector2Int(2,-1)  } },
        { (2, 3), new[] { new Vector2Int(0,0), new Vector2Int(2,0),  new Vector2Int(-1,0), new Vector2Int(2,1),   new Vector2Int(-1,-2) } },
        { (3, 0), new[] { new Vector2Int(0,0), new Vector2Int(1,0),  new Vector2Int(-2,0), new Vector2Int(1,-2),  new Vector2Int(-2,1)  } },
        // 반시계방향
        { (1, 0), new[] { new Vector2Int(0,0), new Vector2Int(2,0),  new Vector2Int(-1,0), new Vector2Int(2,1),   new Vector2Int(-1,-2) } },
        { (2, 1), new[] { new Vector2Int(0,0), new Vector2Int(1,0),  new Vector2Int(-2,0), new Vector2Int(1,-2),  new Vector2Int(-2,1)  } },
        { (3, 2), new[] { new Vector2Int(0,0), new Vector2Int(-2,0), new Vector2Int(1,0),  new Vector2Int(-2,-1), new Vector2Int(1,2)   } },
        { (0, 3), new[] { new Vector2Int(0,0), new Vector2Int(-1,0), new Vector2Int(2,0),  new Vector2Int(-1,2),  new Vector2Int(2,-1)  } },
    };
}