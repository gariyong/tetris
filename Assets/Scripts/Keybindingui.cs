using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

// 키 설정 패널에 붙임. 동작마다 줄(Row)을 자동으로 만들고,
// 키 버튼을 누른 뒤 원하는 키를 누르면 바뀜 (ESC = 취소)
public class KeyBindingUI : MonoBehaviour
{
    public KeyBindingRow rowPrefab;
    public Transform rowContainer;     // Vertical Layout Group 추천
    public Button resetButton;
    public TMP_Text messageText;       // 안내 문구 (없어도 됨)

    private readonly Dictionary<GameAction, KeyBindingRow> rows = new Dictionary<GameAction, KeyBindingRow>();
    private bool isWaiting = false;
    private GameAction waitingAction;
    private int waitStartFrame;

    private static KeyCode[] allKeys;

    void Awake()
    {
        if (allKeys == null)
        {
            allKeys = (KeyCode[])System.Enum.GetValues(typeof(KeyCode));
        }

        foreach (GameAction action in KeyBindings.AllActions)
        {
            KeyBindingRow row = Instantiate(rowPrefab, rowContainer);
            row.actionLabel.text = KeyBindings.GetActionName(action);

            GameAction captured = action; // 람다에서 쓸 복사본
            row.keyButton.onClick.AddListener(() => BeginRebind(captured));
            rows[action] = row;
        }

        resetButton.onClick.AddListener(() =>
        {
            KeyBindings.ResetToDefault();
            isWaiting = false;
            RefreshAll();
            SetMessage("Reset to default");
        });
    }

    void OnEnable()
    {
        isWaiting = false;
        RefreshAll();
        SetMessage("Click a key to change it");
    }

    void OnDisable()
    {
        isWaiting = false;
    }

    void BeginRebind(GameAction action)
    {
        isWaiting = true;
        waitingAction = action;
        waitStartFrame = Time.frameCount;

        RefreshAll();
        rows[action].keyLabel.text = "...";
        SetMessage($"Press a key for {KeyBindings.GetActionName(action)} (ESC: cancel)");

        // 버튼 선택을 풀어야 Space/Enter가 버튼을 다시 누르지 않음
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }

    void Update()
    {
        // 버튼을 누른 그 프레임의 입력은 무시
        if (!isWaiting || Time.frameCount == waitStartFrame) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            isWaiting = false;
            RefreshAll();
            SetMessage("Canceled");
            return;
        }

        foreach (KeyCode key in allKeys)
        {
            // 마우스/게임패드 버튼은 제외 (Mouse0 이후 값들)
            if (key == KeyCode.None || key >= KeyCode.Mouse0) continue;

            if (Input.GetKeyDown(key))
            {
                KeyBindings.Set(waitingAction, key);
                isWaiting = false;
                RefreshAll();
                SetMessage($"{KeyBindings.GetActionName(waitingAction)} = {KeyBindings.GetKeyName(key)}");
                return;
            }
        }
    }

    void RefreshAll()
    {
        foreach (var pair in rows)
        {
            pair.Value.keyLabel.text = KeyBindings.GetKeyName(KeyBindings.Get(pair.Key));
        }
    }

    void SetMessage(string message)
    {
        if (messageText != null)
        {
            messageText.text = message;
        }
    }
}