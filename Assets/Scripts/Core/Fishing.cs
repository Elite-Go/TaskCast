using System;

/// Caught는 직접 낚아 카드가 떠 있는 동안, Stowed는 저절로 낚아 양동이에 담은 직후.
public enum Phase { Cast, Wait, Bite, Fight, Caught, Escaped, Stowed }
public enum Judge { Perfect, Good, Miss }

/// 낚시 규칙. 화면을 모르며, 모든 시각은 밖에서 넣어 준다.
public class Fishing
{
    public const double CastTime = 0.6, RestTime = 0.8, EscapeTime = 1.2, StowTime = 1.5;
    /// 낚은 카드에서 고르지 않으면 이만큼 뒤에 Session이 대신 정하고 낚시를 이어 간다.
    public const double CardTime = 15;
    const double LeadMin = 0.75, LeadMax = 1.25;
    /// 바늘에 두께가 있어, 그림이 구간에 닿아 보이면 맞은 것으로 친다. 바늘 두께의 절반(도).
    public const double NeedleHalf = 4;
    /// 클릭은 화면 프레임보다 늦게 전달된다. 이만큼 기다린 뒤에 지나침과 시간 초과를 확정한다.
    const double Grace = 0.1;
    /// 새 구간이 나온 직후의 클릭은 연타로 보고 무시한다.
    const double Debounce = 0.25;

    readonly GameData data;
    readonly SaveData save;
    readonly Func<float> random;
    double last, fightStart, zoneShown;

    public Phase phase { get; private set; }
    /// 지금 단계가 끝나는 시각. Fight에서는 제한 시간.
    public double until { get; private set; }
    public FishDef fish { get; private set; }
    public Catch caught { get; private set; }
    /// 입질에 손대지 않아 저절로 낚았거나 놓쳤다.
    public bool auto { get; private set; }

    /// 이번 싸움의 제한 시간(초). 물고기와 상관없이 강화로만 늘어난다.
    public double limit { get; private set; }
    public int hp { get; private set; }
    public int perfects { get; private set; }
    public int judged { get; private set; }
    public float speed { get; private set; }
    /// 판정 구간의 각도.
    public float zone { get; private set; }
    public double zoneFrom { get; private set; }
    public double zoneTo { get; private set; }
    public double restUntil { get; private set; }
    public bool resting => restUntil > 0;

    /// 판정 결과와 피해량.
    public event Action<Judge, int> Judged;
    public event Action Landed;

    public Fishing(GameData data, SaveData save, Func<float> random, double now)
    {
        this.data = data;
        this.save = save;
        this.random = random;
        last = now;
        if (save.HasPending)
        {
            Enter(Phase.Caught, CardTime);
            caught = save.pending;
            fish = data.Fish(caught.fish);
        }
        else Enter(Phase.Cast, CastTime);
    }

    public float Angle(double t) => (float)((t - fightStart) * speed % 360);

    /// 입력이 들어온 시각으로 판정한다. 프레임이 늦어도 결과는 같다.
    public void Click(double t)
    {
        Tick(t);
        if (phase == Phase.Bite) StartFight();
        else if (phase == Phase.Fight && !resting) Strike(t);
    }

    public void Tick(double t)
    {
        last = Math.Max(last, t);
        switch (phase)
        {
            case Phase.Cast when last >= until:
                Enter(Phase.Wait, data.waitMin + (data.waitMax - data.waitMin) * random());
                break;
            case Phase.Wait when last >= until:
                Bite(data.worlds[save.world].Roll(random()));
                break;
            case Phase.Bite when last > until:
                auto = true;
                if (random() < AutoChance(data, save, fish)) Land();
                else Enter(Phase.Escaped, EscapeTime);
                break;
            case Phase.Escaped or Phase.Stowed when last >= until:
                Enter(Phase.Cast, CastTime);
                break;
            case Phase.Fight when last > until + Grace:
                Enter(Phase.Escaped, EscapeTime);
                break;
            case Phase.Fight when resting:
                if (last >= restUntil) NewZone();
                break;
            case Phase.Fight when last > zoneTo + NeedleHalf / speed + Grace:
                Miss();
                break;
        }
    }

