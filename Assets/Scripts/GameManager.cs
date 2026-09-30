using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("락 딜레이")]
    public float lockDelay = 0.5f;
    public int maxLockResets = 15;

    [Header("낙하 속도")]
    public float fallSpeed = 1.0f;          // 한 칸 내려가는 데 걸리는 초 (레벨에 맞춰 자동 계산됨)
    public float softDropInterval = 0.05f;  // 소프트 드롭 간격 (중력이 이보다 빠르면 중력 속도를 따름)

    [Header("좌우 이동 속도")]
    public float DasDelay = 0.2f;
    public float ArrInterval = 0.05f;

    [SerializeField] ScoreBridge scoreBridge;
    public bool isPlaying = false;   // 시작 화면에서 START를 누르면 true
    public bool isGameOver = false;

    // 씬을 다시 불러와도 유지되는 값: R/RESTART로 재시작할 때 시작 화면을 건너뜀
    private static bool skipTitleOnLoad = false;

    [Header("점수, 레벨")]
    public int score = 0;
    public int level = 1;
    public int clearedLineCount = 0;
    public int combo = -1;           // -1 = 콤보 없음, 0 = 첫 삭제, 1부터 콤보 보너스
    public bool backToBack = false;  // 직전 줄 삭제가 어려운 삭제(Tetris / T-스핀)였는지

    private const int linePerLevel = 10;
    private const int maxSpeedLevel = 20;   // 공식이 의미 있는 범위까지만 계산 (그 이상은 같은 속도)

    // 인덱스 = 지운 줄 수
    int[] lineScore  = {0, 100, 300, 500, 800};
    int[] tSpinScore = {400, 800, 1200, 1600};

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        fallSpeed = GetFallInterval(level);
    }

    void Start()
    {
        if(skipTitleOnLoad)
        {
            skipTitleOnLoad = false;
            StartGame();
        }
    }

    void Update()
    {
        if(isGameOver && Input.GetKeyDown(KeyCode.R))
        {
            ReStart();
        }
    }

    public void StartGame()
    {
        if (isPlaying || isGameOver) return;

        isPlaying = true;
        Piece.Instance.StartGame();
    }

    public void GameOver()
    {
        if (isGameOver) return;

        isPlaying = false;
        isGameOver = true;
        print("게임 오버");
        scoreBridge.ReportGameOver(score, clearedLineCount, level);
    }

    // 한 칸 내려가는 데 걸리는 초: (0.8 − (레벨−1) × 0.007)^(레벨−1)
    // 레벨 1 = 1초, 레벨 5 ≈ 0.36초, 레벨 10 ≈ 0.064초, 레벨 15 ≈ 0.007초
    public static float GetFallInterval(int level)
    {
        int n = Mathf.Clamp(level, 1, maxSpeedLevel) - 1;
        return Mathf.Pow(0.8f - n * 0.007f, n);
    }

    // 블록이 고정될 때마다 Piece에서 호출 (줄을 안 지웠어도 호출 → 콤보 끊김 판정)
    public void OnPieceLocked(int lines, bool isTSpin)
    {
        lines = Mathf.Clamp(lines, 0, 4);

        // 아무것도 안 지웠으면 콤보만 끊김 (Back-to-Back은 유지)
        if(lines == 0 && !isTSpin)
        {
            combo = -1;
            return;
        }

        // 점수는 레벨이 오르기 전 레벨로 계산
        int points = (isTSpin ? tSpinScore[Mathf.Min(lines, 3)] : lineScore[lines]) * level;

        if(lines > 0)
        {
            // Back-to-Back: 어려운 삭제를 연달아 하면 1.5배
            bool isDifficult = isTSpin || lines == 4;
            if(isDifficult && backToBack)
            {
                points = points * 3 / 2;
                print("Back-to-Back!");
            }
            backToBack = isDifficult;   // 쉬운 삭제(1~3줄 일반)는 B2B를 끊음

            // 콤보: 50 × 콤보 수 × 레벨
            combo++;
            if(combo > 0)
            {
                points += 50 * combo * level;
                print($"{combo} 콤보!");
            }
        }
        else
        {
            // 줄 없는 T-스핀: 점수는 주지만 줄을 안 지웠으니 콤보는 끊김, B2B는 유지
            combo = -1;
        }

        if(isTSpin) print($"T-스핀 {lines}줄!");

        score += points;
        clearedLineCount += lines;
        UpdateLevel();

        print($"Score: {score}, Level: {level}, Lines: {clearedLineCount}");
    }

    // 소프트 드롭 1칸당 1점, 하드 드롭 1칸당 2점
    public void AddDropScore(int cells, int pointsPerCell)
    {
        score += cells * pointsPerCell;
    }

    // 레벨은 줄을 지워야만 오름 (10줄마다 1레벨)
    void UpdateLevel()
    {
        int newLevel = clearedLineCount / linePerLevel + 1;
        if(newLevel > level)
        {
            level = newLevel;
            fallSpeed = GetFallInterval(level);
            print($"레벨 업! {level} (낙하 간격 {fallSpeed:F3}초)");
        }
    }

    // 바로 새 게임 시작 (시작 화면 건너뜀)
    public void ReStart()
    {
        skipTitleOnLoad = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // 시작 화면으로 돌아가기
    public void GoToTitle()
    {
        skipTitleOnLoad = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}