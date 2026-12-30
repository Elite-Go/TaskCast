using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// 제목 줄을 끌어 화면 어디로든 옮기는 창. 다른 창의 테두리에 가까이 가면 달라붙는다.
/// 누른 창을 맨 앞으로 가져오는 일은 Pointer가 한다.
public class Window : MonoBehaviour
{
    [Tooltip("끌 수 있는 제목 줄")] [SerializeField] DragArea title;
    [SerializeField] ScreenLayout layout;
    [Tooltip("다른 창이나 화면 끝에 이만큼 가까워지면 달라붙는다 (그림 픽셀)")] [SerializeField] float snapRange = 6;

    RectTransform t;
    Vector2 home, start;
    float zoom;

    Rect Area => new(t.anchoredPosition, t.sizeDelta);

    void Awake()
    {
        t = (RectTransform)transform;
        home = t.anchoredPosition;
        title.begin = _ => start = t.anchoredPosition;
        // 달라붙기 전의 자리에서 계산하므로 더 끌면 언제든 떨어진다
        title.drag = e => t.anchoredPosition = Snap(new Rect(start + (e.position - e.pressPosition) / t.lossyScale.x, t.sizeDelta), Edges(), snapRange);
    }

    IEnumerable<Rect> Edges()
    {
        var screen = new Rect(Vector2.zero, ((RectTransform)t.parent).rect.size);
        return t.parent.GetComponentsInChildren<Window>().Where(w => w != this).Select(w => w.Area).Append(screen);
    }

    /// 가까운 테두리에 붙인 자리. 옆에 나란히 붙거나 같은 쪽 끝을 맞춘다. 가로와 세로는 따로 정한다.
    public static Vector2 Snap(Rect me, IEnumerable<Rect> others, float range)
    {
        var move = Vector2.positiveInfinity;
        foreach (var o in others)
            for (int a = 0; a < 2; a++)
            {
                int b = 1 - a;
                if (me.min[b] > o.max[b] + range || me.max[b] < o.min[b] - range) continue;
                foreach (float d in new[] { o.min[a] - me.max[a], o.max[a] - me.min[a], o.min[a] - me.min[a], o.max[a] - me.max[a] })
                    if (Mathf.Abs(d) <= range && Mathf.Abs(d) < Mathf.Abs(move[a])) move[a] = d;
            }
        for (int a = 0; a < 2; a++)
            if (float.IsInfinity(move[a])) move[a] = 0;
        return me.position + move;
    }

    /// 씬에서 낚시터 옆에 둔 자리로 옮긴다.
    public void PlaceNearPond()
    {
        t.anchoredPosition = home + layout.Shift;
        zoom = t.lossyScale.x;
    }

    // 화면 밖으로 나가지 않게 한다. 크기가 바뀌거나 다른 모니터로 옮겨 가도 마찬가지다
    void LateUpdate()
    {
        // 화면 크기 설정이 바뀌어도 모니터에서 보이던 자리에 둔다
        if (zoom != t.lossyScale.x) t.anchoredPosition *= zoom / t.lossyScale.x;
        zoom = t.lossyScale.x;
        var room = Vector2.Max(Vector2.zero, ((RectTransform)t.parent).rect.size - t.sizeDelta);
        var p = Vector2.Max(Vector2.zero, Vector2.Min(room, t.anchoredPosition));
        t.anchoredPosition = new Vector2(Mathf.Floor(p.x), Mathf.Floor(p.y));
    }
}
