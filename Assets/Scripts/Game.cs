using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// 바탕화면 위의 낚시터. 화면은 씬의 Canvas에, 그림과 소리는 아래 칸에, 물고기와 상품은 GameData에 있다.
/// 움직이는 것은 씬에 놓인 자리를 기준으로 움직이므로 씬에서 옮기면 그대로 반영된다.
public class Game : MonoBehaviour
{
    const int Width = 336, Height = 320;
    /// 바늘을 그린 뒤 화면에 보이기까지 걸리는 시간(초). 본 순간에 눌러도 그만큼 늦게 들어오므로 빼 준다.
    /// 화면을 찍어 잰 값 약 18ms에 모니터가 그리는 시간을 더했다.
    const double DisplayLag = 0.025;
    static readonly float[] Volume = { 0, 0.25f, 0.55f, 1 };

    [Tooltip("물고기, 낚싯대, 소품의 그림과 가격, 강화 수치")] [SerializeField] GameData data;

    [Header("화면 묶음")]
    [SerializeField] CanvasScaler scaler;
    [Tooltip("수조를 접으면 사라지는 왼쪽")] [SerializeField] GameObject left;
    [Tooltip("수조를 접었을 때만 보이는 것")] [SerializeField] RectTransform[] foldedOnly;
    [SerializeField] Popups popups;
    [SerializeField] CatchCard card;

    [Header("연못")]
    [SerializeField] Image water;
    [Tooltip("순서대로 되풀이한다")] [SerializeField] Sprite[] waterFrames;
    [Tooltip("물결 한 장이 보이는 시간(초)")] [SerializeField] float waterFrameTime = 0.35f;
    [SerializeField] Image pondFish;
    [SerializeField] RectTransform bobber;
    [Tooltip("기다릴 때의 줄")] [SerializeField] GameObject line;
    [Tooltip("당길 때의 줄")] [SerializeField] GameObject linePull;
    [Tooltip("물 튐. 순서대로 한 번씩 보인다")] [SerializeField] GameObject[] splashes;
    [Tooltip("입질 말풍선")] [SerializeField] GameObject bite;

    [Header("낚시꾼")]
    [SerializeField] Image angler;
    [SerializeField] Sprite anglerIdle, anglerPull, anglerHappy;
    [Tooltip("그림은 GameData의 낚싯대에서 온다")] [SerializeField] Image rod;

    [Header("작은 수조")]
    [Tooltip("소품이 놓이는 영역")] [SerializeField] RectTransform tankProps;
    [Tooltip("물고기가 헤엄치는 영역")] [SerializeField] RectTransform tankFish;
    [SerializeField] Swimmer fishPrefab;

    [Header("시간대")]
    [Tooltip("낚시터 전체에 곱하는 빛")] [SerializeField] Image dayLight;
    [SerializeField] Sprite duskLight, nightLight;
    [SerializeField] Image lantern;
    [SerializeField] Sprite lanternOff, lanternOn;
    [Tooltip("밤에만 보이는 것")] [SerializeField] GameObject[] nightOnly;

    [Header("싸움")]
    [SerializeField] RectTransform fight;
    [SerializeField] Image zone, perfect, needle, timeDial, hpBar, hpLag, gradeDot;
    [SerializeField] Text seconds, fishName, verdict, damage, gain;
    [SerializeField] Color perfectText = Color.white, timeColor = Color.white, alarmColor = Color.red;
    [Tooltip("빗나간 뒤 쉬는 동안의 바늘 색")] [SerializeField] Color needleRest = Color.gray;

    [Header("단추")]
    [Tooltip("아쿠아리움, 도감, 상점 순서")] [SerializeField] Button[] signs;
    [SerializeField] Button foldButton, hideButton, settingsButton;
    [SerializeField] Sprite foldSprite, unfoldSprite;

    [Header("소리")]
    [SerializeField] AudioSource sound;
    [SerializeField] AudioClip biteSound, goodSound, perfectSound, missSound, escapeSound, catchSound, coinSound;

    public GameData Data => data;
    public SaveData Save { get; private set; }
    public Fishing Fishing { get; private set; }
    public int Scale { get; private set; }
    public double Now => Time.realtimeSinceStartupAsDouble;

    string path;
    Phase shown = (Phase)(-1);
    float verdictStart, verdictUntil, splashStart = -1, hitStart = -1, barWidth, lagWidth;
    bool struck;
    Vector2 shake, bobberHome, fishHome, fightHome, verdictHome;
    int waterFrame, coins, foldedLeft;
    Daylight daylight;

