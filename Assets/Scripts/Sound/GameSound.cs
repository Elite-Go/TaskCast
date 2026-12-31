using UnityEngine;

/// 효과음과 배경음. 어떤 일에 어떤 소리가 나는지는 모두 여기 있다.
[RequireComponent(typeof(AudioSource))]
public class GameSound : MonoBehaviour, IGameView
{
    [SerializeField] AudioClip biteSound, goodSound, perfectSound, missSound, escapeSound, catchSound, coinSound;
    [Tooltip("설정의 끔, 1, 2, 3에 해당하는 크기")] [SerializeField] float[] volumes = { 0, 0.25f, 0.55f, 1 };

    [Header("배경음")]
    [Tooltip("되풀이해 트는 곳. 곡은 이 오디오 소스에서 바꾼다")] [SerializeField] AudioSource music;
    [Tooltip("효과음에 견준 크기")] [SerializeField] [Range(0, 1)] float musicVolume = 0.35f;
    [Tooltip("켜고 끌 때 서서히 바뀌는 시간(초)")] [SerializeField] float musicFade = 2;

    SaveData save;
    int coins, volume;

    public void Bind(Session session)
    {
        save = session.Save;
        (coins, volume) = (save.coins, save.volume);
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
            if (save.volume != volume) Play(goodSound); // 새 크기를 들려준다
            (coins, volume) = (save.coins, save.volume);
        };
    }

    void Update()
    {
        AudioListener.volume = DesktopWindow.Visible ? volumes[save.volume] : 0;
        music.volume = Mathf.MoveTowards(music.volume, save.musicMuted ? 0 : musicVolume, musicVolume * Time.unscaledDeltaTime / musicFade);
    }

    void Play(AudioClip clip)
    {
        AudioListener.volume = volumes[save.volume];
        if (clip) GetComponent<AudioSource>().PlayOneShot(clip);
    }
}
