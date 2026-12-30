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
    [Tooltip("첫 코인이 닿는 시간(초)")] [SerializeField] float flyTime = 0.42f;
    [Tooltip("다음 코인이 늦게 닿는 간격(초)")] [SerializeField] float gap = 0.012f;

    public void Bind(Session session)
    {
        coin.gameObject.SetActive(false);
        session.Earned += Play;
    }

    void Play(int amount)
    {
        var from = DesktopWindow.Cursor();
        int count = Mathf.Min(most, 5 + amount / 20);
        for (int i = 0; i < count; i++) StartCoroutine(Fly(from, flyTime + i * gap));
    }

    /// 빠르게 튀어 나가다가 멈추지 않고 휘어지며 빨려 들어간다.
    IEnumerator Fly(Vector2 from, float duration)
    {
        var t = Instantiate(coin, transform).rectTransform;
        t.gameObject.SetActive(true);
        float start = Time.unscaledTime, u;
        var burst = Random.insideUnitCircle.normalized * (Random.Range(0.35f, 1) * spread * t.lossyScale.x);
        while ((u = (Time.unscaledTime - start) / duration) < 1)
        {
            OnDemandRendering.renderFrameInterval = 1; // 나는 동안은 60번 그린다
            float left = 1 - u;
            var p = Vector2.Lerp(from + burst * (1 - left * left * left), target.TransformPoint(target.rect.center), u * u * u);
            t.position = new Vector2(Mathf.Round(p.x), Mathf.Round(p.y));
            yield return null;
        }
        Destroy(t.gameObject);
    }
}
