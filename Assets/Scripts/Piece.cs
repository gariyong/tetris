using UnityEngine;

public class Piece : MonoBehaviour
{
    public static Piece Instance;
    public GameObject cellPrefab;

    private PieceView pieceView;
    private Vector2Int[] cells = new Vector2Int[4];
    private Vector2Int position;
    private int rotationState = 0; // 0 = spawn, 1 = R, 2 = 180, 3 = L

    private const int T_PIECE_INDEX = 2;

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
    private bool lastMoveWasRotation = false; // T-스핀 판정용: 마지막 동작이 회전이었는지

    void Awake(){
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        pieceView = new PieceView(cellPrefab, transform);
    }

    // 시작 화면에서 START를 누르면 GameManager가 호출
    public void StartGame(){
        SpawnPiece();
    }

    void Update()
    {
        if (!GameManager.Instance.isPlaying) return;

        HandleHorizontalInput();

        if (KeyBindings.GetKeyDown(GameAction.HardDrop))
        {
            HardDrop();
        }
        else if (KeyBindings.GetKeyDown(GameAction.Rotate))
        {
            Rotate();
        }
        else if (KeyBindings.GetKeyDown(GameAction.Hold))
        {
            Hold();
        }

        // 하드 드롭 직후 게임 오버가 됐을 수 있음
        if (!GameManager.Instance.isPlaying) return;

        HandleGravity();
        HandleLockDelay();
    }

    void HandleGravity()
    {
        bool softDropping = KeyBindings.GetKey(GameAction.SoftDrop);
        if (KeyBindings.GetKeyDown(GameAction.SoftDrop))
        {
            fallTimer = 0f; // 누르는 순간 쌓여 있던 시간 때문에 한꺼번에 떨어지는 것 방지
        }

        float gravity = GameManager.Instance.fallSpeed;
        float fallInterval = softDropping ? Mathf.Min(GameManager.Instance.softDropInterval, gravity) : gravity;

        // 높은 레벨에선 간격이 한 프레임보다 짧으므로, 한 프레임에 여러 칸 내려갈 수 있게 반복
        fallTimer += Time.deltaTime;
        while (fallTimer >= fallInterval)
        {
            fallTimer -= fallInterval;

            if (!Move(Vector2Int.down))
            {
                fallTimer = 0f; // 바닥에 닿음 → 이후는 락 딜레이가 처리
                break;
            }

            if (softDropping)
            {
                GameManager.Instance.AddDropScore(1, 1); // 소프트 드롭 1칸당 1점
            }
        }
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
        lastMoveWasRotation = false;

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

    // 이동 성공 여부를 돌려줌 (소프트 드롭 점수 계산에 사용)
    bool Move(Vector2Int direction)
    {
        Vector2Int newPosition = position + direction;
        Vector2Int[] testCells = ComputeCells(currentPieceIndex, rotationState, newPosition);

        if (Board.Instance.IsValidPosition(testCells))
        {
            position = newPosition;
            cells = testCells;
            lastMoveWasRotation = false;
            UpdateVisual();
            ResetLockTimerIfAllowed();
            return true;
        }

        return false;
    }

    void FixedPiece(){
        // T-스핀 판정은 줄이 지워지기 전(현재 보드 상태)에 해야 함
        bool isTSpin = IsTSpin();

        Board.Instance.FixedPiece(cells, TetrominoData.colors[currentPieceIndex]);
        int lines = Board.Instance.ClearFullLines();
        GameManager.Instance.OnPieceLocked(lines, isTSpin);

        DestroyPiece();
        canHold = true;
        SpawnPiece();
    }

    // 3-코너 규칙: T블록이 마지막으로 회전으로 자리 잡았고,
    // 중심 기준 대각선 4칸 중 3칸 이상이 막혀 있으면 T-스핀
    bool IsTSpin()
    {
        if (currentPieceIndex != T_PIECE_INDEX || !lastMoveWasRotation) return false;

        Vector2Int[] corners =
        {
            new Vector2Int(-1, 1), new Vector2Int(1, 1),
            new Vector2Int(-1, -1), new Vector2Int(1, -1),
        };

        int blocked = 0;
        foreach (Vector2Int c in corners)
        {
            if (Board.Instance.IsOccupied(position.x + c.x, position.y + c.y))
            {
                blocked++;
            }
        }

        return blocked >= 3;
    }

    void DestroyPiece(){
        pieceView.Clear();
    }

    // direction: +1 = 시계방향, -1 = 반시계방향
    void Rotate(int direction = 1)
    {
        if (currentPieceIndex == 0) return; // O는 회전 없음

        int newState = (rotationState + direction + 4) % 4;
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
                lastMoveWasRotation = true;
                UpdateVisual();
                return;
            }
        }
    }

    void HardDrop()
    {
        Vector2Int[] dropped = GetDroppedCells(cells);
        int distance = cells[0].y - dropped[0].y;

        if (distance > 0)
        {
            lastMoveWasRotation = false; // 실제로 떨어졌으면 마지막 동작은 회전이 아님
            GameManager.Instance.AddDropScore(distance, 2); // 하드 드롭 1칸당 2점
        }

        position += Vector2Int.down * distance; // T-스핀 코너 판정에 position이 필요
        cells = dropped;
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
        if (KeyBindings.GetKey(GameAction.MoveLeft))
        {
            inputDirection = -1;
        }
        else if (KeyBindings.GetKey(GameAction.MoveRight))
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
        lastMoveWasRotation = false;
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