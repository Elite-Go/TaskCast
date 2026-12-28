using System;
using System.IO;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// 바탕화면 위의 낚시터. 그림은 모두 Resources/Art의 이름으로 찾는다.
public class Game : MonoBehaviour
{
    const int Width = 336, Height = 320;
    /// 수조를 접었을 때 비는 왼쪽 폭.
    const int FoldedWidth = 158;
    static readonly Vector2 RingCenter = new(302, 98);
    /// 바늘을 그린 뒤 화면에 보이기까지 걸리는 시간(초). 본 순간에 눌러도 그만큼 늦게 들어오므로 빼 준다.
    /// 화면을 찍어 잰 값 약 18ms에 모니터가 그리는 시간을 더했다.
    const double DisplayLag = 0.025;
    static readonly float[] Volume = { 0, 0.25f, 0.55f, 1 };

    public GameData Data { get; private set; }
    public SaveData Save { get; private set; }
    public Fishing Fishing { get; private set; }
    public int Scale { get; private set; }
    public double Now => Time.realtimeSinceStartupAsDouble;

    string path;
    Canvas canvas;
    Popups popups;
    RectTransform left, tankProps, tankFish, pond, fight, card;
    Image angler, rod, line, bobber, bite, pondFish, zone, perfect, needle, hpBar, timeDial, gradeDot, foldButton, groundEdge, water, tankNight, lantern, splash, dayLight, hpLag;
    Text fishName, combo, verdict, damage, seconds, gain;
    Phase shown = (Phase)(-1);
    float verdictStart, verdictUntil, splashStart = -1, hitStart = -1, lagWidth;
    Vector2 shake;
    int waterFrame, coins;
    Daylight daylight;
    AudioSource sound;

    void Awake()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
        Data = Resources.Load<GameData>("GameData");
        path = Path.Combine(Application.persistentDataPath, Application.isEditor ? "save-editor.json" : "save.json");
        Save = SaveData.Load(path, Data);
        Scale = Save.scale > 0 && Fits(Save.scale) ? Save.scale : Fits(2) ? 2 : 1;
        coins = Save.coins;
        sound = gameObject.AddComponent<AudioSource>();
        Resources.LoadAll<AudioClip>("Sound"); // 첫 소리가 늦지 않게 미리 읽는다
        DesktopWindow.Open(Save.windowLeft, Width * Scale, Height * Scale);

        new GameObject("EventSystem", typeof(EventSystem)).AddComponent<Pointer>();
        canvas = new GameObject("Canvas", typeof(Canvas), typeof(GraphicRaycaster)).GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.scaleFactor = Scale;
        canvas.pixelPerfect = true;

        BuildScene(canvas.transform);
        dayLight = Ui.Img(canvas.transform, "light_night", 0, 0); // 팝업과 고리는 이 위에 있어 늘 같은 밝기다
        dayLight.raycastTarget = false;
        dayLight.material = new Material(Resources.Load<Shader>("Shaders/TimeLight"));
        bite = Ui.Img(canvas.transform, "bite", 261, 52);
        bite.gameObject.AddComponent<PressArea>().pressed = ClickPond;
        popups = new Popups(this, Ui.Group(canvas.transform, "Popup", 2, 110));
        BuildFight(canvas.transform);
        card = Ui.Group(canvas.transform, "Card", 218, 97);

