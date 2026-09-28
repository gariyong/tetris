using UnityEngine;

public class Piece : MonoBehaviour
{
    public static Piece Instance;
    public GameObject cellPrefab;
    
    private PieceView pieceView;
    private Vector2Int[] cells = new Vector2Int[4];
    private Vector2Int position;
    private int rotationState = 0; // 0 = spawn, 1 = R, 2 = 180, 3 = L

    private Vector2Int spawnPosition = new Vector2Int(4, 18);
    private int currentPieceIndex;
    private float fallTimer = 0f;
    private float moveTimer = 0f;
    private float lockTimer = 0f;
    private int lockResetCount = 0;
    private int moveDirection = 0;
    private bool canHold = true;
    private int heldPieceIndex = -1;
    public int HeldPieceIndex => heldPieceIndex;
    private int lowestY;

    void Awake(){
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        pieceView = new PieceView(cellPrefab, transform);
    }

    void Start(){
        SpawnPiece();
    }

    void Update()
    {
        if (GameManager.Instance.isGameOver) return;

        HandleHorizontalInput();

        if (Input.GetKeyDown(KeyCode.Space))
        {
            HardDrop();
        }
        else if (Input.GetKeyDown(KeyCode.Z))
        {
            Rotate();
        }
        else if (Input.GetKeyDown(KeyCode.C))
        {
            Hold();
        }

        float fallInterval = Input.GetKey(KeyCode.DownArrow) ? GameManager.Instance.softDropInterval : GameManager.Instance.fallSpeed;

        fallTimer += Time.deltaTime;
        if (fallTimer >= fallInterval)
        {
            Move(Vector2Int.down);
            fallTimer = 0f;
        }

        HandleLockDelay();
    }

    Vector2Int[] ComputeCells(int pieceIndex, int state, Vector2Int pos)
    {
        Vector2Int[] result = new Vector2Int[4];
        for (int i = 0; i < 4; i++)
        {
            result[i] = TetrominoData.Shapes[pieceIndex, state, i] + pos;
        }
        return result;
    }

    void SpawnPiece()
    {   
        fallTimer = 0f;
        lockResetCount = 0;
        lockTimer = 0f;
        currentPieceIndex = PieceSpawner.Instance.GetNextPieceIndex();
        rotationState = 0;
        position = spawnPosition;
        lowestY = position.y;
        moveDirection = 0;
        moveTimer = 0f;

        Vector2Int[] testCells = ComputeCells(currentPieceIndex, rotationState, position);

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
        pieceView.spawn(currentPieceIndex);

        UpdateVisual();
    }

    void UpdateVisual()
    {
        Vector2Int[] ghostcells = GetDroppedCells(cells);
        pieceView.UpdateVisual(cells, ghostcells);
    }

    void Move(Vector2Int direction)
    {
        Vector2Int newPosition = position + direction;
        Vector2Int[] testCells = ComputeCells(currentPieceIndex, rotationState, newPosition);

        if (Board.Instance.IsValidPosition(testCells))
        {
            position = newPosition;
            cells = testCells;
            UpdateVisual();
            ResetLockTimerIfAllowed();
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
        pieceView.Clear();
    }

    void Rotate()
    {
        if (currentPieceIndex == 0) return; // O는 회전 없음

        int newState = (rotationState + 3) % 4;
        var table = (currentPieceIndex == 1) ? KickTables.I : KickTables.JLSTZ;
        Vector2Int[] kicks = table[(rotationState, newState)];

        foreach (Vector2Int kick in kicks)
        {
            Vector2Int testPosition = position + kick;
            Vector2Int[] testCells = ComputeCells(currentPieceIndex, newState, testPosition);

            if (Board.Instance.IsValidPosition(testCells))
            {
                position = testPosition;
                rotationState = newState;
                ResetLockTimerIfAllowed();
                cells = testCells;
                UpdateVisual();
                return;
            }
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

        rotationState = 0;
        position = spawnPosition;
        lowestY = position.y;
        cells = ComputeCells(currentPieceIndex, rotationState, position);

        SpawnVisual();
        fallTimer = 0f;
        lockTimer = 0f;
        moveDirection = 0;
        lockResetCount = 0;
        moveTimer = 0f;
        canHold = false;
    }

    void HandleLockDelay()
    {
        if (IsGrounded())
        {
            lockTimer += Time.deltaTime;
            if (lockTimer >= GameManager.Instance.lockDelay)
            {
                FixedPiece();
            }
        }
        else
        {
            lockTimer = 0f;
        }
    }

    bool IsGrounded()
    {
        Vector2Int[] belowCells = ComputeCells(currentPieceIndex, rotationState, position + Vector2Int.down);
        return !Board.Instance.IsValidPosition(belowCells);
    }

    void ResetLockTimerIfAllowed()
    {
        if (position.y < lowestY)
        {
            lowestY = position.y;
            lockResetCount = 0; // 한 번도 못 가본 더 낮은 줄에 도달했을 때만 예산 리필
        }

        if (!IsGrounded())
        {
            lockTimer = 0f;
            return;
        }

        if (lockResetCount < GameManager.Instance.maxLockResets)
        {
            lockTimer = 0f;
            lockResetCount++;
        }
        // 횟수를 다 쓴 뒤로는 리셋 안 해줌
    }
}
