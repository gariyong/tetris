using System.Collections.Generic;
using UnityEngine;

public static class KickTables
{
    // key: (fromState, toState) — 반시계방향 전이만 존재: 1->0, 2->1, 3->2, 0->3
    public static readonly Dictionary<(int, int), Vector2Int[]> JLSTZ = new Dictionary<(int, int), Vector2Int[]>
    {
        { (1, 0), new[] { new Vector2Int(0,0), new Vector2Int(1,0),  new Vector2Int(1,-1),  new Vector2Int(0,2),  new Vector2Int(1,2)  } },
        { (2, 1), new[] { new Vector2Int(0,0), new Vector2Int(-1,0), new Vector2Int(-1,1),  new Vector2Int(0,-2), new Vector2Int(-1,-2) } },
        { (3, 2), new[] { new Vector2Int(0,0), new Vector2Int(-1,0), new Vector2Int(-1,-1), new Vector2Int(0,2),  new Vector2Int(-1,2) } },
        { (0, 3), new[] { new Vector2Int(0,0), new Vector2Int(1,0),  new Vector2Int(1,1),   new Vector2Int(0,-2), new Vector2Int(1,-2) } },
    };

    public static readonly Dictionary<(int, int), Vector2Int[]> I = new Dictionary<(int, int), Vector2Int[]>
    {
        { (1, 0), new[] { new Vector2Int(0,0), new Vector2Int(2,0),  new Vector2Int(-1,0), new Vector2Int(2,1),   new Vector2Int(-1,-2) } },
        { (2, 1), new[] { new Vector2Int(0,0), new Vector2Int(1,0),  new Vector2Int(-2,0), new Vector2Int(1,-2),  new Vector2Int(-2,1) } },
        { (3, 2), new[] { new Vector2Int(0,0), new Vector2Int(-2,0), new Vector2Int(1,0),  new Vector2Int(-2,-1), new Vector2Int(1,2)  } },
        { (0, 3), new[] { new Vector2Int(0,0), new Vector2Int(-1,0), new Vector2Int(2,0),  new Vector2Int(-1,2),  new Vector2Int(2,-1) } },
    };
}