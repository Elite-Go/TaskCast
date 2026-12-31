using UnityEngine;
using UnityEngine.UI;

/// 싸움 화면: 판정 고리, 바늘, 체력, 남은 시간, 판정 글자, 포기 깃발.
public class FightHud : MonoBehaviour, IGameView
{
    static readonly string[] Words = { "완벽!", "성공", "빗나감" };

    [Tooltip("싸울 때만 보이는 묶음")] [SerializeField] RectTransform fight;
    [Header("고리")]
    [SerializeField] Image zone;
    [SerializeField] Image perfect, needle, timeDial;
    [SerializeField] Text seconds;
    [Header("이름표")]
    [SerializeField] Text fishName;
    [SerializeField] Image gradeDot, hpBar, hpLag;
    [Header("판정 글자")]
    [SerializeField] Text verdict;
    [Tooltip("저절로 낚거나 놓쳤을 때 연못 위에 나오는 작은 글자. 한 번 물결친다")] [SerializeField] Text autoWord;
    [Tooltip("체력 바 위로 튀어오르는 피해 숫자")] [SerializeField] Text damage;
    [Tooltip("튀어오르는 높이 (그림 픽셀)")] [SerializeField] float popHeight = 9;
    [Tooltip("튀어올라 사라질 때까지의 시간(초)")] [SerializeField] float popTime = 0.65f;
    [Header("포기")]
    [Tooltip("낚시꾼 머리 위의 흰 깃발")] [SerializeField] Button giveUp;
    [Header("색")]
    [SerializeField] Color perfectText = Color.white;
    [SerializeField] Color timeColor = Color.white, alarmColor = Color.red;
    [Tooltip("빗나간 뒤 쉬는 동안의 바늘 색")] [SerializeField] Color needleRest = Color.gray;
    [Tooltip("남은 시간이 이보다 적으면 붉게 깜빡인다(초)")] [SerializeField] float alarmTime = 5;

    Session session;
    Fishing fishing;
    float barWidth, lagWidth, verdictStart, verdictUntil, autoUntil, hitStart = -1, popStart;
    int shownSeconds;
    Vector2 shake, fightHome, verdictHome, damageHome;

    public void Bind(Session session)
    {
        this.session = session;
        fishing = session.Fishing;
        fightHome = fight.anchoredPosition;
        verdictHome = verdict.rectTransform.anchoredPosition;
        damageHome = damage.rectTransform.anchoredPosition;
        barWidth = hpBar.rectTransform.sizeDelta.x;
        foreach (var t in new[] { verdict, damage, autoWord })
        {
            t.gameObject.SetActive(true);
            t.enabled = false;
        }
        giveUp.onClick.AddListener(session.GiveUp);
        session.PhaseChanged += Show;
        fishing.Judged += OnJudged;
    }

    void Show(Phase phase)
    {
        fight.gameObject.SetActive(phase == Phase.Fight);
        giveUp.gameObject.SetActive(phase == Phase.Fight);
        verdict.enabled = damage.enabled = autoWord.enabled = false; // 싸움이 끝나면 앞의 판정 글자도 함께 사라진다
        if (phase == Phase.Stowed) SayAuto("잡았다\u2009!", (float)Fishing.StowTime); // 작은 글꼴에서 "대"로 보이지 않게 느낌표를 띄운다
        if (phase == Phase.Escaped)
            if (fishing.auto) SayAuto("도망갔다", (float)Fishing.EscapeTime);
            else Say("도망갔다", (float)Fishing.EscapeTime);
        if (phase != Phase.Fight) return;
        fishName.text = fishing.fish.name;
        gradeDot.color = session.Data.gradeColor[(int)fishing.fish.grade];
        lagWidth = barWidth;
        zone.fillAmount = fishing.zone / 360;
        perfect.fillAmount = fishing.zone / 3 / 360;
    }

