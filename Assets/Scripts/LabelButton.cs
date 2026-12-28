using System;
using UnityEngine;
using UnityEngine.UI;

/// 상태(보통, 꺼짐, 선택됨)에 따라 그림과 글자색이 바뀌는 단추. 그림은 Image가 아니라 여기 칸에서 바꾼다.
[RequireComponent(typeof(Image), typeof(Button))]
public class LabelButton : MonoBehaviour
{
    public enum State { Normal, Disabled, Selected }

    public Text label;
    [Header("보통")] public Sprite normal;
    public Color normalText = Color.white;
    [Header("꺼짐")] public Sprite disabled;
    public Color disabledText = Color.white;
    [Header("선택됨 (쓰지 않으면 비워 둔다)")] public Sprite selected;
    public Color selectedText = Color.white;

    public void OnClick(Action act) => GetComponent<Button>().onClick.AddListener(() => act());

    public void Show(string text, bool enabled) => Show(text, enabled ? State.Normal : State.Disabled);

    public void Show(string text, State state)
    {
        label.text = text;
        GetComponent<Button>().interactable = state == State.Normal;
        (GetComponent<Image>().sprite, label.color) = state switch
        {
            State.Disabled => (disabled, disabledText),
            State.Selected => (selected, selectedText),
            _ => (normal, normalText),
        };
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        if (Application.isPlaying) return;
        if (normal) GetComponent<Image>().sprite = normal;
        if (label) label.color = normalText;
    }
#endif
}