    void Awake()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
        path = Path.Combine(Application.persistentDataPath, Application.isEditor ? "save-editor.json" : "save.json");
        Save = SaveData.Load(path, data);
        SetCanvasScale(Save.scale > 0 && Fits(Save.scale) ? Save.scale : Fits(2) ? 2 : 1);
        coins = Save.coins;
        DesktopWindow.Open(Save.windowLeft, Width * Scale, Height * Scale);
        new GameObject("EventSystem", typeof(EventSystem)).AddComponent<Pointer>();

        bobberHome = bobber.anchoredPosition;
        fishHome = pondFish.rectTransform.anchoredPosition;
        fightHome = fight.anchoredPosition;
        verdictHome = verdict.rectTransform.anchoredPosition;
        barWidth = hpBar.rectTransform.sizeDelta.x;
        foldedLeft = (int)foldedOnly.Min(t => t.anchoredPosition.x);

        foreach (var i in scaler.GetComponentsInChildren<Image>(true)) Ui.PixelHit(i);
        foreach (var p in scaler.GetComponentsInChildren<PressArea>(true)) p.pressed = ClickPond;
        foreach (var h in scaler.GetComponentsInChildren<WindowHandle>(true)) h.moved = Persist;
        for (int i = 0; i < signs.Length; i++)
        {
            int n = i;
            signs[i].onClick.AddListener(() => popups.Toggle(n));
        }
        foldButton.onClick.AddListener(() => { Fold(!Save.folded); Persist(); });
        hideButton.onClick.AddListener(DesktopWindow.Minimize);
        settingsButton.onClick.AddListener(() => popups.Toggle(signs.Length));
        popups.gameObject.SetActive(true);
        popups.Setup(this);
        card.Setup(() => { Save.SellPending(data); Resolve(); }, () => { if (Save.KeepPending(data)) Resolve(); });
        verdict.enabled = damage.enabled = gain.enabled = false;
        foreach (var t in new[] { verdict, damage, gain }) t.gameObject.SetActive(true);

