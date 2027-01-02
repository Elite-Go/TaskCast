using UnityEngine;

/// 눈에 띄게 이따금 두 번 폴짝이는 빨간 느낌표. 클릭을 받지 않는다.
public class GuideMark : MonoBehaviour
{
    [Tooltip("튀어오르는 높이 (그림 픽셀)")] [SerializeField] float height = 4;
    [Tooltip("한 번 튀는 시간(초)")] [SerializeField] float hop = 0.3f;
    [Tooltip("두 번 튀고 다시 튈 때까지(초)")] [SerializeField] float every = 1.8f;

    RectTransform t;
    Vector2 home;

    void Awake() => Find();

    // 꺼진 채로 시작하면 깨어나기 전에 옮겨질 수 있다
    void Find()
    {
        if (t) return;
        t = (RectTransform)transform;
        home = t.anchoredPosition;
    }

    /// 느낌표를 옮긴다.
    public void Place(Vector2 spot)
    {
        Find();
        home = spot;
        Update();
    }

    void Update()
    {
        float n = Time.unscaledTime % every / hop;
        t.anchoredPosition = home + Vector2.up * (n < 2 ? Mathf.Round(height * Mathf.Sin(n % 1 * Mathf.PI)) : 0);
    }
}
