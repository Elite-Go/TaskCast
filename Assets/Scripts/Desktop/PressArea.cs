using UnityEngine;
using UnityEngine.EventSystems;

/// 이 그림을 누르면 낚시 클릭이 된다. 누른 순간을 입력 시각과 함께 넘긴다.
public class PressArea : MonoBehaviour, IGameView, IPointerDownHandler
{
    Session session;

    public void Bind(Session session) => this.session = session;
    public void OnPointerDown(PointerEventData e) => session.Click(Pointer.EventTime);
}
