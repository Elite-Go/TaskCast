using System;

public enum Phase { Cast, Wait, Bite, Fight, Caught, Escaped }
public enum Judge { Perfect, Good, Miss }

/// 낚시 규칙. 화면을 모르며, 모든 시각은 밖에서 넣어 준다.
public class Fishing
{
    public const double CastTime = 0.6, BiteTime = 6, RestTime = 0.8, EscapeTime = 1.2;
    const double LeadMin = 0.75, LeadMax = 1.25;

    readonly GameData data;
    readonly SaveData save;
    readonly Func<float> random;
    double last, fightStart;

    public Phase phase { get; private set; }
    /// 지금 단계가 끝나는 시각. Fight에서는 제한 시간.
    public double until { get; private set; }
    public FishDef fish { get; private set; }
    public Catch caught { get; private set; }

    public int hp { get; private set; }
    public int combo { get; private set; }
    public int perfects { get; private set; }
    public int judged { get; private set; }
    public float speed { get; private set; }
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
            phase = Phase.Caught;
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
                Enter(Phase.Wait, 4 + 8 * random());
                break;
            case Phase.Wait when last >= until:
                fish = data.Roll(random());
                Enter(Phase.Bite, BiteTime);
                break;
            case Phase.Bite when last > until:
            case Phase.Escaped when last >= until:
                Enter(Phase.Cast, CastTime);
                break;
            case Phase.Fight when last > until:
                Enter(Phase.Escaped, EscapeTime);
                break;
            case Phase.Fight when resting:
                if (last >= restUntil) NewZone();
                break;
            case Phase.Fight when last > zoneTo:
                Miss();
                break;
        }
    }

    /// 판매하거나 보관한 뒤 다시 던진다.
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
        Enter(Phase.Fight, fish.limit);
        fightStart = last;
        speed = fish.speed * data.reel[save.reel];
        hp = fish.hp;
        combo = perfects = judged = 0;
        NewZone();
    }

    void NewZone()
    {
        restUntil = 0;
        // 빠른 바늘은 1.25초에 한 바퀴를 넘어 구간을 미리 지나치므로 한 바퀴 안으로 줄인다.
        double max = Math.Min(LeadMax, (360 - fish.zone) / speed);
        zoneFrom = last + LeadMin + (max - LeadMin) * random();
        zoneTo = zoneFrom + fish.zone / speed;
    }

    void Strike(double t)
    {
        if (t < zoneFrom) { Miss(); return; }
        bool perfect = Math.Abs(t - (zoneFrom + zoneTo) / 2) <= (zoneTo - zoneFrom) / 6;
        int damage = Damage(data.damage[save.damage], perfect, combo);
        combo++;
        judged++;
        if (perfect) perfects++;
        hp = Math.Max(0, hp - damage);
        if (hp > 0) NewZone();
        Judged?.Invoke(perfect ? Judge.Perfect : Judge.Good, damage);
        if (hp == 0) Land();
    }

    void Miss()
    {
        combo = 0;
        judged++;
        restUntil = last + RestTime;
        Judged?.Invoke(Judge.Miss, 0);
    }

    void Land()
    {
        phase = Phase.Caught;
        caught = new Catch
        {
            fish = fish.id,
            cm = (float)Math.Round(fish.minCm + (fish.maxCm - fish.minCm) * random(), 1),
            quality = Quality(perfects, judged),
        };
        Landed?.Invoke();
    }

    /// 콤보는 이번 타격 전까지 쌓인 수. 소수는 반올림.
    public static int Damage(int power, bool perfect, int combo) =>
        (power * (perfect ? 2 : 1) * (10 + Math.Min(combo, 5)) + 5) / 10;

    public static int Quality(int perfects, int judged) =>
        perfects * 10 >= judged * 6 ? 2 : perfects * 10 >= judged * 3 ? 1 : 0;
}
