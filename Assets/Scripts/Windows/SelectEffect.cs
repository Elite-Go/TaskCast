using UnityEngine;
using UnityEngine.UI;

/// 고른 것에 외곽선을 두르고 한 단계 크게 만든다. 다른 창의 칸에 붙여도 된다.
public class SelectEffect : MonoBehaviour
{
    [Tooltip("그림 뒤에 놓인 외곽선")] [SerializeField] Image outline;
    [Tooltip("커지는 것. 외곽선도 이 안에 있어야 한다")] [SerializeField] RectTransform body;
    [Tooltip("외곽선이 오가는 두 색")] [SerializeField] Color bright = Color.white, dim = Color.yellow;
    [SerializeField] float blinkTime = 0.4f;

    bool selected;
    float since;

    public bool Selected
    {
        set
        {
            if (value && !selected) since = Time.unscaledTime;
            selected = value;
            Apply();
        }
    }

    void Update() => Apply();

    void Apply()
    {
        float t = Time.unscaledTime - since, zoom = outline.canvas.scaleFactor;
        outline.enabled = selected;
        outline.color = (int)(t / blinkTime) % 2 == 0 ? bright : dim;
        // 그림 한 픽셀이 화면에서 정수 픽셀로 커져야 모양이 고르다. 처음에는 한 단계 더 튀어나온다
        body.localScale = Vector3.one * (selected ? (zoom + (t < 0.08f ? 2 : 1)) / zoom : 1);
    }
}
