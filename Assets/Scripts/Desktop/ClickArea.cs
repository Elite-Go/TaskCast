using System;
using UnityEngine;
using UnityEngine.EventSystems;

/// 낚시터의 그림을 단추처럼 누를 수 있게 한다.
public class ClickArea : MonoBehaviour, IPointerClickHandler
{
    public Action clicked;
    public void OnPointerClick(PointerEventData e) => clicked?.Invoke();
}
