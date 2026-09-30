using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UIManager : MonoBehaviour
{
    public TMP_Text levelText;
    public TMP_Text scoreText;
    public TMP_Text finalScoreText;
    public GameObject gameOverPanel;
    public Button reStartButton;
    public Button titleButton;          // 게임 오버 → 시작 화면 (없어도 됨)

    [Header("시작 화면")]
    public GameObject titlePanel;
    public Button startButton;
    public Button keySettingsButton;
    public TMP_Text controlsText;       // 현재 조작키 안내 (없어도 됨)

    [Header("키 설정")]
    public GameObject keySettingsPanel;
    public Button keySettingsBackButton;

    void Start()
    {
        if (controlsText == null)
        {
            Debug.LogWarning("UIManager: Controls Text가 연결되지 않아 조작키 안내가 표시되지 않습니다.");
        }

        reStartButton.onClick.AddListener(GameManager.Instance.ReStart);
        startButton.onClick.AddListener(OnClickStart);
        keySettingsButton.onClick.AddListener(() => keySettingsPanel.SetActive(true));
        keySettingsBackButton.onClick.AddListener(() => keySettingsPanel.SetActive(false));

        if (titleButton != null)
        {
            titleButton.onClick.AddListener(GameManager.Instance.GoToTitle);
        }

        keySettingsPanel.SetActive(false);
        gameOverPanel.SetActive(false);

        // 시작 화면은 처음부터 켜져 있어서 Update의 "다시 켜질 때" 조건에 안 걸림 → 여기서 한 번 채움
        RefreshControlsText();
    }

    void Update()
    {
        levelText.text = "LEVEL: " + GameManager.Instance.level;
        scoreText.text = "SCORE: " + GameManager.Instance.score;

        // 게임 시작 전이고 키 설정 창이 닫혀 있으면 시작 화면 표시
        bool showTitle = !GameManager.Instance.isPlaying
                      && !GameManager.Instance.isGameOver
                      && !keySettingsPanel.activeSelf;

        // 키 설정 창을 닫고 시작 화면이 다시 켜질 때 안내 텍스트 갱신
        if (titlePanel.activeSelf != showTitle)
        {
            titlePanel.SetActive(showTitle);
            if (showTitle) RefreshControlsText();
        }

        // 시작 화면에서 Enter로도 시작
        if (showTitle && Input.GetKeyDown(KeyCode.Return))
        {
            OnClickStart();
        }

        if(GameManager.Instance.isGameOver && !gameOverPanel.activeSelf)
        {
            gameOverPanel.SetActive(true);
            finalScoreText.text = "Final Score\n" + GameManager.Instance.score;
        }
    }

    void OnClickStart()
    {
        // START 버튼이 선택된 채로 남으면 Space(하드 드롭)가 버튼을 또 누르게 됨
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }

        GameManager.Instance.StartGame();
    }

    void RefreshControlsText()
    {
        if (controlsText == null) return;

        // 공간이 좁아서 한 줄에 2개씩, 3줄로 표시
        GameAction[] actions = KeyBindings.AllActions;
        string text = "";
        for (int i = 0; i < actions.Length; i++)
        {
            text += $"{KeyBindings.GetActionName(actions[i])}: {KeyBindings.GetKeyName(KeyBindings.Get(actions[i]))}";
            text += (i % 2 == 0 && i < actions.Length - 1) ? "     " : "\n";
        }
        controlsText.text = text.TrimEnd('\n');
    }
}