using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;

/// 지도, 의뢰, 상점처럼 창보다 큰 내용을 끌거나 휠로 굴려 넘긴다. 목표 자리로 미끄러지듯 따라가고, 멈출 때는 화면 픽셀에 맞춘다.
public class SideScroll : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IScrollHandler
{
    [Tooltip("움직이는 내용. 크기를 늘리면 그만큼 더 넘어간다")] [SerializeField] RectTransform content;
    [Tooltip("켜면 좌우가 아니라 위아래로 넘긴다. 내용의 앵커와 피벗은 왼쪽 위여야 한다")] [SerializeField] bool vertical;
    [Tooltip("휠 한 칸에 움직이는 거리 (그림 픽셀)")] [SerializeField] float wheelStep = 60;
    [Tooltip("따라가는 빠르기. 클수록 빨리 멈춘다")] [SerializeField] float follow = 14;
    [Tooltip("놓은 뒤 더 미끄러지는 정도")] [SerializeField] float glide = 2;

    float x, target, grab;

    float Target
    {
        set => target = Mathf.Clamp(value, Mathf.Min(0, Length((RectTransform)transform) - Length(content)), 0);
    }

    float Along(Vector2 v) => vertical ? -v.y : v.x;
    float Length(RectTransform t) => vertical ? t.rect.height : t.rect.width;

    /// 처음 자리로 되돌린다.
    public void Rewind() => Place(target = 0);

    /// 칸이 가운데 오게 한다. 양 끝에서는 갈 수 있는 데까지만 간다.
    public void Center(RectTransform item, bool instantly)
    {
        Target = Length((RectTransform)transform) / 2 - Along(item.anchoredPosition);
        if (instantly) Place(target);
    }

    public void OnBeginDrag(PointerEventData e) => grab = target = x;
    public void OnDrag(PointerEventData e) => Target = grab + Along(e.position - e.pressPosition) / transform.lossyScale.x;
    public void OnScroll(PointerEventData e) => Target = target + e.scrollDelta.y * wheelStep;

    public void OnEndDrag(PointerEventData e)
    {
        // 제자리에서 놓은 것은 클릭이다. 방금 고른 섬으로 가는 중이므로 건드리지 않는다
        if ((e.position - e.pressPosition).magnitude > EventSystem.current.pixelDragThreshold)
            Target = target + (target - x) * glide;
    }

    void LateUpdate()
    {
        Target = target; // 내용의 폭이 줄었으면 그 안으로 돌아온다
        if (x == target) return;
        OnDemandRendering.renderFrameInterval = 1; // 움직이는 동안은 60번 그린다
        float next = Mathf.Lerp(x, target, 1 - Mathf.Exp(-follow * Time.unscaledDeltaTime));
        Place(Mathf.Abs(target - next) < 0.2f ? target : next);
    }

    void Place(float at)
    {
        x = at;
        float zoom = transform.lossyScale.x;
        float snapped = Mathf.Round(x * zoom) / zoom;
        content.anchoredPosition = vertical ? new Vector2(0, -snapped) : new Vector2(snapped, 0);
    }
}
