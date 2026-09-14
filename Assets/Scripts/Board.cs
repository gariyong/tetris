using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class Board : MonoBehaviour
{
    public const int width = 10;
    public const int height = 20;

    // 0은 빈칸 1은 채워짐
    int[,] grid = new int[width, height];
    
    [Header("tile")]
    public GameObject cellPrefab;
    public Color emptyColor = new Color(0.15f, 0.15f, 0,15f);
    public Color filledColor = Color.white;
    
    SpriteRenderer[,] cellRenderers = new SpriteRenderer[width, height];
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
                cellRenderers[x, y].color = grid[x, y] == 0 ? emptyColor : filledColor;
            }
        }
    }
}
