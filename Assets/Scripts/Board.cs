using UnityEngine;

public class Board : MonoBehaviour
{
    public static Board Instance;

    public const int width = 10;
    public const int height = 20;

    // 0은 빈칸
    int[,] grid = new int[width, height];
    private Color[,] gridColors = new Color[width, height];
    
    [Header("tile")]
    public GameObject cellPrefab;
    public Color emptyColor = new Color(0.15f, 0.15f, 0.15f);
    public Color filledColor = Color.white;
    
    SpriteRenderer[,] cellRenderers = new SpriteRenderer[width, height];

    void Awake(){
        if(Instance != null && Instance != this){
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        DrawEmptyBoard();
    }

    // 빈 보드 생성
    public void DrawEmptyBoard()
    {
        for(int x = 0; x < width; x++)
        {
            for(int y = 0; y < height; y++)
            {
                GameObject cell = Instantiate(cellPrefab, new Vector3(x, y, 1), Quaternion.identity, transform);
                SpriteRenderer sr = cell.GetComponent<SpriteRenderer>();
                sr.color = emptyColor;
                cellRenderers[x,y] = sr;
            }
        }
    }

    // 보드 갱신
    public void ReDrawBoard()
    {
        for(int x = 0; x < width; x++)
        {
            for(int y = 0; y < height; y++)
            {
                cellRenderers[x, y].color = grid[x, y] == 0 ? emptyColor : gridColors[x, y];
            }
        }
    }

    public bool IsValidPosition(Vector2Int[] cells){
        foreach (var cell in cells)
        {
            if(cell.x < 0 || cell.x >= width || cell.y < 0){
                return false;
            }

            if(cell.y < height && grid[cell.x, cell.y] != 0){
                return false;
            }
        }

        return true;
    }

    // T-스핀 코너 판정용: 벽/바닥 밖이거나 블록이 있으면 막힌 칸
    public bool IsOccupied(int x, int y){
        if(x < 0 || x >= width || y < 0) return true;
        if(y >= height) return false;
        return grid[x, y] != 0;
    }

    public void FixedPiece(Vector2Int[] cells, Color color){
        foreach(var cell in cells){
            if(cell.x >= 0 &&  cell.x < width && cell.y >= 0 && cell.y < height){
                grid[cell.x, cell.y] = 1;
                gridColors[cell.x, cell.y] = color;
            }
        }

        ReDrawBoard();
    }

    bool IsLineFull(int y){
        for(int x = 0; x < width; x++){
            if(grid[x, y] == 0) return false;
        }

        return true;
    }

    void ClearLine(int y){
        for(int x = 0; x < width; x++){
            grid[x, y] = 0;
            gridColors[x, y] = emptyColor;
        }
    }

    void ShiftRowDown(int fromY){
        for(int y = fromY; y < height - 1; y++){
            for(int x = 0; x < width; x++){
                grid[x, y] = grid[x, y+1];
                gridColors[x, y] = gridColors[x, y+1];
            }
        }

        for(int x = 0; x < width; x++){
            grid[x, height - 1] = 0;
            gridColors[x, height - 1] = emptyColor;
        }
    }

    public int ClearFullLines(){
        int lineCount = 0;

        for(int y = 0; y < height; y++){
            if(IsLineFull(y)){
                ClearLine(y);
                ShiftRowDown(y);
                y--;
                lineCount++;
            }
        }

        ReDrawBoard();
        return lineCount;
    }
}