using UnityEngine;
using UnityEngine.UI;

/// 싸움 화면: 판정 고리, 바늘, 체력, 남은 시간, 판정 글자.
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
    [SerializeField] Text damage, gain;
    [Header("색")]
    [SerializeField] Color perfectText = Color.white;
    [SerializeField] Color timeColor = Color.white, alarmColor = Color.red;
    [Tooltip("빗나간 뒤 쉬는 동안의 바늘 색")] [SerializeField] Color needleRest = Color.gray;
    [Tooltip("남은 시간이 이보다 적으면 붉게 깜빡인다(초)")] [SerializeField] float alarmTime = 5;

    Session session;
    Fishing fishing;
    float barWidth, lagWidth, verdictStart, verdictUntil, hitStart = -1;
    int shownSeconds;
    Vector2 shake, fightHome, verdictHome;

    public void Bind(Session session)
    {
        this.session = session;
        fishing = session.Fishing;
        fightHome = fight.anchoredPosition;
        verdictHome = verdict.rectTransform.anchoredPosition;
        barWidth = hpBar.rectTransform.sizeDelta.x;
        foreach (var t in new[] { verdict, damage, gain })
        {
            t.gameObject.SetActive(true);
            t.enabled = false;
        }
        session.PhaseChanged += Show;
        fishing.Judged += OnJudged;
    }

    void Show(Phase phase)
    {
        fight.gameObject.SetActive(phase == Phase.Fight);
        if (phase == Phase.Escaped) Say("도망갔다", "", (float)Fishing.EscapeTime);
        if (phase != Phase.Fight) return;
        fishName.text = fishing.fish.name;
        gradeDot.color = session.Data.gradeColor[(int)fishing.fish.grade];
        lagWidth = barWidth;
        zone.fillAmount = fishing.zone / 360;
        perfect.fillAmount = fishing.zone / 3 / 360;
    }

    void OnJudged(Judge judge, int amount)
    {
        bool hit = judge != Judge.Miss;
        hitStart = Time.time;
        shake = judge switch { Judge.Perfect => new Vector2(0, 2), Judge.Good => new Vector2(0, 1), _ => new Vector2(2, 0) };
        Say(Words[(int)judge], hit ? "-" + amount : "", 0.7f);
        gain.text = $"+{fishing.gained:0.0}초";
        gain.enabled = hit && fishing.gained >= 0.05;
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

    void Update()
    {
        if (fishing.phase == Phase.Fight) ShowFight();

        // 판정은 실제 시각으로 하므로 시간을 멈추는 연출은 쓰지 않는다
        float t = Time.time - hitStart;
        fight.anchoredPosition = fightHome + (hitStart >= 0 && t < 0.2f ? shake * ((int)(t * 25) % 2 == 0 ? 1 : -1) : Vector2.zero);
        if (!verdict.enabled) return;
        t = Time.time - verdictStart;
        verdict.rectTransform.anchoredPosition = verdictHome + Vector2.up * (t < 0.05f ? -2 : t < 0.12f ? 1 : 0);
        if (Time.time > verdictUntil) verdict.enabled = damage.enabled = gain.enabled = false;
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
        timeDial.fillAmount = remain / fishing.fish.limit;
        if (shownSeconds != Mathf.CeilToInt(remain)) seconds.text = (shownSeconds = Mathf.CeilToInt(remain)).ToString();
        bool urgent = remain <= alarmTime;
        timeDial.color = urgent ? alarmColor : timeColor;
        seconds.color = urgent && remain % 0.5f > 0.25f ? alarmColor : Color.white;
    }

    static void SetWidth(Image bar, float width) => bar.rectTransform.sizeDelta = new Vector2(width, bar.rectTransform.sizeDelta.y);
}