        Fishing = new Fishing(Data, Save, () => UnityEngine.Random.value, Now);
        Fishing.Judged += OnJudged;
        Fishing.Landed += () =>
        {
            Play("catch");
            Save.Land(Fishing.caught, DateTime.Now);
            Persist();
            popups.Refresh();
        };
        Fold(Save.folded);
        RefreshTank();
        ShowDaylight(DaylightClock.Now);
    }

    void BuildScene(Transform root)
    {
        left = Ui.Group(root, "Left");
        WindowHandle(Ui.Img(left, "ground_left", 1, 0));
        Ui.Img(left, "tank_stand", 11, 12);
        Ui.Img(left, "tank", 5, 21);
        tankNight = Ui.Img(left, "tank_night", 8, 70);
        tankNight.raycastTarget = false;
        tankProps = Ui.Group(left, "TankProps");
        tankFish = Ui.Group(left, "TankFish");
        Ui.Img(left, "sign_post", 134, 11);
        string[] signs = { "sign_tank", "sign_dex", "sign_shop" };
        for (int i = 0; i < 3; i++)
        {
            int tab = i + 1;
            Ui.Btn(Ui.Img(left, signs[i], i % 2 == 0 ? 127 : 125, 41 - i * 14), () => popups.Toggle(tab));
        }

        pond = Ui.Group(root, "Pond");
        groundEdge = Ui.Img(pond, "ground_edge", 149, 0);
        WindowHandle(groundEdge);
        WindowHandle(Ui.Img(pond, "ground_right", 158, 0));
        water = Ui.Img(pond, "pond", 195, 0);
        water.gameObject.AddComponent<PressArea>().pressed = ClickPond;
        pondFish = Ui.Img(pond, "fish_minnow", 0, 0);
        pondFish.raycastTarget = false;
        pondFish.color = new Color(0, 0.02f, 0.08f, 0.75f); // 물속에서는 그림과 상관없이 실루엣만 보인다
        pondFish.material = Ui.Wave;
        // 물 앞을 가리는 그림을 눌러도 낚시 클릭이 되게 한다
        void Clickable(Image i) => i.gameObject.AddComponent<PressArea>().pressed = ClickPond;
        Clickable(Ui.Img(pond, "dock", 149, 9));
        Clickable(Ui.Img(pond, "crate", 170, 52));
        lantern = Ui.Img(pond, "lantern", 180, 52);
        Clickable(lantern);
        angler = Ui.Img(pond, "angler", 195, 41);
        Clickable(angler);
        rod = Ui.Img(pond, "rod_0", 222, 52);
        Clickable(rod);
        line = Ui.Img(pond, "line", 261, 43);
        line.raycastTarget = false;
        bobber = Ui.Img(pond, "bobber", 265, 40);
        bobber.raycastTarget = false;
        Clickable(Ui.Img(pond, "reeds", 319, 29));
        splash = Ui.Img(pond, "splash", 0, 0);
        splash.raycastTarget = false;
        foldButton = Ui.Img(pond, "btn_fold", 162, 1);
        Ui.Btn(foldButton, () => { Fold(!Save.folded); Persist(); });
        Ui.Btn(Ui.Img(pond, "btn_hide", 174, 1), DesktopWindow.Minimize);
        Ui.Btn(Ui.Img(pond, "btn_settings", 185, 1), () => popups.Toggle(4));
    }

    void BuildFight(Transform root)
    {
        fight = Ui.Group(root, "Fight");
        // 고리 주변의 빈 곳을 눌러도 판정이 되도록 투명한 판을 깐다.
        var area = Ui.Box(fight, "px", 264, 45, 72, 101, Color.clear);
        area.gameObject.AddComponent<PressArea>().pressed = ClickPond;
        Ring("ring");
        zone = Arc("ring_zone");
        perfect = Arc("ring_perfect");
        needle = Ring("needle");
        // 눈이 머무는 고리 한가운데에 남은 시간을 둔다
        Ring("ring_time").color = Ui.Plum;
        timeDial = Arc("ring_time");
        seconds = Ui.Outlined(Ui.Label(fight, "", 282, 91, 40, 11, TextAnchor.MiddleCenter));
        combo = Ui.Outlined(Ui.Label(fight, "", 226, 96, 44, 11, TextAnchor.MiddleRight));
        Ui.Img(fight, "fight_plate", 266, 47).raycastTarget = false;
        fishName = Ui.Label(fight, "", 270, 54, 50);
        gradeDot = Bar(326, 58, 6, 6, Color.white);
        Bar(270, 50, 62, 4, new Color32(0x5a, 0x2f, 0x42, 255));
        hpLag = Bar(270, 50, 62, 4, new Color32(0xe8, 0xdc, 0xb0, 255));
        hpBar = Bar(270, 50, 62, 4, new Color32(0xc9, 0x52, 0x5a, 255));

        verdict = Ui.Outlined(Ui.Label(root, "", 262, 129, 80, 11, TextAnchor.MiddleCenter));
        damage = Ui.Outlined(Ui.Label(root, "", 226, 108, 44, 11, TextAnchor.MiddleRight));
        gain = Ui.Outlined(Ui.Label(root, "", 226, 120, 44, 11, TextAnchor.MiddleRight));
        gain.color = Ui.Gold;
        verdict.enabled = damage.enabled = gain.enabled = false;
    }

    Image Ring(string id)
    {
        var i = Ui.Img(fight, id, 0, 0);
        i.raycastTarget = false;
        i.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        i.rectTransform.anchoredPosition = RingCenter;
        return i;
    }

    Image Arc(string id)
    {
        var i = Ring(id);
        i.type = Image.Type.Filled;
        i.fillMethod = Image.FillMethod.Radial360;
        i.fillOrigin = (int)Image.Origin360.Top;
        return i;
    }

    Image Bar(int x, int y, int w, int h, Color color)
    {
        var i = Ui.Box(fight, "px", x, y, w, h, color);
        i.raycastTarget = false;
        return i;
    }

    void WindowHandle(Image image)
    {
        var d = image.gameObject.AddComponent<DragArea>();
        // 창이 따라 움직이므로 커서는 창 안에서 늘 누른 자리로 돌아온다.
        d.drag = e => DesktopWindow.MoveBy((int)(e.position.x - e.pressPosition.x));
        d.end = _ => Persist();
    }

    void Update()
    {
        double now = Now;
        Fishing.Tick(now);
        if (shown != Fishing.phase) ShowPhase();
        if (Fishing.phase == Phase.Fight) ShowFight(now);
        if (pondFish.enabled)
            pondFish.rectTransform.anchoredPosition = new Vector2(
                Mathf.Round(248 + (Fishing.phase == Phase.Fight ? 14 * Mathf.Sin(Time.time * 2.3f) : 0) - pondFish.rectTransform.sizeDelta.x / 2),
                Mathf.Round(26 - pondFish.rectTransform.sizeDelta.y / 2 + 2 * Mathf.Sin(Time.time * 3)));
        bobber.rectTransform.anchoredPosition = new Vector2(265, Fishing.phase == Phase.Bite ? 36 + Mathf.Round(Mathf.Sin(Time.time * 14)) : 40 + Mathf.Round(0.6f * Mathf.Sin(Time.time * 2)));
        ShowEffects();
        if (DaylightClock.Now != daylight) ShowDaylight(DaylightClock.Now);
        AudioListener.volume = DesktopWindow.Visible ? Volume[Save.volume] : 0;
        DesktopWindow.Follow(Save.folded ? FoldedWidth * Scale : 0);
    }

    /// 물결, 물 튐, 흔들림. 판정은 실제 시각으로 하므로 시간을 멈추는 연출은 쓰지 않는다.
    void ShowEffects()
    {
        int frame = (int)(Time.time / 0.35f) % 6;
        if (frame != waterFrame)
        {
            waterFrame = frame;
            string n = frame == 0 ? "" : "_" + frame;
            water.sprite = Ui.Art("pond" + n);
        }

        float t = Time.time - splashStart;
        splash.enabled = splashStart >= 0 && t < 0.3f;
        if (splash.enabled)
        {
            splash.sprite = Ui.Art(t < 0.12f ? "splash" : "splash_1");
            splash.SetNativeSize();
            splash.rectTransform.anchoredPosition = t < 0.12f ? new Vector2(259, 43) : new Vector2(256, 40);
        }

        t = Time.time - hitStart;
        bool hit = hitStart >= 0 && t < 0.2f;
        fight.anchoredPosition = hit ? shake * ((int)(t * 25) % 2 == 0 ? 1 : -1) : Vector2.zero;
        // 맞은 물고기는 움찔한다
        if (hit && t < 0.1f && Fishing.combo > 0) pondFish.rectTransform.anchoredPosition += new Vector2(-3, 2);

        if (!verdict.enabled) return;
        t = Time.time - verdictStart;
        verdict.rectTransform.anchoredPosition = new Vector2(262, t < 0.05f ? 126 : t < 0.12f ? 131 : 129);
        if (Time.time > verdictUntil) verdict.enabled = damage.enabled = gain.enabled = false;
    }

    void Splash() => splashStart = Time.time;

    void Play(string id, float pitch = 1)
    {
        sound.pitch = pitch;
        sound.PlayOneShot(Resources.Load<AudioClip>("Sound/" + id));
    }

    void ShowDaylight(Daylight next)
    {
        daylight = next;
        bool night = next == Daylight.Night;
        dayLight.enabled = next != Daylight.Day;
        dayLight.sprite = Ui.Art(night ? "light_night" : "light_dusk");
        lantern.sprite = Ui.Art(night ? "lantern_lit" : "lantern");
        tankNight.enabled = night;
    }

    void ClickPond(double time) => Fishing.Click(time - DisplayLag);

    void ShowPhase()
    {
        if (Fishing.phase == Phase.Wait || Fishing.phase == Phase.Bite || Fishing.phase == Phase.Escaped) Splash();
        shown = Fishing.phase;
        if (shown == Phase.Bite) Play("bite");
        bool pull = shown is Phase.Fight or Phase.Caught;
        angler.sprite = Ui.Art(shown == Phase.Caught ? "angler_happy" : pull ? "angler_pull" : "angler");
        line.enabled = bobber.enabled = shown is Phase.Wait or Phase.Bite or Phase.Fight;
        line.sprite = Ui.Art(pull ? "line_pull" : "line");
        line.SetNativeSize();
        line.rectTransform.anchoredPosition = new Vector2(pull ? 251 : 261, 43);
        bite.gameObject.SetActive(shown == Phase.Bite);
        fight.gameObject.SetActive(shown == Phase.Fight);
        pondFish.enabled = shown is Phase.Bite or Phase.Fight;
        if (pondFish.enabled)
        {
            pondFish.sprite = Ui.Art("fish_" + Fishing.fish.id);
            pondFish.SetNativeSize();
        }
        if (shown == Phase.Fight)
        {
            fishName.text = Fishing.fish.name;
            gradeDot.color = Ui.GradeColor[(int)Fishing.fish.grade];
            lagWidth = 62;
            zone.fillAmount = Fishing.zone / 360;
            perfect.fillAmount = Fishing.zone / 3 / 360;
        }
        if (shown == Phase.Escaped)
        {
            Play("escape");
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
        needle.color = Fishing.resting ? new Color(0.55f, 0.5f, 0.55f) : Color.white;
        float from = Fishing.Angle(Fishing.zoneFrom);
        zone.rectTransform.localEulerAngles = new Vector3(0, 0, -from);
        perfect.rectTransform.localEulerAngles = new Vector3(0, 0, -from - Fishing.zone / 3);
        combo.text = Fishing.combo > 0 ? "x" + Fishing.combo : "";
        SetWidth(hpBar, (float)Fishing.hp / Fishing.fish.hp);
        if (Time.time - hitStart > 0.25f) lagWidth = Mathf.MoveTowards(lagWidth, hpBar.rectTransform.sizeDelta.x, 60 * Time.deltaTime);
        hpLag.rectTransform.sizeDelta = new Vector2(Mathf.Ceil(lagWidth), 4);
        float remain = Mathf.Max(0, (float)(Fishing.until - now));
        timeDial.fillAmount = remain / Fishing.fish.limit;
        seconds.text = Mathf.CeilToInt(remain).ToString();
        // 5초 아래로 내려가면 붉게 깜빡인다
        bool urgent = remain <= 5;
        timeDial.color = urgent ? Alarm : Ui.Gold;
        seconds.color = urgent && remain % 0.5f > 0.25f ? Alarm : Color.white;
    }

    static readonly Color Alarm = new Color32(0xf0, 0x6a, 0x5a, 255);

    static void SetWidth(Image bar, float k) => bar.rectTransform.sizeDelta = new Vector2(Mathf.Ceil(62 * Mathf.Clamp01(k)), bar.rectTransform.sizeDelta.y);

    void OnJudged(Judge judge, int amount)
    {
        string[] words = { "완벽!", "성공", "빗나감" };
        // 콤보가 쌓일수록 조금씩 높은 소리가 난다
        Play(new[] { "perfect", "good", "miss" }[(int)judge], 1 + 0.04f * Mathf.Min(Fishing.combo, 5));
        if (judge != Judge.Miss) Splash();
        hitStart = Time.time;
        shake = judge switch { Judge.Perfect => new Vector2(0, 2), Judge.Good => new Vector2(0, 1), _ => new Vector2(2, 0) };
        Say(words[(int)judge], amount > 0 ? "-" + amount : "", 0.7f);
        gain.text = $"+{Fishing.gained:0.0}초";
        gain.enabled = amount > 0 && Fishing.gained >= 0.05;
        verdict.color = judge == Judge.Perfect ? Ui.Gold : Color.white;
    }

    void Say(string word, string number, float seconds)
    {
        verdict.text = word;
        verdict.color = Color.white;
        damage.text = number;
        gain.enabled = false;
        verdict.enabled = damage.enabled = true;
        verdictStart = Time.time;
        verdictUntil = Time.time + seconds;
    }

    // ---- 낚은 물고기 카드

    /// 보관할 자리가 생기거나 없어지면 단추도 바뀐다.
    public void RefreshCard()
    {
        Ui.Clear(card);
        if (Fishing.phase != Phase.Caught) return;
        var c = Save.pending;
        var f = Data.Fish(c.fish);
        Ui.Img(card, "tail", 52, 0);
        Ui.Img(card, "card", 0, 26);
        var big = Ui.Img(card, $"fish_{f.id}_big", 0, 0);
        var size = big.rectTransform.sizeDelta;
        // 카드 위쪽 틀에 걸치되, 키가 큰 물고기도 이름 칸을 덮지 않는다
        big.rectTransform.anchoredPosition = new Vector2((int)(116 - size.x) / 2, Mathf.Max(79, 106 - (int)size.y / 2));
        Ui.Box(card, "ui_row", 11, 62, 94, 15).raycastTarget = false;
        Ui.Label(card, f.name, 15, 63, 60, 10);
        Ui.Box(card, "ui_slot", 77, 63, 26, 13, Ui.GradeColor[(int)f.grade]).raycastTarget = false;
        Ui.Label(card, f.grade.ToString(), 77, 63, 26, 8, TextAnchor.MiddleCenter, Ui.Cream);
        Ui.Label(card, "크기", 15, 48, 40);
        Ui.Label(card, $"{c.cm:0.0} cm", 41, 48, 60, 9, TextAnchor.MiddleRight);
        Ui.Label(card, "품질", 15, 35, 40);
        Ui.Label(card, SaveData.QualityName[c.quality], 41, 35, 60, 9, TextAnchor.MiddleRight);
        Ui.Btn(card, $"판매 {SaveData.Price(Data, c):N0}", 1, 7, 56, 17, () => { Save.SellPending(Data); Resolve(); }, true, "ui_button_gold");
        bool room = Save.FreeTank(Data) >= 0;
        Ui.Btn(card, room ? "보관" : "수조 가득 참", 59, 7, 56, 17, () => { if (Save.KeepPending(Data)) Resolve(); }, room, "ui_button_go");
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
        if (Save.coins != coins) Play("coin");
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

    void RefreshRod() => rod.sprite = Ui.Art(Save.rod + (Fishing.phase is Phase.Fight or Phase.Caught ? "_pull" : ""));

    void RefreshTank()
    {
        Ui.Clear(tankProps);
        // 큰 수조(250x122)에 놓은 자리를 작은 수조(112x50)의 비율로 옮긴다.
        // shortcut: 첫 번째 수조의 소품만 보인다. 수조마다 바탕화면 표시를 고르게 되면 바꾼다
        foreach (var p in Save.placed.FindAll(p => p.tank == 0))
        {
            var i = Ui.Img(tankProps, "prop_" + p.id, 0, 0);
            var size = i.rectTransform.sizeDelta;
            i.raycastTarget = false;
            i.rectTransform.anchoredPosition = new Vector2(
                8 + Mathf.Round(p.x / (250 - size.x) * (112 - size.x)), 24 + Mathf.Round(p.y / (122 - size.y) * (50 - size.y)));
        }
        Ui.Clear(tankFish);
        foreach (var c in Save.kept.FindAll(c => c.shown))
            Swimmer.Add(Ui.Img(tankFish, "fish_" + c.fish, 0, 0), c, new RectInt(8, 28, 112, 45));
    }

    /// 화면보다 큰 배율은 고를 수 없다.
    public bool Fits(int scale) => Height * scale <= Screen.currentResolution.height;

    public void SetScale(int scale)
    {
        // 설정 단추가 있는 오른쪽 끝을 제자리에 둔다.
        DesktopWindow.MoveBy(Width * (Scale - scale));
        Save.scale = Scale = scale;
        canvas.scaleFactor = scale;
        DesktopWindow.Resize(Width * scale, Height * scale);
        Changed();
    }

    public void SetVolume(int volume)
    {
        Save.volume = volume;
        Changed();
        AudioListener.volume = Volume[volume];
        Play("good");
    }

    public void Quit()
    {
        Persist();
        Application.Quit();
    }

    void Fold(bool folded)
    {
        Save.folded = folded;
        left.gameObject.SetActive(!folded);
        groundEdge.gameObject.SetActive(folded);
        foldButton.sprite = Ui.Art(folded ? "btn_unfold" : "btn_fold");
        if (folded) popups.Close();
    }
}
