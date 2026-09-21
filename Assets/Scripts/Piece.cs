using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;

public class Piece : MonoBehaviour
{
    public static Piece Instance;
    public GameObject cellPrefab;
    private GameObject[] cellObjects = new GameObject[4];
    private GameObject[] ghostObjects = new GameObject[4];
    private Vector2Int[] cells = new Vector2Int[4];
    private Vector2Int spawnPosition = new Vector2Int(4, 18);
    private int currentPieceIndex;
    private float fallTimer = 0f;
    private float moveTimer = 0f;
    private int moveDirection = 0;
    private bool canHold = true;
    private int heldPieceIndex = -1;
    public int HeldPieceIndex => heldPieceIndex;

    void Awake(){
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start(){
        SpawnPiece();
    }

    void Update()
    {
        if (GameManager.Instance.isGameOver)
        {
            return;
        }

        HandleHorizontalInput();

        if (Input.GetKeyDown(KeyCode.Space))
        {
            HardDrop();
        }else if (Input.GetKeyDown(KeyCode.Z)){
            Rotate();
        }else if (Input.GetKeyDown(KeyCode.C))
        {
            Hold();
        }

        float fallInterval = Input.GetKey(KeyCode.DownArrow) ? GameManager.Instance.softDropInterval : GameManager.Instance.fallSpeed;
        
        fallTimer += Time.deltaTime;
        if(fallTimer >= fallInterval)
        {
            Move(Vector2Int.down);
            fallTimer = 0f;
        }
    }

    void SpawnPiece()
    {   
        fallTimer = 0f;
        currentPieceIndex = PieceSpawner.Instance.GetNextPieceIndex();
        Vector2Int[] testCells = new Vector2Int[cells.Length];

        for(int i = 0; i < cells.Length; i++)
        {
            testCells[i] = TetrominoData.Shapes[currentPieceIndex, i] + spawnPosition;
        }

        if (!Board.Instance.IsValidPosition(testCells))
        {
            GameManager.Instance.GameOver();
            return;
        }

        cells = testCells;
        SpawnVisual();
    }
    
    void SpawnVisual()
    {
        for(int i = 0; i < cells.Length; i++)
        {
            GameObject obj = Instantiate(cellPrefab, transform);
            SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
            sr.color = TetrominoData.colors[currentPieceIndex];
            cellObjects[i] = obj;

            GameObject ghost = Instantiate(cellPrefab, transform);
            SpriteRenderer gsr = ghost.GetComponent<SpriteRenderer>();
            Color ghostColor = TetrominoData.colors[currentPieceIndex];
            ghostColor.a = 0.25f;
            gsr.color = ghostColor;
            ghostObjects[i] = ghost;
        }

        UpdateVisual();
    }

    void UpdateVisual()
    {
        for(int i = 0; i < cells.Length; i++)
        {
            cellObjects[i].transform.position = new Vector3(cells[i].x, cells[i].y, -0.1f);
        }

        UpdateGhost();
    }

    void UpdateGhost()
    {
        Vector2Int[] ghostDrop = GetDroppedCells(cells);
        for(int i = 0; i < ghostDrop.Length; i++)
        {
            ghostObjects[i].transform.position = new Vector3(ghostDrop[i].x, ghostDrop[i].y, -0.5f);
        }
    }

    void Move(Vector2Int direction)
    {
        Vector2Int[] testCells = new Vector2Int[cells.Length];
        for(int i = 0; i < cells.Length; i++)
        {
            testCells[i] = cells[i] + direction;
        }

        if(Board.Instance.IsValidPosition(testCells)){
            cells = testCells;
            UpdateVisual();
        }else if(direction == Vector2Int.down){
            FixedPiece();
        }
    }

    void FixedPiece(){
        Board.Instance.FixedPiece(cells, TetrominoData.colors[currentPieceIndex]);
        GameManager.Instance.AddScore(Board.Instance.ClearFullLines());

        DestroyPiece();
        canHold = true;
        SpawnPiece();
    }

    void DestroyPiece(){
        for(int i = 0; i < cellObjects.Length; i++){
            Destroy(cellObjects[i]);
            Destroy(ghostObjects[i]);
        }
    }

    void Rotate(){
        if(currentPieceIndex == 0){
            return;
        }

        Vector2Int pivot = cells[0];
        Vector2Int[] testCells = new Vector2Int[cells.Length];

        for(int i = 0; i < cells.Length; i++){
            Vector2Int relative = cells[i] - pivot;
            Vector2Int rorated = new Vector2Int(-relative.y, relative.x);

            testCells[i] = pivot + rorated;
        }

        if(Board.Instance.IsValidPosition(testCells)){
            cells = testCells;
            UpdateVisual();
        }
    }

    void HardDrop()
    {
            cells = GetDroppedCells(cells);
            UpdateVisual();
            FixedPiece();
    }

    Vector2Int[] GetDroppedCells(Vector2Int[] cells)
    {
        Vector2Int[] result = (Vector2Int[])cells.Clone();
        
         while (true)
        {
            Vector2Int[] testCells = new Vector2Int[cells.Length];
            for (int i = 0; i < result.Length; i++)
            {
                testCells[i] = result[i] + Vector2Int.down;
            }

            if (Board.Instance.IsValidPosition(testCells))
            {
                result = testCells;
            }
            else
            {
                break;
            }
        }

        return result;
    }

    void HandleHorizontalInput()
    {
        int inputDirection = 0;
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            inputDirection = -1;
        }
        else if (Input.GetKey(KeyCode.RightArrow))
        {
            inputDirection = 1;
        }

        if(inputDirection == 0)
        {
            moveDirection = 0;
            return;
        }

        if(inputDirection != moveDirection)
        {
            moveDirection = inputDirection;
            Move(new Vector2Int(moveDirection, 0));
            moveTimer = GameManager.Instance.DasDelay;

            return;
        }

        moveTimer -= Time.deltaTime;
        if(moveTimer <= 0f)
        {
            Move(new Vector2Int(moveDirection, 0));
            moveTimer = GameManager.Instance.ArrInterval;
        }
    }

    void Hold()
    {
        if (!canHold)
        {
            return;
        }

        DestroyPiece();

        if(heldPieceIndex == -1)
        {
            heldPieceIndex = currentPieceIndex;
            currentPieceIndex = PieceSpawner.Instance.GetNextPieceIndex();
        }
        else
        {
            (heldPieceIndex, currentPieceIndex) = (currentPieceIndex, heldPieceIndex);
        }

        for(int i = 0; i < cells.Length; i++)
        {
            cells[i] = TetrominoData.Shapes[currentPieceIndex, i] + spawnPosition;
        }

        SpawnVisual();
        fallTimer = 0f;
        canHold = false;
    }
}
