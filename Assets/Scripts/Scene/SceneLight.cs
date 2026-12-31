using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

/// 낚시터의 조명. 그림에는 빛이 없고, 여기 값과 노멀맵이 밝은 면과 그늘을 만든다. 창과 HUD는 받지 않는다.
public class SceneLight : MonoBehaviour
{
    [Serializable]
    public class Look
    {
        [Tooltip("그늘까지 고르게 비추는 빛")] public Color ambient = Color.white;
        public float ambientIntensity = 1;
        [Tooltip("해나 달. 방향이 있어 노멀맵이 드러난다")] public Color sun = Color.white;
        public float sunIntensity;
        [Tooltip("해나 달의 자리 (낚시터 왼쪽 아래 기준)")] public Vector2 sunPosition;
        [Tooltip("0이면 등불을 끈다")] public float lantern;
    }

    [SerializeField] Light2D ambient, sun, lantern;
    [Tooltip("물에 비친 등불. 등불과 함께 켜지고 일렁인다")] [SerializeField] Light2D reflection;
    [Tooltip("등불에 대한 반사의 세기")] [SerializeField] float reflected = 1.1f;
    [Tooltip("등불이 켜졌을 때만 보이는 것 (유리, 빛무리)")] [SerializeField] GameObject[] lit;
    [Tooltip("등불이 일렁이는 정도")] [SerializeField] float flicker = 0.06f;
    [Header("시간대별 빛")]
    [Tooltip("게임 속 하루의 길이(초)")] [SerializeField] float dayLength = 600;
    [Tooltip("낮에서 해 질 녘으로 갈 때 해가 떠오르는 높이. 낚시터에 너무 가까워지지 않게 한다")] [SerializeField] float sunArc = 8;
    [SerializeField] Look day;
    [SerializeField] Look dusk, night;

    float strength;
    /// 등불이 켜진 정도. 낮은 0, 밤은 1.
    public float Dark => strength / Mathf.Max(dusk.lantern, night.lantern);
    SpriteRenderer[] glow;
    float[] glowAlpha;

    void Awake()
    {
        glow = Array.ConvertAll(lit, g => g.GetComponent<SpriteRenderer>());
        glowAlpha = Array.ConvertAll(glow, g => g.color.a);
        Update();
    }

    public void Show(Daylight time) => Blend(time, time, 0);

    /// from에서 to로 t(0~1)만큼 넘어간 빛.
    void Blend(Daylight from, Daylight to, float t)
    {
        Look a = Of(from), b = Of(to);
        ambient.color = Color.Lerp(a.ambient, b.ambient, t);
        ambient.intensity = Mathf.Lerp(a.ambientIntensity, b.ambientIntensity, t);
        // 새벽에는 달이 진 자리에서 해가 뜨는 쪽으로 빛이 하늘을 가로지르지 않게, 어두워진 사이에 바꾼다
        bool dawn = from == Daylight.Night && to == Daylight.Day;
        float s = dawn ? Mathf.Round(t) : t;
        sun.color = Color.Lerp(a.sun, b.sun, s);
        sun.intensity = Mathf.Lerp(a.sunIntensity, b.sunIntensity, t) * (dawn ? Mathf.Abs(1 - 2 * t) : 1);
        float arc = from == Daylight.Day && to == Daylight.Dusk ? sunArc * 4 * t * (1 - t) : 0;
        sun.transform.localPosition = Vector2.Lerp(a.sunPosition, b.sunPosition, s) + Vector2.up * arc;
        strength = Mathf.Lerp(a.lantern, b.lantern, t);
        lantern.gameObject.SetActive(strength > 0);
        reflection.gameObject.SetActive(strength > 0);
        Burn(1);
        foreach (var g in lit) g.SetActive(strength > 0);
    }

    Look Of(Daylight time) => time switch { Daylight.Dusk => dusk, Daylight.Night => night, _ => day };

    // 불빛은 부드럽게 흐르지 않고 짧게 멈췄다 바뀐다
    void Update()
    {
        if (DaylightClock.Forced is { } fixedTime) Show(fixedTime);
        else
        {
            var (from, to, mix) = DaylightClock.At(Session.Now, dayLength);
            Blend(from, to, Mathf.SmoothStep(0, 1, mix));
        }
        for (int i = 0; i < glow.Length; i++)
        {
            var c = glow[i].color;
            c.a = glowAlpha[i] * Dark;
            glow[i].color = c;
        }
        Burn(1 + flicker * (Mathf.PerlinNoise1D(Mathf.Floor(Time.time * 8) * 0.37f) * 2 - 1));
    }

    void Burn(float amount)
    {
        lantern.intensity = strength * amount;
        reflection.intensity = strength * reflected * amount;
    }
}