    public void Bite(FishDef next)
    {
        fish = next;
        Enter(Phase.Bite, data.Value(UpgradeKind.입질시간, save));
    }

    /// 싸우던 물고기를 바로 낚는다 (개발자 모드).
    public void Win()
    {
        if (phase != Phase.Fight) return;
        hp = 0;
        Land();
    }

    /// 하던 낚시를 접고 다시 던진다.
    public void Resolve(double t)
    {
        last = Math.Max(last, t);
        caught = null;
        Enter(Phase.Cast, CastTime);
    }

    void Enter(Phase next, double length)
    {
        phase = next;
        until = last + length;
    }

    void StartFight()
    {
        auto = false;
        limit = data.Value(UpgradeKind.입질시간, save);
        Enter(Phase.Fight, limit);
        fightStart = last;
        speed = fish.speed * data.Value(UpgradeKind.바늘속도, save);
        zone = fish.zone * data.Value(UpgradeKind.판정구간, save);
        hp = fish.hp;
        perfects = judged = 0;
        NewZone();
    }

    void NewZone()
    {
        restUntil = 0;
        zoneShown = last;
        // 빠른 바늘은 1.25초에 한 바퀴를 넘어 구간을 미리 지나치므로 한 바퀴 안으로 줄인다.
        double max = Math.Min(LeadMax, (360 - zone) / speed);
        zoneFrom = last + LeadMin + (max - LeadMin) * random();
        zoneTo = zoneFrom + zone / speed;
    }

    void Strike(double t)
    {
        if (t > until) { Enter(Phase.Escaped, EscapeTime); return; }
        if (t < zoneShown + Debounce) return;
        double edge = NeedleHalf / speed;
        if (t < zoneFrom - edge || t > zoneTo + edge) { Miss(); return; }
        bool perfect = Math.Abs(t - (zoneFrom + zoneTo) / 2) <= (zoneTo - zoneFrom) / 6;
        int damage = Damage((int)data.Value(UpgradeKind.피해, save), perfect);
        judged++;
        if (perfect) perfects++;
        hp = Math.Max(0, hp - damage);
        // 남은 시간은 처음 제한 시간을 넘지 않는다.
        until = Math.Max(until, Math.Min(until + (perfect ? data.perfectTime : data.goodTime), last + limit));
        if (hp > 0) NewZone();
        Judged?.Invoke(perfect ? Judge.Perfect : Judge.Good, damage);
        if (hp == 0) Land();
    }

    void Miss()
    {
        judged++;
        restUntil = last + RestTime;
        Judged?.Invoke(Judge.Miss, 0);
    }

    void Land()
    {
        if (auto) Enter(Phase.Stowed, StowTime);
        else Enter(Phase.Caught, CardTime);
        caught = new Catch
        {
            fish = fish.id,
            cm = (float)Math.Round(fish.minCm + (fish.maxCm - fish.minCm) * random(), 1),
            // 저절로 낚은 것은 늘 보통이다. 품질은 직접 낚은 보람으로 남긴다.
            // 한 번도 치지 않고 낚으면(개발자 모드) 모두 완벽인 것으로 친다
            auto = auto,
            quality = auto ? 0 : Quality(data, judged == 0 ? 1 : (float)perfects / judged, random()),
        };
        Landed?.Invoke();
    }

    /// 손대지 않아도 낚을 확률. 챔질이 물고기의 체력에 가까울수록 높지만, 아무리 강해도 가끔은 놓친다.
    public static float AutoChance(GameData data, SaveData save, FishDef fish) =>
        Math.Min(data.autoBest, data.autoPower * data.Value(UpgradeKind.피해, save) / fish.hp);

    public static int Damage(int power, bool perfect) => power * (perfect ? 2 : 1);

    /// 보통 0, 우수 1, 최상 2. perfect는 완벽으로 맞힌 비율, roll은 0에서 1까지의 난수.
    public static int Quality(GameData data, float perfect, float roll)
    {
        float best = data.bestChance * perfect;
        return roll < best ? 2 : roll < best + data.goodChance ? 1 : 0;
    }
}
