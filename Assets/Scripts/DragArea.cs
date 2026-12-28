using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class DragArea : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public Action<PointerEventData> begin, drag, end;
    public void OnBeginDrag(PointerEventData e) => begin?.Invoke(e);
    public void OnDrag(PointerEventData e) => drag?.Invoke(e);
    public void OnEndDrag(PointerEventData e) => end?.Invoke(e);
}
