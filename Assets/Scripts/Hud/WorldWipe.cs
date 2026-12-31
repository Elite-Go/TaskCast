using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

/// 월드를 옮길 때 뾰족뾰족한 물결이 가로로 지나가며 낚시터를 지우고, 새 월드를 드러낸다.
/// 바탕화면을 가리지 않도록 색으로 덮지 않고 낚시터만 지운다. 창보다 뒤에 있어 창은 지워지지 않는다.
public class WorldWipe : MonoBehaviour
{
    [Tooltip("낚시터보다 넓은 물결. 가운데는 지우는 부분이고 양 끝이 뾰족하다")] [SerializeField] RectTransform wave;
    [Tooltip("지우는 시간, 비어 있는 시간, 드러내는 시간(초)")] [SerializeField] float cover = 0.42f, hold = 0.08f, reveal = 0.55f;

    /// 물결이 지나가기 시작했다.
    public event Action Began;

    bool playing;

    void Awake() => wave.gameObject.SetActive(false);

    /// 오른쪽(1)이나 왼쪽(-1)으로 지나간다. 낚시터가 다 지워지면 covered를 부른다.
    public void Play(int direction, Action covered)
    {
        if (!playing) StartCoroutine(Run(direction, covered));
    }

    IEnumerator Run(int direction, Action covered)
    {
        playing = true;
        wave.gameObject.SetActive(true);
        Began?.Invoke();
        float away = (((RectTransform)transform).rect.width + wave.rect.width) / 2;
        yield return Move(-away * direction, 0, cover);
        covered();
        yield return new WaitForSecondsRealtime(hold);
        yield return Move(0, away * direction, reveal);
        wave.gameObject.SetActive(false);
        playing = false;
    }

    IEnumerator Move(float from, float to, float time)
    {
        for (float t = 0; t < 1; t += Mathf.Min(Time.unscaledDeltaTime, 1 / 30f) / time)
        {
            OnDemandRendering.renderFrameInterval = 1; // 움직이는 동안은 60번 그린다
            Place(Mathf.Lerp(from, to, t));
            yield return null;
        }
        Place(to);
    }

    void Place(float x) => wave.anchoredPosition = new Vector2(Mathf.Round(x), 0);
}
