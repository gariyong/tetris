using UnityEngine;
using System.Collections.Generic;

public class Piece : MonoBehaviour
{
    public GameObject cellPrefab;
    private GameObject[] cellObjects = new GameObject[4];
    private Vector2Int[] cells = new Vector2Int[4];
    private Vector2Int sapwnPosition = new Vector2Int(4, 18);
    private List<int> bag = new List<int>();
    private int currentPieceIndex;

    //tetrimino
    Vector2Int[,] tetrimino = new Vector2Int[,]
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

    private Color[] piceColor =
    {
        Color.yellow,                     // O
        Color.cyan,                       // I
        Color.purple,                     // T
        Color.green,                      // S
        Color.red,                        // Z
        Color.blue,                       // J
        Color.orange                      // L 
    };

    void Start(){
        SpawnPice();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            Move(Vector2Int.left);
        }else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            Move(Vector2Int.right);
        }else if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            Move(Vector2Int.down);
        }else if (Input.GetKeyDown(KeyCode.Z)){
            Rotate();
        }
    }

    void SpawnPice()
    {   
        currentPieceIndex = GetNextPieceIndex();

        for(int i = 0; i < cells.Length; i++)
        {
            cells[i] = tetrimino[currentPieceIndex, i] + sapwnPosition;
        }

        SpawnVisual();
    }
    
    void SpawnVisual()
    {
        for(int i = 0; i < cells.Length; i++)
        {
            GameObject obj = Instantiate(cellPrefab, transform);
            obj.GetComponent<SpriteRenderer>().color = piceColor[currentPieceIndex];
            cellObjects[i] = obj;
        }

        UpdateVisual();
    }

    void UpdateVisual()
    {
        for(int i = 0; i < cells.Length; i++)
        {
            cellObjects[i].transform.position = new UnityEngine.Vector3(cells[i].x, cells[i].y, -0.1f);
        }
    }

    void Move(Vector2Int direction)
    {
        Vector2Int[] newCells = new Vector2Int[cells.Length];
        for(int i = 0; i < cells.Length; i++)
        {
            newCells[i] = cells[i] + direction;
        }

        if(Board.Instance.IsValidPosition(newCells)){
            cells = newCells;
            UpdateVisual();
        }else if(direction == Vector2Int.down){
            FixedPiece();
        }
    }

    void FixedPiece(){
        Board.Instance.FixedPiece(cells, piceColor[currentPieceIndex]);
        Board.Instance.ClearFullLines();

        DestroyPiece();
        SpawnPice();
    }

    void DestroyPiece(){
        for(int i = 0; i < cellObjects.Length; i++){
            Destroy(cellObjects[i]);
        }
    }

    void Rotate(){
        if(currentPieceIndex == 0){
            return;
        }

        Vector2Int pivot = cells[0];
        Vector2Int[] newCells = new Vector2Int[cells.Length];

        for(int i = 0; i < cells.Length; i++){
            Vector2Int relative = cells[i] - pivot;
            Vector2Int rorated = new Vector2Int(-relative.y, relative.x);

            newCells[i] = pivot + rorated;
        }

        if(Board.Instance.IsValidPosition(newCells)){
            cells = newCells;
            UpdateVisual();
        }
    }

    void ReFillBag(){
        for(int i = 0; i < tetrimino.GetLength(0); i++){
            bag.Add(i);
        }

        for(int i = 0; i < bag.Count; i++)
        {
            int j = Random.Range(0, i + 1);
            (bag[i], bag[j]) = (bag[j], bag[i]);
        }
    }

    int GetNextPieceIndex()
    {
        if(bag.Count == 0)
        {
            ReFillBag();
        }
        
        int index = bag[0];
        bag.RemoveAt(0);

        return index;
    }
}
