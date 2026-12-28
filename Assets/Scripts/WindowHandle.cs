using System;
using UnityEngine;
using UnityEngine.EventSystems;

/// 이 그림을 끌면 게임 창이 좌우로 움직인다.
public class WindowHandle : MonoBehaviour, IDragHandler, IEndDragHandler
{
    public Action moved;
    // 창이 따라 움직이므로 커서는 창 안에서 늘 누른 자리로 돌아온다.
    public void OnDrag(PointerEventData e) => DesktopWindow.MoveBy((int)(e.position.x - e.pressPosition.x));
    public void OnEndDrag(PointerEventData e) => moved?.Invoke();
}
