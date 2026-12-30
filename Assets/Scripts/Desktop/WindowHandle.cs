using UnityEngine;
using UnityEngine.EventSystems;

/// 이 그림을 끌면 낚시터가 작업 표시줄을 따라 좌우로 움직인다.
public class WindowHandle : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] ScreenLayout layout;

    int grab;

    // 다른 모니터로 넘어가면 창 안의 좌표가 바뀌므로 화면 전체 좌표로 계산한다
    public void OnBeginDrag(PointerEventData e) => grab = layout.PondLeft - DesktopWindow.ScreenCursorX;
    public void OnDrag(PointerEventData e) => layout.MoveTo(grab + DesktopWindow.ScreenCursorX);
    public void OnEndDrag(PointerEventData e) => layout.Save();
}
