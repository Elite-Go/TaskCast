using System;
using UnityEngine;
using UnityEngine.UI;

/// 가이드의 항목 단추. 안 읽은 항목에는 빨간 느낌표가 붙는다.
public class GuideCell : MonoBehaviour
{
    [SerializeField] LabelButton button;
    [SerializeField] Image mark;

    public void Show(string title, bool picked, bool unread, Action act)
    {
        button.Show(title, picked ? LabelButton.State.Selected : LabelButton.State.Normal);
        button.OnClick(act);
        mark.enabled = unread;
    }
}
