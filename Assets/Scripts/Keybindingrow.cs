using UnityEngine;
using UnityEngine.UI;
using TMPro;

// 키 설정 화면의 한 줄 (프리팹 루트에 붙임)
// [동작 이름 텍스트]  [키 버튼(안에 키 이름 텍스트)]
public class KeyBindingRow : MonoBehaviour
{
    public TMP_Text actionLabel;
    public Button keyButton;
    public TMP_Text keyLabel;
}