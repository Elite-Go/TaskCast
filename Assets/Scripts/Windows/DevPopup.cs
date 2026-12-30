using System;
using UnityEngine;

/// 개발자 모드. 시험할 때 쓰는 기능을 모아 둔다. 기능을 늘리려면 Refresh에 한 줄 추가한다.
public class DevPopup : Popup
{
    static readonly string[] Times = { "낮", "해 질 녘", "밤" };

    [Tooltip("단추가 들어가는 곳")] [SerializeField] RectTransform list;
    [SerializeField] LabelButton buttonPrefab;

    public override void Bind(Session session)
    {
        base.Bind(session);
        DaylightClock.Forced = null;
        session.PhaseChanged += _ => RefreshIfOpen();
    }

    protected override void Refresh()
    {
        Ui.Clear(list);
        var fishing = session.Fishing;
        Add("코인 +10,000", () => Save.coins += 10_000);
        Add("모든 월드 해금", () => Save.unlocked = Data.worlds.Length - 1);
        Add("강화 모두 최대", () => SetUpgrades(u => u.Max));
        Add("강화 모두 처음", () => SetUpgrades(_ => 0));
        Add("바로 입질", () => fishing.Bite(session.World.Roll(UnityEngine.Random.value)), session.CanTravel);
        Add("바로 낚기", fishing.Win, fishing.phase == Phase.Fight);
        Add("양동이 비우기", () => Save.kept.Clear());
        Add("시간: " + (DaylightClock.Forced is { } now ? Times[(int)now] : "시계"), NextTime);
    }

    void Add(string label, Action act, bool enabled = true)
    {
        var b = Instantiate(buttonPrefab, list);
        b.Show(label, enabled);
        b.OnClick(() => { act(); session.Commit(); });
    }

    void SetUpgrades(Func<UpgradeDef, int> level)
    {
        foreach (var u in Data.upgrades) Save.Level(u.kind) = level(u);
    }

    static void NextTime() => DaylightClock.Forced = DaylightClock.Forced switch
    {
        null => Daylight.Day,
        Daylight.Night => null,
        { } t => t + 1,
    };
}
