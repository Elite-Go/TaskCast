using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Game : MonoBehaviour
{
    Image box; int n;
    void Awake()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
        InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        DesktopWindow.Open(1240, 672, 640);
        var c = new GameObject("Canvas", typeof(Canvas)).GetComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        box = new GameObject("Box", typeof(Image)).GetComponent<Image>();
        box.transform.SetParent(c.transform, false);
        box.rectTransform.anchorMin = box.rectTransform.anchorMax = box.rectTransform.pivot = Vector2.zero;
        box.rectTransform.sizeDelta = new Vector2(672, 224);
        box.color = Color.gray;
        InputSystem.onEvent += (e, d) => { if (d is Mouse m && m.leftButton.ReadValueFromEvent(e, out var v) && v > 0) Debug.Log($"EVT t={e.time:F4} now={Time.realtimeSinceStartupAsDouble:F4}"); };
    }
    void Update()
    {
        DesktopWindow.Follow(0);
        var p = DesktopWindow.Cursor();
        DesktopWindow.SetClickThrough(!(p.x >= 0 && p.x < 672 && p.y >= 0 && p.y < 224));
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) { box.color = (++n & 1) == 1 ? new Color(.8f, .8f, .8f) : Color.gray; Debug.Log($"CLICK {n} at {p} screen {Screen.width}x{Screen.height}"); }
    }
}
