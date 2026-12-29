using System;
using UnityEngine;

/// 창 4개(양동이, 도감, 상점, 설정). 여러 개를 함께 열어 둘 수 있다.
public class Popups : MonoBehaviour
{
    [Tooltip("양동이, 도감, 상점, 설정 순서")] [SerializeField] Popup[] windows;

    public void Setup(Game game)
    {
        foreach (var w in windows)
        {
            w.gameObject.SetActive(false);
            w.Setup(game, () => w.gameObject.SetActive(false));
        }
    }

    public void Toggle(int index)
    {
        var w = windows[index];
        w.gameObject.SetActive(!w.gameObject.activeSelf);
        if (!w.gameObject.activeSelf) return;
        w.transform.SetAsLastSibling();
        w.Opened();
        w.Refresh();
    }

    public void Refresh() => Array.ForEach(windows, w => { if (w.gameObject.activeSelf) w.Refresh(); });
}
