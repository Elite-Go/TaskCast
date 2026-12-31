using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

/// 축하 색종이. 창 바로 뒤에서 터져 나와 팔랑이며 떨어진다. 월드를 해금할 때 지도 창이 부른다.
public class Confetti : MonoBehaviour
{
    [Tooltip("색종이 한 장의 본보기")] [SerializeField] Image piece;
    [SerializeField] Color[] colors;
    [Tooltip("한 번에 터지는 수")] [SerializeField] int count = 160;
    [Tooltip("튀어 나가는 빠르기 (초당 그림 픽셀)")] [SerializeField] float power = 220;
    [Tooltip("떨어지는 힘")] [SerializeField] float gravity = 190;
    [Tooltip("가장 빨리 떨어지는 빠르기 (초당 그림 픽셀)")] [SerializeField] float fall = 45;
    [Tooltip("보이는 시간(초)")] [SerializeField] float life = 2.6f;

    void Awake() => piece.gameObject.SetActive(false);

    public void Play(RectTransform window)
    {
        // 다른 창보다는 앞, 이 창보다는 뒤
        transform.SetAsLastSibling();
        window.SetAsLastSibling();
        for (int i = 0; i < count; i++) StartCoroutine(Fly(new Rect(window.anchoredPosition, window.sizeDelta)));
    }

    IEnumerator Fly(Rect window)
    {
        yield return new WaitForSecondsRealtime(Random.value * 0.3f);
        var image = Instantiate(piece, transform);
        image.color = colors[Random.Range(0, colors.Length)];
        image.gameObject.SetActive(true);
        var t = image.rectTransform;
        // 창에 덜 가려지게 양 끝에서 더 많이 나오고, 끝에서 나올수록 옆으로 벌어진다
        float side = Mathf.Sqrt(Random.value) * (Random.value < 0.5f ? -1 : 1), phase = Random.value * 6;
        var p = window.center + new Vector2(side * window.width, Random.Range(-0.5f, 0.8f) * window.height) / 2;
        var v = new Vector2(side * Random.Range(0.4f, 1), Random.Range(0.4f, 1)) * power;
        float end = life * Random.Range(0.7f, 1);
        for (float age = 0; age < end; age += Time.unscaledDeltaTime)
        {
            OnDemandRendering.renderFrameInterval = 1; // 나는 동안은 60번 그린다
            float dt = Time.unscaledDeltaTime;
            v = new Vector2(v.x * Mathf.Exp(-1.5f * dt), Mathf.Max(-fall, v.y - gravity * dt));
            p += v * dt;
            // 그림 픽셀에 맞춰 놓고, 넓은 면과 옆면을 번갈아 보여 팔랑이게 한다. 사라질 때는 깜빡인다
            t.anchoredPosition = new Vector2(Mathf.Round(p.x + Mathf.Sin(age * 5 + phase) * 3), Mathf.Round(p.y));
            t.sizeDelta = ((int)(age * 9 + phase) % 3) switch { 0 => new Vector2(4, 3), 1 => new Vector2(4, 1), _ => new Vector2(3, 4) };
            image.enabled = end - age > 0.4f || (int)(age * 15) % 2 == 0;
            yield return null;
        }
        Destroy(image.gameObject);
    }
}
