using System.Collections.Generic;
using UnityEngine;

/// 월드마다 떠다니는 것: 반딧불이, 물방울, 눈, 반짝이. 종류와 그림과 수는 WorldData에서 고른다.
/// 자리는 시각과 번호로만 정하므로 상태를 들고 있지 않는다. 길이의 단위는 모두 그림 픽셀이다.
public class MoodView : MonoBehaviour, IGameView
{
    const float Pixel = 1 / 16f;
    /// 물방울은 땅 그림 뒤에 두어 물 모양대로 가려지게 하고, 나머지는 맨 앞에 둔다.
    const int BehindGround = 5, Front = 18;

    [Tooltip("하나하나의 본보기")] [SerializeField] SpriteRenderer mote;
    [Tooltip("반딧불이가 어두워진 정도를 알아내는 조명")] [SerializeField] SceneLight sky;

    readonly List<SpriteRenderer> motes = new();
    Session session;
    WorldData shown;

    public void Bind(Session session)
    {
        this.session = session;
        mote.gameObject.SetActive(false);
    }

    void Update()
    {
        if (shown != session.World) Fill(session.World);
        for (int i = 0; i < motes.Count; i++) Place(motes[i], i, Time.time);
    }

    void Fill(WorldData world)
    {
        shown = world;
        foreach (var m in motes) Destroy(m.gameObject);
        motes.Clear();
        for (int i = 0; i < world.moodCount; i++)
        {
            var m = Instantiate(mote, transform);
            m.sortingOrder = world.mood == Mood.물방울 ? BehindGround : Front;
            m.gameObject.SetActive(true);
            motes.Add(m);
        }
    }

    void Place(SpriteRenderer m, int i, float t)
    {
        Vector2 p;
        float glow; // 0이면 보이지 않고 1이면 가장 밝다
        switch (shown.mood)
        {
            case Mood.반딧불이:
                p = new Vector2(5 + 130 * Rand(i, 0), 30 + 32 * Rand(i, 1));
                p += new Vector2(9 * Mathf.Sin(t * (0.3f + 0.3f * Rand(i, 2)) + 6 * Rand(i, 3)), 4 * Mathf.Sin(t * (0.5f + 0.4f * Rand(i, 4)) + 6 * Rand(i, 5)));
                glow = sky.Dark * Mathf.Clamp01(1.5f * Mathf.Sin(t * (0.8f + 0.7f * Rand(i, 6)) + 6 * Rand(i, 7)));
                break;
            case Mood.물방울:
            {
                var (n, k) = Cycle(i, t, 3.5f, 6.5f);
                p = new Vector2(56 + 42 * Rand(i, n) + 1.5f * Mathf.Sin(k * 14 + i), 6 + 17 * k);
                glow = 0.8f;
                break;
            }
            case Mood.눈:
            {
                var (n, k) = Cycle(i, t, 7, 12);
                p = new Vector2(150 * Rand(i, n) - 10 * k + 4 * Mathf.Sin(k * 9 + i), Mathf.Lerp(78, 26, k));
                glow = Mathf.Clamp01(8 * Mathf.Min(k, 1 - k));
                break;
            }
            default:
            {
                var (n, k) = Cycle(i, t, 1.8f, 4);
                // 셋 중 하나는 물속에서 반짝인다
                p = i % 3 == 0 ? new Vector2(54 + 44 * Rand(i, n), 9 + 11 * Rand(i, n + 1)) : new Vector2(2 + 136 * Rand(i, n), 30 + 44 * Rand(i, n + 1));
                glow = Mathf.Sin(k * Mathf.PI);
                break;
            }
        }
        var sprites = shown.moodSprites;
        // 빛나는 것은 밝을수록 큰 그림을 쓰고, 물방울과 눈은 저마다 크기가 다르다
        bool shines = shown.mood is Mood.반딧불이 or Mood.반짝이;
        m.sprite = sprites[shines ? Mathf.Min(sprites.Length - 1, (int)(glow * sprites.Length)) : i % sprites.Length];
        m.color = new Color(1, 1, 1, Mathf.Ceil(glow * 4) / 4);
        m.transform.localPosition = new Vector3(Mathf.Round(p.x), Mathf.Round(p.y)) * Pixel;
    }

    /// min~max초마다 되풀이한다. n은 몇 번째인지, k는 그 안에서 0에서 1까지.
    static (int n, float k) Cycle(int i, float t, float min, float max)
    {
        float c = t / Mathf.Lerp(min, max, Rand(i, 8)) + Rand(i, 9);
        return ((int)c, c % 1);
    }

    static float Rand(int i, int k) => Mathf.Repeat(Mathf.Sin(i * 12.9898f + k * 78.233f) * 43758.547f, 1);
}
