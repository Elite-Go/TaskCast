using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;

/// 마우스를 올리면 살짝 떠오르고, 고르면 튀어 오르며 외곽선이 숨 쉬듯 빛난다. 단추가 있는 칸이면 어디든 붙일 수 있다.
[RequireComponent(typeof(Button))]
public class SelectEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    /// 용수철의 빠르기와 출렁임. 출렁임은 1이면 없고 작을수록 크다.
    const float Speed = 16, Damping = 0.55f;

    [SerializeField] Image outline;
    [Tooltip("떠오르고 커지는 것")] [SerializeField] RectTransform body;
    [Header("마우스를 올렸을 때")]
    [SerializeField] Color hoverColor = new(1, 1, 1, 0.6f);
    [Tooltip("떠오르는 높이 (그림 픽셀)")] [SerializeField] float lift = 2;
    [Header("골랐을 때")]
    [Tooltip("외곽선이 오가는 두 색")] [SerializeField] Color bright = Color.white;
    [SerializeField] Color dim = Color.yellow;
    [Tooltip("한 번 밝아졌다 어두워지는 시간(초)")] [SerializeField] float breathTime = 1.4f;
    [Tooltip("커지는 단계. 1이면 그림 한 픽셀이 화면에서 한 픽셀 더 커진다. 0이면 튀기만 한다")] [SerializeField] int grow = 1;
    [Tooltip("고르는 순간 튀는 세기")] [SerializeField] float kick = 3;

    Button button;
    Vector2 home;
    bool selected, hovered;
    float since, size = 1, sizeSpeed, rise, riseSpeed;

    public bool Selected
    {
        set
        {
            if (value && !selected)
            {
                since = Time.unscaledTime;
                sizeSpeed += kick;
            }
            selected = value;
        }
    }

    void Awake()
    {
        button = GetComponent<Button>();
        home = body.anchoredPosition;
        outline.enabled = false;
        outline.color = Color.clear;
    }

    public void OnPointerEnter(PointerEventData e) => hovered = true;
    public void OnPointerExit(PointerEventData e) => hovered = false;

    // 창이 닫히면 마우스가 벗어났다는 신호가 오지 않는다
    void OnDisable()
    {
        hovered = selected = false;
        size = 1;
        sizeSpeed = rise = riseSpeed = 0;
        outline.color = Color.clear;
        Apply();
    }

    void Update()
    {
        float dt = Mathf.Min(Time.unscaledDeltaTime, 1 / 30f), zoom = outline.canvas.scaleFactor;
        bool over = hovered && button.interactable;
        // 멈췄을 때 그림 한 픽셀이 화면에서 정수 픽셀이 되어야 모양이 고르다
        bool moving = Spring(ref size, ref sizeSpeed, selected ? (zoom + grow) / zoom : 1, dt);
        moving |= Spring(ref rise, ref riseSpeed, over ? lift : 0, dt);
        if (moving) OnDemandRendering.renderFrameInterval = 1; // 움직이는 동안은 60번 그린다

        float wave = 0.5f + 0.5f * Mathf.Cos((Time.unscaledTime - since) / breathTime * 2 * Mathf.PI);
        var want = selected ? Color.Lerp(dim, bright, wave) : over ? hoverColor : new Color(outline.color.r, outline.color.g, outline.color.b, 0);
        outline.color = Color.Lerp(outline.color, want, 1 - Mathf.Exp(-14 * dt));
        Apply();
    }

    void Apply()
    {
        outline.enabled = outline.color.a > 0.02f;
        body.localScale = Vector3.one * size;
        body.anchoredPosition = home + Vector2.up * rise;
    }

    /// 용수철처럼 목표로 다가간다. 아직 움직이면 true.
    static bool Spring(ref float value, ref float speed, float target, float dt)
    {
        speed += ((target - value) * Speed * Speed - speed * 2 * Damping * Speed) * dt;
        value += speed * dt;
        if (Mathf.Abs(target - value) > 0.004f || Mathf.Abs(speed) > 0.05f) return true;
        (value, speed) = (target, 0);
        return false;
    }
}
