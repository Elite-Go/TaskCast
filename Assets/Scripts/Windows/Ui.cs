using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

/// 화면을 채울 때 함께 쓰는 도우미. 화면의 모양은 씬과 프리팹에 있다.
public static class Ui
{
    public static void Clear(Transform t)
    {
        foreach (Transform c in t) Object.Destroy(c.gameObject);
    }

    /// 코인을 1.5K, 12K, 1.2M처럼 줄여 쓴다. 가진 것보다 많아 보이지 않게 버림한다.
    public static string Coins(int n)
    {
        string unit = n >= 1_000_000 ? "M" : n >= 1000 ? "K" : "";
        int tenth = unit == "M" ? 100_000 : 100;
        return unit == "" ? n.ToString() : (n / tenth / 10m).ToString("0.#", CultureInfo.InvariantCulture) + unit;
    }

    /// 남은 시간을 4:59처럼 쓴다.
    public static string Clock(long seconds) => $"{seconds / 60}:{seconds % 60:00}";

    /// 그림을 원래 크기로 바꿔 끼운다. 가운데를 기준으로 하되 모서리를 정수 픽셀에 맞춘다.
    public static void Put(Image image, Sprite sprite)
    {
        image.sprite = sprite;
        var t = image.rectTransform;
        t.sizeDelta = sprite.rect.size;
        var c = t.anchoredPosition;
        t.anchoredPosition = new Vector2(Mathf.Floor(c.x) + t.sizeDelta.x % 2 / 2, Mathf.Floor(c.y) + t.sizeDelta.y % 2 / 2);
    }
}
