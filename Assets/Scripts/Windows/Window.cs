using UnityEngine;
using UnityEngine.EventSystems;

/// 제목 줄을 끌어 화면 어디로든 옮기는 창. 누르면 맨 앞으로 온다.
public class Window : MonoBehaviour, IPointerDownHandler
{
    [Tooltip("끌 수 있는 제목 줄")] [SerializeField] DragArea title;
    [SerializeField] ScreenLayout layout;

    RectTransform t;
    Vector2 home, start;
    float zoom;

    void Awake()
    {
        t = (RectTransform)transform;
        home = t.anchoredPosition;
        title.begin = _ => { start = t.anchoredPosition; transform.SetAsLastSibling(); };
        title.drag = e => t.anchoredPosition = start + (e.position - e.pressPosition) / t.lossyScale.x;
    }

    public void OnPointerDown(PointerEventData e) => transform.SetAsLastSibling();

    /// 씬에서 낚시터 옆에 둔 자리로 옮긴다.
    public void PlaceNearPond()
    {
        t.anchoredPosition = home + layout.Shift;
        zoom = t.lossyScale.x;
    }

    // 화면 밖으로 나가지 않게 한다. 크기가 바뀌거나 다른 모니터로 옮겨 가도 마찬가지다
    void LateUpdate()
    {
        // 화면 크기 설정이 바뀌어도 모니터에서 보이던 자리에 둔다
        if (zoom != t.lossyScale.x) t.anchoredPosition *= zoom / t.lossyScale.x;
        zoom = t.lossyScale.x;
        var room = Vector2.Max(Vector2.zero, ((RectTransform)t.parent).rect.size - t.sizeDelta);
        var p = Vector2.Max(Vector2.zero, Vector2.Min(room, t.anchoredPosition));
        t.anchoredPosition = new Vector2(Mathf.Floor(p.x), Mathf.Floor(p.y));
    }
}
