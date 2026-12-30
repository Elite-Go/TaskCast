using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

/// 오른쪽 아래의 메뉴 단추. 누르면 위로 항목이 펼쳐지고, 항목마다 열 창을 짝지어 둔다. 창을 늘리려면 여기에 한 줄 추가한다.
public class MenuBar : MonoBehaviour, IGameView
{
    [Serializable]
    struct Item
    {
        public Button button;
        public Popup window;
    }

    [SerializeField] Button menuButton;
    [Tooltip("위로 펼쳐지는 판. 씬에 있는 높이까지 펼쳐진다")] [SerializeField] RectTransform panel;
    [Tooltip("펼쳐지는 시간(초)")] [SerializeField] float openTime = 0.15f;
    [SerializeField] Item[] items;
    [SerializeField] Button hideButton;

    bool open;
    float height, shown;

    public void Bind(Session session)
    {
        height = panel.sizeDelta.y;
        panel.gameObject.SetActive(false);
        menuButton.onClick.AddListener(() => open = !open);
        foreach (var item in items) item.button.onClick.AddListener(() => { open = false; item.window.Toggle(); });
        hideButton.onClick.AddListener(() => { open = false; DesktopWindow.Minimize(); });
        // 싸움이 시작되면 고리를 가리지 않게 접는다
        session.PhaseChanged += phase => open &= phase != Phase.Fight;
    }

    void Update()
    {
        float want = open ? 1 : 0;
        if (shown == want) return;
        OnDemandRendering.renderFrameInterval = 1; // 움직이는 동안은 60번 그린다
        shown = Mathf.MoveTowards(shown, want, Time.unscaledDeltaTime / openTime);
        panel.gameObject.SetActive(shown > 0);
        panel.sizeDelta = new Vector2(panel.sizeDelta.x, Mathf.Round(height * Mathf.SmoothStep(0, 1, shown)));
    }
}
