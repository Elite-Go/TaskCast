using UnityEngine;

/// 효과음과 배경음. 어떤 일에 어떤 소리가 나는지는 모두 여기 있다.
[RequireComponent(typeof(AudioSource))]
public class GameSound : MonoBehaviour, IGameView
{
    [Tooltip("비워 두면 그 일에는 소리가 나지 않는다")] [SerializeField] AudioClip biteSound, goodSound, perfectSound, missSound, escapeSound, catchSound, coinSound;

    [Header("월드 이동")]
    [SerializeField] AudioClip waveSound;
    [SerializeField] [Range(0, 1)] float waveVolume = 0.6f;
    [SerializeField] WorldWipe wipe;

    [Header("단추")]
    [Tooltip("이 안의 단추에서만 소리가 난다")] [SerializeField] RectTransform buttons;
    [SerializeField] AudioClip hoverSound;
    [SerializeField] AudioClip clickSound;
    [SerializeField] [Range(0, 1)] float hoverVolume = 0.35f, clickVolume = 0.8f;
    [Tooltip("올릴 때마다 이 사이에서 음높이를 고른다. 1이 원래 소리, 둘 다 1이면 늘 같다")] [SerializeField] Vector2 hoverPitch = new(0.88f, 1.14f);
    [Tooltip("음높이를 바꿔도 다른 소리가 따라 변하지 않게 따로 둔다")] [SerializeField] AudioSource hoverSource;

    [Header("배경음")]
    [Tooltip("되풀이해 트는 곳. 곡은 이 오디오 소스에서 바꾼다")] [SerializeField] AudioSource music;
    [Tooltip("효과음에 견준 크기")] [SerializeField] [Range(0, 1)] float musicVolume = 0.35f;
    [Tooltip("켜고 끌 때 서서히 바뀌는 시간(초)")] [SerializeField] float musicFade = 2;

    SaveData save;
    int coins;

    public void Bind(Session session)
    {
        save = session.Save;
        coins = save.coins;
        var pointer = FindAnyObjectByType<Pointer>();
        pointer.Hovered += button =>
        {
            if (!button.transform.IsChildOf(buttons)) return;
            hoverSource.pitch = Random.Range(hoverPitch.x, hoverPitch.y);
            hoverSource.PlayOneShot(hoverSound, hoverVolume);
        };
        pointer.Clicked += button =>
        {
            if (button.transform.IsChildOf(buttons)) Play(clickSound, clickVolume);
        };
        wipe.Began += () => Play(waveSound, waveVolume);
        session.Fishing.Judged += (judge, _) => Play(judge switch { Judge.Perfect => perfectSound, Judge.Good => goodSound, _ => missSound });
        session.Fishing.Landed += () =>
        {
            if (!session.Fishing.auto) Play(catchSound);
        };
        session.PhaseChanged += phase =>
        {
            if (phase == Phase.Bite && !save.biteMuted) Play(biteSound);
            if (phase == Phase.Escaped && !session.Fishing.auto) Play(escapeSound);
        };
        session.Changed += () =>
        {
            if (save.coins != coins && !session.Idle) Play(coinSound);
            coins = save.coins;
        };
    }

    void Update()
    {
        AudioListener.volume = DesktopWindow.Visible ? save.sound / 100f : 0;
        music.volume = Mathf.MoveTowards(music.volume, save.musicMuted ? 0 : musicVolume, musicVolume * Time.unscaledDeltaTime / musicFade);
    }

    void Play(AudioClip clip, float scale = 1)
    {
        AudioListener.volume = save.sound / 100f;
        if (clip) GetComponent<AudioSource>().PlayOneShot(clip, scale);
    }
}
