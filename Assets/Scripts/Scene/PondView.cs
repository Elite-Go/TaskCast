using UnityEngine;

/// 연못에서 움직이는 것: 물고기 그림자, 찌, 줄, 물 튐, 입질 말풍선.
/// 씬에 놓인 자리를 기준으로 움직이므로 씬에서 옮기면 그대로 반영된다.
public class PondView : MonoBehaviour, IGameView
{
    /// 그림 한 픽셀의 월드 크기. 모든 그림이 같다.
    const float Pixel = 1 / 16f;

    [SerializeField] SpriteRenderer pondFish;
    [SerializeField] Transform bobber;
    [Tooltip("기다릴 때의 줄")] [SerializeField] GameObject line;
    [Tooltip("당길 때의 줄")] [SerializeField] GameObject linePull;
    [Tooltip("물 튐. 순서대로 한 번씩 보인다")] [SerializeField] GameObject[] splashes;
    [Tooltip("입질 말풍선")] [SerializeField] GameObject bite;
    [Header("움직임 (그림 픽셀)")]
    [Tooltip("싸울 때 물고기가 좌우로 오가는 폭")] [SerializeField] float fightSwim = 9;
    [Tooltip("물 튐 한 장이 보이는 시간(초)")] [SerializeField] float splashTime = 0.1f;

    Fishing fishing;
    Vector3 bobberHome, fishHome;
    float splashStart = -1, hitStart = -1;

    public void Bind(Session session)
    {
        fishing = session.Fishing;
        bobberHome = bobber.localPosition;
        fishHome = pondFish.transform.localPosition;
        session.PhaseChanged += Show;
        fishing.Judged += (judge, _) =>
        {
            if (judge != Judge.Miss) splashStart = hitStart = Time.time;
        };
    }

    void Show(Phase phase)
    {
        if (phase is Phase.Wait or Phase.Bite or Phase.Escaped or Phase.Stowed) splashStart = Time.time;
        bool cast = phase is Phase.Wait or Phase.Bite or Phase.Fight;
        bobber.gameObject.SetActive(cast);
        line.SetActive(cast && phase != Phase.Fight);
        linePull.SetActive(phase == Phase.Fight);
        bite.SetActive(phase == Phase.Bite);
        pondFish.gameObject.SetActive(phase is Phase.Bite or Phase.Fight);
        if (!pondFish.gameObject.activeSelf) return;
        pondFish.sprite = fishing.fish.sprite;
        // 꼬리만 흔들려면 셰이더가 아틀라스 안에서 이 물고기의 자리를 알아야 한다
        var r = pondFish.sprite.textureRect;
        pondFish.material.SetVector("_Rect", new Vector4(r.x, r.y, r.width, r.height));
    }

    void Update()
    {
        float t = Time.time;
        var swim = new Vector2(fishing.phase == Phase.Fight ? fightSwim * Mathf.Sin(t * 2.3f) : 0, 1.4f * Mathf.Sin(t * 3));
        pondFish.transform.localPosition = fishHome + Snap(swim);
        // 맞은 물고기는 움찔한다
        if (hitStart >= 0 && t - hitStart < 0.1f) pondFish.transform.localPosition += Snap(new Vector2(-2, 1));
        bobber.localPosition = bobberHome + Snap(Vector2.up * (fishing.phase == Phase.Bite ? Mathf.Sin(t * 14) - 2 : 0.6f * Mathf.Sin(t * 2)));

        int drop = splashStart < 0 ? splashes.Length : (int)((t - splashStart) / splashTime);
        for (int i = 0; i < splashes.Length; i++) splashes[i].SetActive(i == drop);
    }

    /// 그림 픽셀로 준 거리를 정수 픽셀에 맞춘 월드 거리로 바꾼다.
    static Vector3 Snap(Vector2 pixels) => new Vector3(Mathf.Round(pixels.x), Mathf.Round(pixels.y)) * Pixel;
}