        Fishing = new Fishing(data, Save, () => UnityEngine.Random.value, Now);
        Fishing.Judged += OnJudged;
        Fishing.Landed += () =>
        {
            Play(catchSound);
            Save.Land(Fishing.caught, DateTime.Now);
            Persist();
            popups.Refresh();
        };
        Fold(Save.folded);
        RefreshTank();
        ShowDaylight(DaylightClock.Now);
    }

    void Update()
    {
        double now = Now;
        Fishing.Tick(now);
        if (shown != Fishing.phase) ShowPhase();
        if (Fishing.phase == Phase.Fight) ShowFight(now);
        if (pondFish.enabled)
        {
            var t = pondFish.rectTransform;
            var corner = fishHome + new Vector2(Fishing.phase == Phase.Fight ? 14 * Mathf.Sin(Time.time * 2.3f) : 0, 2 * Mathf.Sin(Time.time * 3)) - t.sizeDelta / 2;
            t.anchoredPosition = new Vector2(Mathf.Round(corner.x), Mathf.Round(corner.y)) + t.sizeDelta / 2;
        }
        bobber.anchoredPosition = bobberHome + Vector2.up * (Fishing.phase == Phase.Bite ? Mathf.Round(Mathf.Sin(Time.time * 14)) - 4 : Mathf.Round(0.6f * Mathf.Sin(Time.time * 2)));
        ShowEffects();
        if (DaylightClock.Now != daylight) ShowDaylight(DaylightClock.Now);
        AudioListener.volume = DesktopWindow.Visible ? Volume[Save.volume] : 0;
        DesktopWindow.Follow(Save.folded ? foldedLeft * Scale : 0);
    }

    /// 물결, 물 튐, 흔들림. 판정은 실제 시각으로 하므로 시간을 멈추는 연출은 쓰지 않는다.
    void ShowEffects()
    {
        int frame = (int)(Time.time / waterFrameTime) % waterFrames.Length;
        if (frame != waterFrame) water.sprite = waterFrames[waterFrame = frame];

        int drop = splashStart < 0 ? splashes.Length : (int)((Time.time - splashStart) / 0.15f);
        for (int i = 0; i < splashes.Length; i++) splashes[i].SetActive(i == drop);

        float t = Time.time - hitStart;
        bool hit = hitStart >= 0 && t < 0.2f;
        fight.anchoredPosition = fightHome + (hit ? shake * ((int)(t * 25) % 2 == 0 ? 1 : -1) : Vector2.zero);
        // 맞은 물고기는 움찔한다
        if (hit && t < 0.1f && struck) pondFish.rectTransform.anchoredPosition += new Vector2(-3, 2);

        if (!verdict.enabled) return;
        t = Time.time - verdictStart;
        verdict.rectTransform.anchoredPosition = verdictHome + Vector2.up * (t < 0.05f ? -3 : t < 0.12f ? 2 : 0);
        if (Time.time > verdictUntil) verdict.enabled = damage.enabled = gain.enabled = false;
    }

    void Splash() => splashStart = Time.time;

    void Play(AudioClip clip)
    {
        if (clip) sound.PlayOneShot(clip);
    }

    void ShowDaylight(Daylight next)
    {
        daylight = next;
        bool night = next == Daylight.Night;
        dayLight.gameObject.SetActive(next != Daylight.Day);
        dayLight.sprite = night ? nightLight : duskLight;
        lantern.sprite = night ? lanternOn : lanternOff;
        foreach (var g in nightOnly) g.SetActive(night);
    }

    void ClickPond(double time) => Fishing.Click(time - DisplayLag);

    void ShowPhase()
    {
        if (Fishing.phase is Phase.Wait or Phase.Bite or Phase.Escaped) Splash();
        shown = Fishing.phase;
        if (shown == Phase.Bite) Play(biteSound);
        bool pull = shown is Phase.Fight or Phase.Caught;
        angler.sprite = shown == Phase.Caught ? anglerHappy : pull ? anglerPull : anglerIdle;
        bool cast = shown is Phase.Wait or Phase.Bite or Phase.Fight;
        bobber.gameObject.SetActive(cast);
        line.SetActive(cast && !pull);
        linePull.SetActive(cast && pull);
        bite.SetActive(shown == Phase.Bite);
        fight.gameObject.SetActive(shown == Phase.Fight);
        pondFish.gameObject.SetActive(true);
        pondFish.enabled = shown is Phase.Bite or Phase.Fight;
        if (pondFish.enabled)
        {
            pondFish.sprite = Fishing.fish.sprite;
            pondFish.SetNativeSize();
        }
        if (shown == Phase.Fight)
        {
            fishName.text = Fishing.fish.name;
            gradeDot.color = data.gradeColor[(int)Fishing.fish.grade];
            lagWidth = barWidth;
            zone.fillAmount = Fishing.zone / 360;
            perfect.fillAmount = Fishing.zone / 3 / 360;
        }
        if (shown == Phase.Escaped)
        {
            Play(escapeSound);
            Say("도망갔다", "", (float)Fishing.EscapeTime);
        }
        RefreshRod();
        RefreshCard();
    }

    void ShowFight(double now)
    {
        needle.rectTransform.localEulerAngles = new Vector3(0, 0, -Fishing.Angle(now));
        zone.enabled = perfect.enabled = !Fishing.resting;
        // 빗나간 뒤 쉬는 동안은 눌러도 소용없다는 것을 바늘로 알린다
        needle.color = Fishing.resting ? needleRest : Color.white;
        float from = Fishing.Angle(Fishing.zoneFrom);
        zone.rectTransform.localEulerAngles = new Vector3(0, 0, -from);
        perfect.rectTransform.localEulerAngles = new Vector3(0, 0, -from - Fishing.zone / 3);

        float width = Mathf.Ceil(barWidth * Fishing.hp / Fishing.fish.hp);
        if (Time.time - hitStart > 0.25f) lagWidth = Mathf.MoveTowards(lagWidth, width, 60 * Time.deltaTime);
        SetWidth(hpBar, width);
        SetWidth(hpLag, Mathf.Ceil(lagWidth));

        float remain = Mathf.Max(0, (float)(Fishing.until - now));
        timeDial.fillAmount = remain / Fishing.fish.limit;
        seconds.text = Mathf.CeilToInt(remain).ToString();
        // 5초 아래로 내려가면 붉게 깜빡인다
        bool urgent = remain <= 5;
        timeDial.color = urgent ? alarmColor : timeColor;
        seconds.color = urgent && remain % 0.5f > 0.25f ? alarmColor : Color.white;
    }

    static void SetWidth(Image bar, float width) => bar.rectTransform.sizeDelta = new Vector2(width, bar.rectTransform.sizeDelta.y);

    void OnJudged(Judge judge, int amount)
    {
        string[] words = { "완벽!", "성공", "빗나감" };
        Play(judge switch { Judge.Perfect => perfectSound, Judge.Good => goodSound, _ => missSound });
        struck = judge != Judge.Miss;
        if (struck) Splash();
        hitStart = Time.time;
        shake = judge switch { Judge.Perfect => new Vector2(0, 2), Judge.Good => new Vector2(0, 1), _ => new Vector2(2, 0) };
        Say(words[(int)judge], struck ? "-" + amount : "", 0.7f);
        gain.text = $"+{Fishing.gained:0.0}초";
        gain.enabled = struck && Fishing.gained >= 0.05;
        if (judge == Judge.Perfect) verdict.color = perfectText;
    }

    void Say(string word, string number, float duration)
    {
        verdict.text = word;
        verdict.color = Color.white;
        damage.text = number;
        gain.enabled = false;
        verdict.enabled = damage.enabled = true;
        verdictStart = Time.time;
        verdictUntil = Time.time + duration;
    }

    /// 보관할 자리가 생기거나 없어지면 단추도 바뀐다.
    public void RefreshCard()
    {
        card.gameObject.SetActive(Fishing.phase == Phase.Caught);
        if (Fishing.phase == Phase.Caught) card.Show(data, Save);
    }

    void Resolve()
    {
        Fishing.Resolve(Now);
        Changed();
    }

    // ---- 상태가 바뀐 뒤

    /// 저장하고 관련 화면을 다시 그린다.
    public void Changed()
    {
        if (Save.coins != coins) Play(coinSound);
        coins = Save.coins;
        Persist();
        RefreshRod();
        RefreshTank();
        RefreshCard();
        popups.Refresh();
    }

    void Persist()
    {
        Save.windowLeft = DesktopWindow.Left;
        Save.Write(path);
    }

    void RefreshRod()
    {
        var item = data.Rod(Save.rod);
        rod.sprite = Fishing.phase is Phase.Fight or Phase.Caught ? item.pulled : item.sprite;
    }

    void RefreshTank()
    {
        Ui.Clear(tankProps);
        // 큰 수조에 놓은 자리를 작은 수조의 비율로 옮긴다.
        // shortcut: 첫 번째 수조의 소품만 보인다. 수조마다 바탕화면 표시를 고르게 되면 바꾼다
        Vector2 big = popups.TankSize, small = tankProps.rect.size;
        foreach (var p in Save.placed.FindAll(p => p.tank == 0))
        {
            var i = Ui.Picture(tankProps, data.Prop(p.id).sprite, 0, 0);
            var size = i.rectTransform.sizeDelta;
            i.raycastTarget = false;
            i.rectTransform.anchoredPosition = new Vector2(
                Mathf.Round(p.x / (big.x - size.x) * (small.x - size.x)), Mathf.Round(p.y / (big.y - size.y) * (small.y - size.y)));
        }
        Ui.Clear(tankFish);
        foreach (var c in Save.kept.FindAll(c => c.shown)) Instantiate(fishPrefab, tankFish).Begin(c, data.Fish(c.fish).sprite);
    }

    /// 화면보다 큰 배율은 고를 수 없다.
    public bool Fits(int scale) => Height * scale <= Screen.currentResolution.height;

    void SetCanvasScale(int scale)
    {
        Scale = scale;
        scaler.scaleFactor = scaler.GetComponent<Canvas>().scaleFactor = scale;
    }

    public void SetScale(int scale)
    {
        // 설정 단추가 있는 오른쪽 끝을 제자리에 둔다.
        DesktopWindow.MoveBy(Width * (Scale - scale));
        Save.scale = scale;
        SetCanvasScale(scale);
        DesktopWindow.Resize(Width * scale, Height * scale);
        Changed();
    }

    public void SetVolume(int volume)
    {
        Save.volume = volume;
        Changed();
        AudioListener.volume = Volume[volume];
        Play(goodSound);
    }

    public void Quit()
    {
        Persist();
        Application.Quit();
    }

    void Fold(bool folded)
    {
        Save.folded = folded;
        left.SetActive(!folded);
        foreach (var t in foldedOnly) t.gameObject.SetActive(folded);
        foldButton.image.sprite = folded ? unfoldSprite : foldSprite;
        if (folded) popups.Close();
    }
}
