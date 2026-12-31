using UnityEngine;
using UnityEngine.UI;

public class SettingsPopup : Popup
{
    /// 초기화를 한 번 누른 뒤 다시 눌러야 하는 시간(초).
    const float ConfirmTime = 3;
    const int VolumeStep = 5;

    [SerializeField] ScreenLayout layout;
    [Tooltip("작게, 보통, 크게")] [SerializeField] LabelButton[] scales;
    [Header("소리 크기")]
    [Tooltip("한 칸에 5%")] [SerializeField] Slider volume;
    [SerializeField] Text volumeText;
    [Tooltip("손을 떼면 저장한다")] [SerializeField] DragArea volumeDrag;
    [Header("켜고 끄기")]
    [Tooltip("입질 소리: 켬, 끔")] [SerializeField] LabelButton[] bites;
    [Tooltip("배경음: 켬, 끔")] [SerializeField] LabelButton[] musics;
    [Tooltip("전체 화면일 때: 보이기, 숨기기")] [SerializeField] LabelButton[] fullscreens;
    [SerializeField] LabelButton reset, quit;
    [Header("개발자 모드 (빌드에 넣을지는 Game에서 정한다)")]
    [SerializeField] LabelButton dev;
    [SerializeField] Popup devWindow;
    [Tooltip("개발자 모드가 없을 때 줄어드는 창 높이")] [SerializeField] float devHeight = 19;

    float confirmUntil;

    public override void Bind(Session session)
    {
        base.Bind(session);
        for (int i = 0; i < scales.Length; i++)
        {
            int scale = i + 1;
            scales[i].OnClick(() => layout.SetScale(scale));
        }
        volume.onValueChanged.AddListener(v =>
        {
            Save.sound = (int)v * VolumeStep;
            ShowVolume();
        });
        volumeDrag.end = _ => session.Commit();
        for (int i = 0; i < bites.Length; i++)
        {
            bool muted = i == 1;
            bites[i].OnClick(() => { Save.biteMuted = muted; session.Commit(); });
        }
        for (int i = 0; i < musics.Length; i++)
        {
            bool muted = i == 1;
            musics[i].OnClick(() => { Save.musicMuted = muted; session.Commit(); });
        }
        for (int i = 0; i < fullscreens.Length; i++)
        {
            bool over = i == 0;
            fullscreens[i].OnClick(() => { Save.overFullscreen = over; session.Commit(); });
        }
        reset.OnClick(Reset);
        quit.OnClick(() => { session.Write(); Application.Quit(); });
        dev.OnClick(devWindow.Toggle);
        if (session.DevMode) return;
        dev.gameObject.SetActive(false);
        ((RectTransform)transform).sizeDelta -= Vector2.up * devHeight;
    }

    protected override void Refresh()
    {
        for (int i = 0; i < scales.Length; i++)
            scales[i].Show(scales[i].label.text, i + 1 == layout.Scale ? LabelButton.State.Selected : layout.Fits(i + 1) ? LabelButton.State.Normal : LabelButton.State.Disabled);
        volume.SetValueWithoutNotify(Save.sound / VolumeStep);
        ShowVolume();
        for (int i = 0; i < bites.Length; i++)
            bites[i].Show(bites[i].label.text, i == 1 == Save.biteMuted ? LabelButton.State.Selected : LabelButton.State.Normal);
        for (int i = 0; i < musics.Length; i++)
            musics[i].Show(musics[i].label.text, i == 1 == Save.musicMuted ? LabelButton.State.Selected : LabelButton.State.Normal);
        for (int i = 0; i < fullscreens.Length; i++)
            fullscreens[i].Show(fullscreens[i].label.text, i == 0 == Save.overFullscreen ? LabelButton.State.Selected : LabelButton.State.Normal);
    }

    void ShowVolume() => volumeText.text = $"{Save.sound}%";

    /// 되돌릴 수 없으므로 두 번 눌러야 지운다.
    void Reset()
    {
        if (Time.unscaledTime < confirmUntil)
        {
            confirmUntil = 0;
            session.Reset();
        }
        else confirmUntil = Time.unscaledTime + ConfirmTime;
    }

    void Update() => reset.label.text = Time.unscaledTime < confirmUntil ? "한 번 더 누르면 지워져요" : "데이터 초기화";
}
