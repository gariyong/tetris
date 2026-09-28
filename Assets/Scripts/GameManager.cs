using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("락 딜레이")]
    public float lockDelay = 0.5f;
    public int maxLockResets = 15;

    [Header("낙하 속도")]
    public float fallSpeed = 1.0f;
    public float softDropInterval = 0.06f;

    [Header("좌우 이동 속도")]
    public float DasDelay = 0.2f;
    public float ArrInterval = 0.05f;

    [SerializeField] ScoreBridge scoreBridge;    
    public bool isGameOver = false;

    [Header("점수, 레벨")]
    public int score = 0;
    public int level = 1;
    public int clearedLineCount = 0;

    private const int linePerLevel = 10;
    int[] lineScore = {0, 100, 300, 500, 800};

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;   
        }

        Instance = this;
    }

    void Update()
    {
        if(isGameOver && Input.GetKeyDown(KeyCode.R))
        {
            ReStart();
        }
    }

    public void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;
        print("게임 오버");
        scoreBridge.ReportGameOver(score, clearedLineCount, level);
    }

    public void AddScore(int lines)
    {
        if(lines == 0)
        {
            return;
        }

        int cleardLines = Mathf.Clamp(lines, 0, 4);
        score += lineScore[cleardLines] * level;
        clearedLineCount += cleardLines;

        int newLevel = (clearedLineCount / linePerLevel) + level;
        if(newLevel != level)
        {
            level = newLevel;
            fallSpeed = Mathf.Max(0.1f, 1f - 0.04f * (level - 1));
        }

        print($"Score: {score}, Level: {level}");
    }

    public void ReStart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
