using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class UIManager : MonoBehaviour
{
    public TMP_Text levelText;
    public TMP_Text scoreText;
    public TMP_Text finalScoreText;
    public GameObject gameOverPanel;
    public Button reStartButton;

    void Start()
    {
        reStartButton.onClick.AddListener(GameManager.Instance.ReStart);
    }
    void Update()
    {
        levelText.text = "LEVEL: " + GameManager.Instance.level;
        scoreText.text = "SCORE: " + GameManager.Instance.score;

        if(GameManager.Instance.isGameOver && !gameOverPanel.activeSelf)
        {
            gameOverPanel.SetActive(true);
            finalScoreText.text = "Final Score\n" + GameManager.Instance.score;
        }
    }
}
