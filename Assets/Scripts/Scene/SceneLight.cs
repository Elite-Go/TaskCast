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
    [SerializeField] Look day;
    [SerializeField] Look dusk, night;

    float strength;
    Daylight shown;

    void Awake() => Show(DaylightClock.Now);

    public void Show(Daylight time)
    {
        shown = time;
        var look = time switch { Daylight.Dusk => dusk, Daylight.Night => night, _ => day };
        ambient.color = look.ambient;
        ambient.intensity = look.ambientIntensity;
        sun.color = look.sun;
        sun.intensity = look.sunIntensity;
        sun.transform.localPosition = look.sunPosition;
        strength = look.lantern;
        lantern.gameObject.SetActive(strength > 0);
        reflection.gameObject.SetActive(strength > 0);
        Burn(1);
        foreach (var g in lit) g.SetActive(strength > 0);
    }

    // 불빛은 부드럽게 흐르지 않고 짧게 멈췄다 바뀐다
    void Update()
    {
        if (shown != DaylightClock.Now) Show(DaylightClock.Now);
        Burn(1 + flicker * (Mathf.PerlinNoise1D(Mathf.Floor(Time.time * 8) * 0.37f) * 2 - 1));
    }

    void Burn(float amount)
    {
        lantern.intensity = strength * amount;
        reflection.intensity = strength * reflected * amount;
    }
}
