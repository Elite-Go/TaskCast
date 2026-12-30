using System;
using UnityEngine;
using UnityEngine.UI;

/// 흙 위의 단추들. 단추마다 열 창을 짝지어 둔다. 창을 늘리려면 여기에 한 줄 추가한다.
public class MenuBar : MonoBehaviour, IGameView
{
    [Serializable]
    struct Item
    {
        public Button button;
        public Popup window;
    }

    [SerializeField] Item[] items;
    [SerializeField] Button hideButton;

    public void Bind(Session session)
    {
        foreach (var item in items) item.button.onClick.AddListener(item.window.Toggle);
        hideButton.onClick.AddListener(DesktopWindow.Minimize);
    }
}
