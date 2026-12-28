using UnityEngine;
using UnityEngine.UI;

/// 정해진 물 안을 정수 픽셀로 오간다. 그림은 오른쪽을 본다.
public class Swimmer : MonoBehaviour
{
    RectInt water;
    Vector2 at, goal;
    float speed, phase;
    RectTransform t;

    public static Swimmer Add(Image fish, RectInt water)
    {
        var s = fish.gameObject.AddComponent<Swimmer>();
        fish.material = Ui.Wave;
        s.t = fish.rectTransform;
        s.t.pivot = new Vector2(0.5f, 0.5f);
        s.water = water;
        s.speed = Random.Range(4f, 9f);
        s.phase = Random.value * 6;
        s.at = s.Spot();
        s.goal = s.Spot();
        s.Update();
        return s;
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
        at = Vector2.MoveTowards(at, goal, speed * Time.deltaTime);
        if (Vector2.Distance(at, goal) < 1) goal = Spot();
        float dx = goal.x - at.x;
        if (Mathf.Abs(dx) > 2) t.localScale = new Vector3(Mathf.Sign(dx), 1, 1);
        // 홀수 크기 그림의 가운데가 반 픽셀에 오지 않게 왼쪽 아래 모서리를 정수에 맞춘다.
        var corner = at - t.sizeDelta / 2 + Vector2.up * Mathf.Sin(Time.time * 1.7f + phase);
        t.anchoredPosition = new Vector2(Mathf.Round(corner.x), Mathf.Round(corner.y)) + t.sizeDelta / 2;
    }
}
