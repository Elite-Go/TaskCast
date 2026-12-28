using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

/// 정해진 물 안을 정수 픽셀로 오간다. 그림은 오른쪽을 본다.
public class Swimmer : MonoBehaviour
{
    class Swim
    {
        public Vector2 at, goal;
        public float speed, phase, facing = 1;
    }

    /// 화면은 상태가 바뀔 때마다 다시 그려지므로, 물고기의 위치는 수조와 물고기별로 따로 기억한다.
    static readonly Dictionary<RectInt, ConditionalWeakTable<Catch, Swim>> memory = new();

    RectInt water;
    Swim s;
    RectTransform t;

    public static void Add(Image fish, Catch who, RectInt water)
    {
        var me = fish.gameObject.AddComponent<Swimmer>();
        fish.material = Ui.Wave;
        me.t = fish.rectTransform;
        me.t.pivot = new Vector2(0.5f, 0.5f);
        me.water = water;
        if (!memory.TryGetValue(water, out var tank)) memory[water] = tank = new();
        if (!tank.TryGetValue(who, out me.s))
            tank.Add(who, me.s = new Swim { speed = Random.Range(4f, 9f), phase = Random.value * 6, at = me.Spot(), goal = me.Spot() });
        me.Update();
    }

    Vector2 Spot()
    {
        var half = t.sizeDelta / 2;
        return new Vector2(
            water.x + Mathf.Lerp(half.x, Mathf.Max(half.x, water.width - half.x), Random.value),
            water.y + 1 + Mathf.Lerp(half.y, Mathf.Max(half.y, water.height - half.y - 2), Random.value));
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
