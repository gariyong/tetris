using System.Collections.Generic;
using UnityEngine;

// 바꿀 수 있는 게임 동작 목록
public enum GameAction
{
    MoveLeft,
    MoveRight,
    SoftDrop,
    HardDrop,
    Rotate,
    Hold,
}

// 동작 → 키 매핑을 관리하고 PlayerPrefs에 저장 (게임을 껐다 켜도 유지)
public static class KeyBindings
{
    private const string prefPrefix = "Key_";

    private static readonly Dictionary<GameAction, KeyCode> defaults = new Dictionary<GameAction, KeyCode>
    {
        { GameAction.MoveLeft,  KeyCode.LeftArrow },
        { GameAction.MoveRight, KeyCode.RightArrow },
        { GameAction.SoftDrop,  KeyCode.DownArrow },
        { GameAction.HardDrop,  KeyCode.Space },
        { GameAction.Rotate,    KeyCode.Z },
        { GameAction.Hold,      KeyCode.C },
    };

    private static Dictionary<GameAction, KeyCode> current;

    public static GameAction[] AllActions => (GameAction[])System.Enum.GetValues(typeof(GameAction));

    static void EnsureLoaded()
    {
        if (current != null) return;

        current = new Dictionary<GameAction, KeyCode>();
        foreach (GameAction action in AllActions)
        {
            int saved = PlayerPrefs.GetInt(prefPrefix + action, (int)defaults[action]);
            current[action] = (KeyCode)saved;
        }
    }

    public static KeyCode Get(GameAction action)
    {
        EnsureLoaded();
        return current[action];
    }

    public static bool GetKey(GameAction action) => Input.GetKey(Get(action));
    public static bool GetKeyDown(GameAction action) => Input.GetKeyDown(Get(action));

    // 이미 다른 동작이 쓰는 키면 두 동작의 키를 서로 맞바꿈
    public static void Set(GameAction action, KeyCode key)
    {
        EnsureLoaded();

        KeyCode oldKey = current[action];
        GameAction? conflict = null;
        foreach (var pair in current)
        {
            if (pair.Key != action && pair.Value == key)
            {
                conflict = pair.Key;
                break;
            }
        }

        if (conflict.HasValue)
        {
            current[conflict.Value] = oldKey;
        }

        current[action] = key;
        Save();
    }

    public static void ResetToDefault()
    {
        current = new Dictionary<GameAction, KeyCode>(defaults);
        Save();
    }

    static void Save()
    {
        foreach (var pair in current)
        {
            PlayerPrefs.SetInt(prefPrefix + pair.Key, (int)pair.Value);
        }
        PlayerPrefs.Save();
    }

    // 화면 표시용 이름 (기본 TMP 폰트에 한글이 없어서 영어로 표시)
    public static string GetActionName(GameAction action)
    {
        switch (action)
        {
            case GameAction.MoveLeft:  return "Move Left";
            case GameAction.MoveRight: return "Move Right";
            case GameAction.SoftDrop:  return "Soft Drop";
            case GameAction.HardDrop:  return "Hard Drop";
            case GameAction.Rotate:    return "Rotate";
            case GameAction.Hold:      return "Hold";
            default:                   return action.ToString();
        }
    }

    public static string GetKeyName(KeyCode key)
    {
        switch (key)
        {
            case KeyCode.LeftArrow:    return "Left";
            case KeyCode.RightArrow:   return "Right";
            case KeyCode.UpArrow:      return "Up";
            case KeyCode.DownArrow:    return "Down";
            case KeyCode.Return:       return "Enter";
            case KeyCode.LeftShift:    return "L-Shift";
            case KeyCode.RightShift:   return "R-Shift";
            case KeyCode.LeftControl:  return "L-Ctrl";
            case KeyCode.RightControl: return "R-Ctrl";
            case KeyCode.LeftAlt:      return "L-Alt";
            case KeyCode.RightAlt:     return "R-Alt";
        }

        if (key >= KeyCode.Alpha0 && key <= KeyCode.Alpha9)
        {
            return ((int)(key - KeyCode.Alpha0)).ToString();
        }

        return key.ToString();
    }
}