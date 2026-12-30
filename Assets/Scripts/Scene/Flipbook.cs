using UnityEngine;

/// 그림 몇 장을 순서대로 되풀이한다. 노멀맵은 그림마다 붙어 있어 함께 바뀐다.
[RequireComponent(typeof(SpriteRenderer))]
public class Flipbook : MonoBehaviour
{
    [SerializeField] Sprite[] frames;
    [Tooltip("한 장이 보이는 시간(초)")] [SerializeField] float frameTime = 0.35f;

    SpriteRenderer image;

    void Awake() => image = GetComponent<SpriteRenderer>();
    void Update() => image.sprite = frames[(int)(Time.time / frameTime) % frames.Length];

    public void Play(Sprite[] next)
    {
        frames = next;
        GetComponent<SpriteRenderer>().sprite = next[0];
    }
}
