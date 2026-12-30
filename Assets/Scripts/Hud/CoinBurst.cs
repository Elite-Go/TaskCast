using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

/// 물고기를 팔거나 납품하면 누른 자리에서 코인이 퍼졌다가 낚시터의 코인으로 모인다. 보여 주기만 하고, 코인은 이미 저장돼 있다.
public class CoinBurst : MonoBehaviour, IGameView
{
    [Tooltip("날아가는 코인의 본보기")] [SerializeField] Image coin;
    [Tooltip("코인이 모이는 곳")] [SerializeField] RectTransform target;
    [Tooltip("가장 많이 날아가는 수. 적게 벌면 적게 날아간다")] [SerializeField] int most = 16;
    [Tooltip("퍼지는 거리 (그림 픽셀)")] [SerializeField] float spread = 24;
    [Tooltip("퍼지는 시간과 모이는 시간(초)")] [SerializeField] float spreadTime = 0.3f, gatherTime = 0.4f;

    public void Bind(Session session)
    {
        coin.gameObject.SetActive(false);
        session.Earned += Play;
    }

    void Play(int amount)
    {
        var from = DesktopWindow.Cursor();
        int count = Mathf.Min(most, 5 + amount / 20);
        for (int i = 0; i < count; i++) StartCoroutine(Fly(from, i * 0.02f));
    }

    IEnumerator Fly(Vector2 from, float delay)
    {
        var t = Instantiate(coin, transform).rectTransform;
        t.gameObject.SetActive(true);
        float zoom = t.lossyScale.x, start = Time.unscaledTime, time;
        var far = from + Random.insideUnitCircle.normalized * (Random.Range(0.35f, 1) * spread * zoom);
        while ((time = Time.unscaledTime - start) < spreadTime + delay + gatherTime)
        {
            OnDemandRendering.renderFrameInterval = 1; // 나는 동안은 60번 그린다
            float a = 1 - Mathf.Clamp01(time / spreadTime), b = Mathf.Clamp01((time - spreadTime - delay) / gatherTime);
            var p = Vector2.Lerp(Vector2.Lerp(from, far, 1 - a * a), target.TransformPoint(target.rect.center), b * b);
            t.position = new Vector2(Mathf.Round(p.x / zoom), Mathf.Round(p.y / zoom)) * zoom;
            yield return null;
        }
        Destroy(t.gameObject);
    }
}
