using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// 왼쪽 아래를 (0, 0)으로 하는 정수 픽셀 배치 도우미.
public static class Ui
{
    public static readonly Color Ink = new Color32(40, 40, 40, 255), Paper = new Color32(236, 236, 236, 255), Dim = new Color32(90, 90, 90, 255);
    public static readonly Color[] GradeColor =
    {
        new Color32(0x9a, 0x94, 0x86, 255), new Color32(0x7a, 0x9a, 0x4c, 255), new Color32(0x5a, 0x8f, 0xc0, 255),
        new Color32(0xa5, 0x74, 0xb8, 255), new Color32(0xe2, 0xa0, 0x3a, 255),
    };

    static Font font;
    // shortcut: Windows 기본 글꼴, 그림 교체 단계에서 Galmuri로 바꾼다.
    static Font Font => font ? font : font = Font.CreateDynamicFontFromOSFont("Malgun Gothic", 9);

    public static Sprite Art(string id)
    {
        var s = Resources.Load<Sprite>("Art/" + id);
        if (!s) Debug.LogError("그림 없음: " + id);
        return s;
    }

    public static RectTransform Group(Transform parent, string name, int x = 0, int y = 0, int w = 0, int h = 0)
    {
        var t = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
        t.SetParent(parent, false);
        Place(t, x, y, w, h);
        return t;
    }

    static void Place(RectTransform t, int x, int y, int w, int h)
    {
        t.anchorMin = t.anchorMax = t.pivot = Vector2.zero;
        t.anchoredPosition = new Vector2(x, y);
        t.sizeDelta = new Vector2(w, h);
    }

    /// 그림을 원래 크기로 놓는다. 그려진 픽셀만 마우스를 받는다.
    public static Image Img(Transform parent, string id, int x, int y)
    {
        var i = Group(parent, id, x, y).gameObject.AddComponent<Image>();
        i.sprite = Art(id);
        i.SetNativeSize();
        i.alphaHitTestMinimumThreshold = 0.5f;
        return i;
    }

    /// 가운데 좌표로 놓는다.
    public static Image Centered(Transform parent, string id, int cx, int cy)
    {
        var i = Img(parent, id, 0, 0);
        i.rectTransform.anchoredPosition = new Vector2(cx - (int)i.rectTransform.sizeDelta.x / 2, cy - (int)i.rectTransform.sizeDelta.y / 2);
        return i;
    }

    /// 크기가 늘어나는 판.
    public static Image Box(Transform parent, string id, int x, int y, int w, int h, Color? color = null)
    {
        var i = Group(parent, id, x, y, w, h).gameObject.AddComponent<Image>();
        i.sprite = Art(id);
        i.type = Image.Type.Sliced;
        i.color = color ?? Color.white;
        return i;
    }

    public static Text Label(Transform parent, string text, int x, int y, int w, int size = 9, TextAnchor align = TextAnchor.MiddleLeft, Color? color = null)
    {
        var t = Group(parent, "text", x, y, w, size + 4).gameObject.AddComponent<Text>();
        t.font = Font;
        t.fontSize = size;
        t.alignment = align;
        t.color = color ?? Ink;
        t.text = text;
        t.raycastTarget = false;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        return t;
    }

    /// 배경이 없는 곳의 글자는 어떤 바탕화면에서도 읽히게 테두리를 두른다.
    public static Text Outlined(Text t)
    {
        t.color = Color.white;
        t.gameObject.AddComponent<Outline>().effectColor = Ink;
        return t;
    }

    public static Button Btn(Image image, Action click)
    {
        var b = image.gameObject.AddComponent<Button>();
        b.navigation = new Navigation { mode = Navigation.Mode.None };
        var colors = b.colors;
        colors.disabledColor = new Color(0.8f, 0.8f, 0.8f); // 꺼진 이유가 읽히도록 반투명하게 하지 않는다
        b.colors = colors;
        b.onClick.AddListener(() => click());
        return b;
    }

    public static Button Btn(Transform parent, string text, int x, int y, int w, int h, Action click, bool enabled = true)
    {
        var b = Btn(Box(parent, "ui_button", x, y, w, h), click);
        b.interactable = enabled;
        Label(b.transform, text, 0, (h - 13) / 2 + 1, w, 9, TextAnchor.MiddleCenter, enabled ? Ink : Dim);
        return b;
    }

    public static void Clear(Transform t)
    {
        foreach (Transform c in t) UnityEngine.Object.Destroy(c.gameObject);
    }
}

/// 누른 순간을 입력 시각과 함께 알린다.
public class PressArea : MonoBehaviour, IPointerDownHandler
{
    public Action<double> pressed;
    public void OnPointerDown(PointerEventData e) => pressed(Pointer.EventTime);
}

public class DragArea : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public Action<PointerEventData> begin, drag, end;
    public void OnBeginDrag(PointerEventData e) => begin?.Invoke(e);
    public void OnDrag(PointerEventData e) => drag?.Invoke(e);
    public void OnEndDrag(PointerEventData e) => end?.Invoke(e);
}
