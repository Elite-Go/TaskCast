using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

/// 부모 영역 안을 정수 픽셀로 오간다. 그림은 오른쪽을 본다.
[RequireComponent(typeof(Image))]
public class Swimmer : MonoBehaviour
{
    class Swim
    {
        public Vector2 at, goal;
        public float speed, phase, facing = 1;
    }

    /// 화면은 상태가 바뀔 때마다 다시 그려지므로, 물고기의 위치는 영역과 물고기별로 따로 기억한다.
    static readonly Dictionary<RectTransform, ConditionalWeakTable<Catch, Swim>> memory = new();

    RectTransform t, water;
    Swim s;

    public Image Begin(Catch who, Sprite sprite)
    {
        var image = GetComponent<Image>();
        image.sprite = sprite;
        image.SetNativeSize();
        t = image.rectTransform;
        water = (RectTransform)t.parent;
        if (!memory.TryGetValue(water, out var tank)) memory[water] = tank = new();
        if (!tank.TryGetValue(who, out s))
            tank.Add(who, s = new Swim { speed = Random.Range(4f, 9f), phase = Random.value * 6, at = Spot(), goal = Spot() });
        Update();
        return image;
    }

    Vector2 Spot()
    {
        Vector2 half = t.sizeDelta / 2, size = water.rect.size;
        return new Vector2(
            Mathf.Lerp(half.x, Mathf.Max(half.x, size.x - half.x), Random.value),
            1 + Mathf.Lerp(half.y, Mathf.Max(half.y, size.y - half.y - 2), Random.value));
    }

    void Update()
    {
        s.at = Vector2.MoveTowards(s.at, s.goal, s.speed * Time.deltaTime);
        if (Vector2.Distance(s.at, s.goal) < 1) s.goal = Spot();
        float dx = s.goal.x - s.at.x;
        if (Mathf.Abs(dx) > 2) s.facing = Mathf.Sign(dx);
        t.localScale = new Vector3(s.facing, 1, 1);
        // 홀수 크기 그림의 가운데가 반 픽셀에 오지 않게 왼쪽 아래 모서리를 정수에 맞춘다.
        var corner = s.at - t.sizeDelta / 2 + Vector2.up * Mathf.Sin(Time.time * 1.7f + s.phase);
        t.anchoredPosition = new Vector2(Mathf.Round(corner.x), Mathf.Round(corner.y)) + t.sizeDelta / 2;
    }
}