    void OnJudged(Judge judge, int amount)
    {
        if (fishing.hp == 0) return; // 마지막 타격은 바로 낚은 카드로 넘어간다
        bool hit = judge != Judge.Miss;
        hitStart = Time.time;
        shake = judge switch { Judge.Perfect => new Vector2(0, 2), Judge.Good => new Vector2(0, 1), _ => new Vector2(2, 0) };
        Say(Words[(int)judge], 0.7f);
        if (judge == Judge.Perfect) verdict.color = perfectText;
        damage.enabled = hit;
        damage.text = "-" + amount;
        popStart = Time.time;
    }

    void Say(string word, float duration)
    {
        verdict.text = word;
        verdict.color = Color.white;
        verdict.enabled = true;
        verdictStart = Time.time;
        verdictUntil = Time.time + duration;
    }

    void SayAuto(string word, float duration)
    {
        autoWord.text = word;
        autoWord.enabled = true;
        autoWord.GetComponent<TextWave>().Play();
        autoUntil = Time.time + duration;
    }

    void Update()
    {
        if (fishing.phase == Phase.Fight) ShowFight();

        // 판정은 실제 시각으로 하므로 시간을 멈추는 연출은 쓰지 않는다
        float t = Time.time - hitStart;
        fight.anchoredPosition = fightHome + (hitStart >= 0 && t < 0.2f ? shake * ((int)(t * 25) % 2 == 0 ? 1 : -1) : Vector2.zero);
        if (damage.enabled) PopDamage((Time.time - popStart) / popTime);
        if (Time.time > autoUntil) autoWord.enabled = false;
        if (!verdict.enabled) return;
        t = Time.time - verdictStart;
        verdict.rectTransform.anchoredPosition = verdictHome + Vector2.up * (t < 0.05f ? -2 : t < 0.12f ? 1 : 0);
        if (Time.time > verdictUntil) verdict.enabled = false;
    }

    /// 튀어올랐다가 조금 내려오며 사라진다. t는 0에서 1까지.
    void PopDamage(float t)
    {
        float x = t * 0.8f;
        damage.rectTransform.anchoredPosition = damageHome + Vector2.up * Mathf.Round(4 * x * (1 - x) * popHeight);
        damage.color = new Color(damage.color.r, damage.color.g, damage.color.b, Mathf.Clamp01((1 - t) / 0.35f));
        damage.enabled = t < 1;
    }

    void ShowFight()
    {
        double now = Session.Now;
        needle.rectTransform.localEulerAngles = new Vector3(0, 0, -fishing.Angle(now));
        zone.enabled = perfect.enabled = !fishing.resting;
        // 빗나간 뒤 쉬는 동안은 눌러도 소용없다는 것을 바늘로 알린다
        needle.color = fishing.resting ? needleRest : Color.white;
        float from = fishing.Angle(fishing.zoneFrom);
        zone.rectTransform.localEulerAngles = new Vector3(0, 0, -from);
        perfect.rectTransform.localEulerAngles = new Vector3(0, 0, -from - fishing.zone / 3);

        float width = Mathf.Ceil(barWidth * fishing.hp / fishing.fish.hp);
        if (Time.time - hitStart > 0.25f) lagWidth = Mathf.MoveTowards(lagWidth, width, 60 * Time.deltaTime);
        SetWidth(hpBar, width);
        SetWidth(hpLag, Mathf.Ceil(lagWidth));

        float remain = Mathf.Max(0, (float)(fishing.until - now));
        timeDial.fillAmount = remain / (float)fishing.limit;
        if (shownSeconds != Mathf.CeilToInt(remain)) seconds.text = (shownSeconds = Mathf.CeilToInt(remain)).ToString();
        bool urgent = remain <= alarmTime;
        timeDial.color = urgent ? alarmColor : timeColor;
        seconds.color = urgent && remain % 0.5f > 0.25f ? alarmColor : Color.white;
    }

    static void SetWidth(Image bar, float width) => bar.rectTransform.sizeDelta = new Vector2(width, bar.rectTransform.sizeDelta.y);
}
