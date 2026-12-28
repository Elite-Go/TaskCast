using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// 왼쪽 아래를 (0, 0)으로 하는 정수 픽셀 배치 도우미.
public static class Ui
{
    public static readonly Color Ink = new Color32(0x6a, 0x44, 0x58, 255), Dim = new Color32(0x7d, 0x66, 0x62, 255), Plum = new Color32(0x43, 0x30, 0x3f, 255),
        Cream = new Color32(0xf6, 0xf2, 0xd3, 255), Title = new Color32(0xa4, 0x52, 0x5a, 255), Gold = new Color32(0xff, 0xf0, 0xa0, 255);
    public static readonly Color[] GradeColor =
    {
        new Color32(0x9a, 0x94, 0x86, 255), new Color32(0x7a, 0x9a, 0x4c, 255), new Color32(0x5a, 0x8f, 0xc0, 255),
        new Color32(0xa5, 0x74, 0xb8, 255), new Color32(0xe2, 0xa0, 0x3a, 255),
    };

    // Galmuri는 정해진 크기(9는 10px, 11은 12px)에서만 픽셀이 또렷하다. 그래서 요청한 크기를 둘 중 하나로 맞춘다.
    static (string name, int size) Font(int size) => size < 10 ? ("Galmuri9", 10) : size == 10 ? ("Galmuri11", 12) : ("Galmuri11-Bold", 12);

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

    static Material wave;
    /// 헤엄치는 물고기가 함께 쓰는 물결.
    public static Material Wave => wave ? wave : wave = new Material(Resources.Load<Shader>("Shaders/FishWave"));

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
        var (name, px) = Font(size);
        t.font = Resources.Load<Font>("Fonts/" + name);
        t.fontSize = px;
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
        t.gameObject.AddComponent<Outline>().effectColor = Plum;
        return t;
    }

    public static Button Btn(Image image, Action click)
    {
        var b = image.gameObject.AddComponent<Button>();
        b.navigation = new Navigation { mode = Navigation.Mode.None };
        var colors = b.colors;
        colors.disabledColor = Color.white; // 꺼진 단추는 색을 곱하지 않고 그림을 바꾼다
        b.colors = colors;
        b.onClick.AddListener(() => click());
        return b;
    }

    public static Button Btn(Transform parent, string text, int x, int y, int w, int h, Action click, bool enabled = true, string art = "ui_button", string off = "ui_button_off")
    {
        var b = Btn(Box(parent, enabled ? art : off, x, y, w, h), click);
        b.interactable = enabled;
        Label(b.transform, text, 0, (h - 13) / 2 + 1, w, 9, TextAnchor.MiddleCenter, (enabled ? art : off) switch
        {
            "ui_button_off" => Dim,
            "ui_button" or "ui_button_gold" => Plum,
            _ => Cream,
        });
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
