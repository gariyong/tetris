using UnityEngine;
using System.Runtime.InteropServices;

public class ScoreBridge : MonoBehaviour
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void ReportScore(int score, int lines, int level);
#endif

    // 게임 오버 때 딱 한 번 부른다.
    public void ReportGameOver(int score, int lines, int level)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        ReportScore(score, lines, level);
#else
        // 에디터에서는 브라우저가 없다. 값이 맞는지 여기서 눈으로 본다.
        Debug.Log($"[테트리스] 점수 {score} · 줄 {lines} · 레벨 {level}");
#endif
    }
}