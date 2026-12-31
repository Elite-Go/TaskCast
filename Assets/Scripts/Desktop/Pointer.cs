using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// 마우스를 uGUI에 전달하고, 그림이 없는 곳에서는 창을 클릭 통과 상태로 바꾼다.
/// 기본 입력 모듈은 통과 상태에서 멈춘 커서 위치를 쓰므로 직접 처리한다.
/// 이번 프레임의 클릭을 낚시 시간이 흐르기 전에 넘기도록 Game보다 먼저 돈다.
[DefaultExecutionOrder(-100)]
public class Pointer : MonoBehaviour
{
    /// 지금 처리 중인 누름이 실제로 일어난 시각 (Time.realtimeSinceStartupAsDouble 기준).
    public static double EventTime { get; private set; }

    /// 누를 수 있는 단추에 마우스를 올렸을 때와 눌렀을 때.
    public event Action<GameObject> Hovered, Clicked;

    readonly Queue<(bool down, double time)> edges = new();
    readonly List<RaycastResult> hits = new();
    InputAction button;
    PointerEventData data;
    GameObject pressed, dragged, hovered;
    Popup[] popups;

    void OnEnable()
    {
        InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        data = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left };
        button = new InputAction(binding: "<Mouse>/leftButton");
        button.started += c => edges.Enqueue((true, c.time));
        button.canceled += c => edges.Enqueue((false, c.time));
        button.Enable();
        popups = FindObjectsByType<Popup>(FindObjectsInactive.Include);
    }

    void OnDisable() => button.Dispose();

    void Update()
    {
        var position = DesktopWindow.Cursor();
        data.delta = position - data.position;
        data.position = position;
        hits.Clear();
        EventSystem.current.RaycastAll(data, hits);
        var top = hits.Count > 0 ? hits[0].gameObject : null;
        data.pointerCurrentRaycast = hits.Count > 0 ? hits[0] : default;

        Hover(top);
        data.scrollDelta = Mouse.current?.scroll.ReadValue() ?? Vector2.zero;
        if (top && data.scrollDelta.y != 0) ExecuteEvents.ExecuteHierarchy(top, data, ExecuteEvents.scrollHandler);
        // 놓기보다 먼저 처리해야 마지막 이동이 빠지지 않는다.
        if (dragged && data.delta != Vector2.zero) ExecuteEvents.Execute(dragged, data, ExecuteEvents.dragHandler);
        while (edges.TryDequeue(out var e))
        {
            EventTime = e.time;
            if (e.down) Press(top);
            else Release(top);
        }
        DesktopWindow.SetClickThrough(!top && !pressed);
        CloseByEscape(top || pressed);
    }

    /// 마지막으로 만진 것이 게임이면 Esc로 맨 앞 창부터 닫는다. 낚은 카드는 고르기 전에는 닫을 수 없다.
    void CloseByEscape(bool onGame)
    {
        Popup front = null;
        foreach (var p in popups)
            if (p.gameObject.activeSelf && (!front || p.transform.GetSiblingIndex() > front.transform.GetSiblingIndex())) front = p;
        if (EscapeKey.Pressed(onGame, front && DesktopWindow.Visible)) front.Toggle();
    }

    void Hover(GameObject top)
    {
        // 누른 뒤 목록이 새로 그려지면 마우스 밑의 칸이 바뀐다. 새로 올린 것이 아니다
        bool redrawn = hovered is not null && !hovered;
        if (redrawn) hovered = null;
        // 누르고 있는 동안에는 다른 단추에 반응하지 않는다
        var next = pressed ? hovered : ExecuteEvents.GetEventHandler<IPointerEnterHandler>(top);
        if (next == hovered) return;
        if (hovered) ExecuteEvents.Execute(hovered, data, ExecuteEvents.pointerExitHandler);
        if (next) ExecuteEvents.Execute(next, data, ExecuteEvents.pointerEnterHandler);
        hovered = next;
        // 마우스가 멈춰 있는데 창이 열리거나 닫혀 밑에 온 단추도 세지 않는다
        if (!redrawn && data.delta != Vector2.zero && CanPress(next)) Hovered?.Invoke(next);
    }

    static bool CanPress(GameObject g) => g && g.TryGetComponent<Button>(out var b) && b.IsInteractable();

    void Press(GameObject top)
    {
        if (!top) return;
        EscapeKey.Arm();
        // 창 안의 단추나 칸을 눌러도 그 창이 맨 앞으로 온다
        var window = top.GetComponentInParent<Window>();
        if (window) window.transform.SetAsLastSibling();
        data.pressPosition = data.position;
        data.pointerPressRaycast = data.pointerCurrentRaycast;
        pressed = top;
        ExecuteEvents.ExecuteHierarchy(top, data, ExecuteEvents.pointerDownHandler);
        dragged = ExecuteEvents.GetEventHandler<IDragHandler>(top);
        if (dragged) ExecuteEvents.Execute(dragged, data, ExecuteEvents.beginDragHandler);
    }

    void Release(GameObject top)
    {
        if (pressed)
        {
            ExecuteEvents.ExecuteHierarchy(pressed, data, ExecuteEvents.pointerUpHandler);
            var click = ExecuteEvents.GetEventHandler<IPointerClickHandler>(pressed);
            // 끌고 나서 놓은 것은 클릭이 아니다. 지도의 섬은 마우스를 따라 움직여 늘 그 위에서 놓인다
            bool moved = dragged && (data.position - data.pressPosition).magnitude > EventSystem.current.pixelDragThreshold;
            if (!moved && click && top && click == ExecuteEvents.GetEventHandler<IPointerClickHandler>(top))
            {
                bool sound = CanPress(click); // 누르고 나면 사라지는 단추도 있다
                ExecuteEvents.Execute(click, data, ExecuteEvents.pointerClickHandler);
                if (sound) Clicked?.Invoke(click);
            }
        }
        if (dragged) ExecuteEvents.Execute(dragged, data, ExecuteEvents.endDragHandler);
        pressed = dragged = null;
    }
}
