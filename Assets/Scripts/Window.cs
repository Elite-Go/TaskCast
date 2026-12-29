using UnityEngine;
using UnityEngine.EventSystems;

/// 제목 줄을 끌어 옮기는 창. 누르면 맨 앞으로 온다.
public class Window : MonoBehaviour, IPointerDownHandler
{
    [Tooltip("끌 수 있는 제목 줄")] [SerializeField] DragArea title;

    RectTransform t;
    Vector2 start;

    void Awake()
    {
        t = (RectTransform)transform;
        title.begin = _ => { start = t.anchoredPosition; transform.SetAsLastSibling(); };
        title.drag = e => t.anchoredPosition = start + (e.position - e.pressPosition) / t.lossyScale.x;
    }

    public void OnPointerDown(PointerEventData e) => transform.SetAsLastSibling();

    // 게임을 옮기거나 크기를 바꿔도 창이 화면 밖으로 나가지 않게 한다
    void LateUpdate()
    {
        var area = ((RectTransform)t.parent).rect.size;
        var (left, right) = DesktopWindow.VisibleX;
        float scale = t.lossyScale.x, min = Mathf.Max(0, left / scale), max = Mathf.Min(area.x, right / scale) - t.sizeDelta.x;
        var p = t.anchoredPosition;
        t.anchoredPosition = new Vector2(
            Mathf.Round(Mathf.Clamp(p.x, min, Mathf.Max(min, max))), Mathf.Round(Mathf.Clamp(p.y, 0, area.y - t.sizeDelta.y)));
    }
}
