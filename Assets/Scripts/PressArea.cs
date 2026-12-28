using System;
using UnityEngine;
using UnityEngine.EventSystems;

/// 이 그림을 누르면 낚시 클릭이 된다. 누른 순간을 입력 시각과 함께 알린다.
public class PressArea : MonoBehaviour, IPointerDownHandler
{
    public Action<double> pressed;
    public void OnPointerDown(PointerEventData e) => pressed?.Invoke(Pointer.EventTime);
}
