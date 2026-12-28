using UnityEngine;
using UnityEngine.UI;

/// 화면을 채울 때 함께 쓰는 도우미. 화면의 모양은 씬과 프리팹에 있다.
public static class Ui
{
    public static void Clear(Transform t)
    {
        foreach (Transform c in t) Object.Destroy(c.gameObject);
    }

    /// 그림을 원래 크기로 바꿔 끼운다. 가운데를 기준으로 하되 모서리를 정수 픽셀에 맞춘다.
    public static void Put(Image image, Sprite sprite)
    {
        image.sprite = sprite;
        image.SetNativeSize();
        var t = image.rectTransform;
        var c = t.anchoredPosition;
        t.anchoredPosition = new Vector2(Mathf.Floor(c.x) + t.sizeDelta.x % 2 / 2, Mathf.Floor(c.y) + t.sizeDelta.y % 2 / 2);
    }

    /// 왼쪽 아래 좌표로 새 그림을 놓는다.
    public static Image Picture(Transform parent, Sprite sprite, float x, float y)
    {
        var i = new GameObject(sprite.name, typeof(RectTransform)).AddComponent<Image>();
        i.transform.SetParent(parent, false);
        var t = i.rectTransform;
        t.anchorMin = t.anchorMax = t.pivot = Vector2.zero;
        i.sprite = sprite;
        i.SetNativeSize();
        t.anchoredPosition = new Vector2(x, y);
        PixelHit(i);
        return i;
    }

    /// 그려진 픽셀만 마우스를 받게 한다. 이 값은 씬에 저장되지 않아 실행할 때마다 넣는다.
    public static void PixelHit(Image i)
    {
        if (i.type != Image.Type.Simple || !i.raycastTarget || !i.sprite) return;
        if (i.sprite.texture.isReadable) i.alphaHitTestMinimumThreshold = 0.5f;
        else Debug.LogWarning($"{i.name}: 그림의 Read/Write가 꺼져 있어 투명한 부분도 클릭을 막습니다.", i.sprite.texture);
    }
}
