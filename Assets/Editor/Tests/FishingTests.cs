using System;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class FishingTests
{
    GameData data;
    SaveData save;
    float roll;
    Fishing game;
    Judge? judge;
    int damage;

    [SetUp]
    public void SetUp()
    {
        // 규칙의 시각을 보는 시험이라 기다림은 짧게 고정한다. 에셋의 값은 따로 확인한다
        data = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameData>("Assets/Data/GameData.asset"));
        (data.waitMin, data.waitMax) = (4, 12);
        data.Upgrade(UpgradeKind.입질시간).values[0] = 6;
        save = SaveData.New(data);
        roll = 0; // 피라미, 대기 4초, 구간은 0.75초 뒤
        game = Start();
    }

    Fishing Start()
    {
        judge = null;
        var g = new Fishing(data, save, () => roll, 0);
        g.Judged += (j, d) => { judge = j; damage = d; };
        return g;
    }

    /// 물고기를 물게 하고 싸움을 시작한다. 시작 시각을 돌려준다.
    double Hook(string id)
    {
        float before = 0, total = data.worlds[0].fish.Sum(f => f.weight);
        foreach (var f in data.worlds[0].fish) { if (f.id == id) break; before += f.weight; }
        game.Tick(1);
        roll = (before + 0.01f) / total;
        game.Tick(20);
        Assert.AreEqual(Phase.Bite, game.phase);
        roll = 0;
        game.Click(20);
        Assert.AreEqual(Phase.Fight, game.phase);
        Assert.AreEqual(id, game.fish.id);
        return 20;
    }

    [TestCase(0, 45, 0, 7), TestCase(1, 90, 0, 7), TestCase(0, 45, 1, 7.5), TestCase(0, 45, 6, 10)]
    public void 입질은_45초에서_90초_사이에_오고_7초에서_10초까지_기다린다(float r, double wait, int level, double bite)
    {
        data = AssetDatabase.LoadAssetAtPath<GameData>("Assets/Data/GameData.asset");
        save.fightTime = level;
        game = Start();
        roll = r;
        game.Tick(Fishing.CastTime);
        game.Tick(Fishing.CastTime + wait - 0.01);
        Assert.AreEqual(Phase.Wait, game.phase);
        game.Tick(Fishing.CastTime + wait + 0.01);
        Assert.AreEqual(Phase.Bite, game.phase);
        game.Tick(Fishing.CastTime + wait + bite - 0.1);
        Assert.AreEqual(Phase.Bite, game.phase);
        game.Tick(Fishing.CastTime + wait + bite + 0.1);
        Assert.AreNotEqual(Phase.Bite, game.phase);
    }

    [TestCase(0, "smelt", 7), TestCase(1, "smelt", 7.5), TestCase(6, "smelt", 10), TestCase(6, "moonwhale", 10)]
    public void 싸움_시간은_물고기와_상관없이_강화_값이다(int level, string id, double limit)
    {
        data = AssetDatabase.LoadAssetAtPath<GameData>("Assets/Data/GameData.asset");
        save.fightTime = level;
        game = Start();
        game.Tick(Fishing.CastTime);
        game.Bite(data.Fish(id));
        game.Click(1);
        Assert.AreEqual((Phase.Fight, limit), (game.phase, game.until - 1));
    }

    double Mid => (game.zoneFrom + game.zoneTo) / 2;

    [Test]
    public void 판정_경계값()
    {
        const double e = 1e-6;
        (Func<double> at, Judge want)[] cases =
        {
            (() => game.zoneFrom - Fishing.NeedleHalf / game.speed - e, Judge.Miss),
            (() => game.zoneFrom - Fishing.NeedleHalf / game.speed + e, Judge.Good),
            (() => Mid - (game.zoneTo - game.zoneFrom) / 6 - e, Judge.Good),
            (() => Mid - (game.zoneTo - game.zoneFrom) / 6 + e, Judge.Perfect),
            (() => Mid + (game.zoneTo - game.zoneFrom) / 6 - e, Judge.Perfect),
            (() => Mid + (game.zoneTo - game.zoneFrom) / 6 + e, Judge.Good),
            (() => game.zoneTo + Fishing.NeedleHalf / game.speed - e, Judge.Good),
            (() => game.zoneTo + Fishing.NeedleHalf / game.speed + e, Judge.Miss),
        };
        foreach (var (at, want) in cases)
        {
            game = Start();
            Hook("carp");
            game.Click(at());
            Assert.AreEqual(want, judge);
        }
    }

    [Test]
    public void 화면이_먼저_지나가도_입력_시각으로_판정한다()
    {
        Hook("moonwhale");
        double edge = Mid + (game.zoneTo - game.zoneFrom) / 6;
        game.Tick(edge + 0.005);
        game.Click(edge - 0.005);
        Assert.AreEqual(Judge.Perfect, judge);
        // 구간 끝에서 누른 클릭이 다음 프레임에 도착해도 지나침이 되지 않는다.
        judge = null;
        edge = game.zoneTo;
        game.Tick(edge + 0.04);
        Assert.IsNull(judge);
        game.Click(edge - 0.001);
        Assert.AreEqual((Judge?)Judge.Good, judge);
    }

    [Test]
    public void 새_구간이_나온_직후의_연타는_무시한다()
    {
        double now = Hook("carp");
        game.Click(now + 0.15); // 입질을 두 번 누름
        Assert.IsNull(judge);
        double hit = Mid;
        game.Click(hit);
        judge = null;
        game.Click(hit + 0.15);
        Assert.IsNull(judge);
        Assert.AreEqual(1, game.judged);
        game.Click(hit + 0.4);
        Assert.AreEqual((Judge?)Judge.Miss, judge);
    }

    [Test]
    public void 맞히면_제한_시간이_늘지만_처음_시간을_넘지_않는다()
    {
        Hook("moonwhale");
        double until = game.until;
        game.Click(game.zoneFrom + 0.001);
        Assert.AreEqual(data.goodTime, game.until - until, 1e-6);
        game.Click(game.zoneFrom + 0.001); // 한 번 더 써야 1초가 늘어날 자리가 생긴다
        until = game.until;
        game.Click(Mid);
        Assert.AreEqual(data.perfectTime, game.until - until, 1e-6);
        until = game.until;
        game.Click(game.zoneFrom - 0.2);
        Assert.AreEqual(until, game.until);
        game = Start();
        Hook("moonwhale");
        for (int i = 0; i < 20; i++)
        {
            double t = Mid;
            game.Click(t);
            Assert.LessOrEqual(game.until - t, game.limit + 1e-9);
        }
    }

    [Test]
    public void 밝은_눈은_판정_구간을_넓힌다()
    {
        Hook("moonwhale");
        double narrow = game.zoneTo - game.zoneFrom;
        save.sight = data.Upgrade(UpgradeKind.판정구간).Max;
        game = Start();
        Hook("moonwhale");
        Assert.AreEqual(1.8, (game.zoneTo - game.zoneFrom) / narrow, 1e-3);
    }

    [Test]
    public void 영도를_넘는_구간도_가운데가_완벽()
    {
        // 첫 타격 뒤에 나오는 구간이 0도에 걸치는 배치를 찾는다.
        for (int i = 0; i <= 100; i++)
        {
            game = Start();
            Hook("carp");
            roll = i / 100f;
            game.Click(Mid);
            if (game.Angle(game.zoneFrom) > game.Angle(game.zoneTo)) break;
        }
        Assert.Greater(game.Angle(game.zoneFrom), game.Angle(game.zoneTo), "0도를 넘는 구간이 나와야 한다");
        judge = null;
        game.Click(Mid);
        Assert.AreEqual(Judge.Perfect, judge);
    }

    [Test]
    public void 구간은_약_1초_뒤이고_바늘이_미리_지나치지_않는다()
    {
        foreach (var f in data.worlds[0].fish)
            foreach (float r in new[] { 0f, 0.5f, 1f })
                for (int reel = 0; reel < data.Upgrade(UpgradeKind.바늘속도).values.Length; reel++)
                {
                    save.reel = reel;
                    game = Start();
                    double now = Hook(f.id);
                    roll = r;
                    game.Click(now + 0.3); // 실패 뒤 새 구간
                    game.Tick(now + 1.2);
                    double lead = game.zoneFrom - (now + 1.2);
                    Assert.That(lead, Is.InRange(0.75 - 1e-6, 1.25 + 1e-6), f.name);
                    Assert.LessOrEqual((game.zoneTo - (now + 1.2)) * game.speed, 360 + 1e-3, f.name);
                }
    }

    [Test]
    public void 감속_단계별_달빛고래_판정_창()
    {
        int[] ms = { 78, 83, 88, 95, 102, 111 };
        for (int i = 0; i < ms.Length; i++)
        {
            save.reel = i;
            game = Start();
            Hook("moonwhale");
            Assert.AreEqual(ms[i], (game.zoneTo - game.zoneFrom) * 1000, 0.6);
        }
    }

    [Test]
    public void 실패하면_잠시_쉰다()
    {
        Hook("carp");
        game.Click(Mid);
        double t = game.zoneFrom - 0.2;
        game.Click(t);
        Assert.AreEqual((Judge?)Judge.Miss, judge);
        judge = null;
        game.Click(t + 0.5);
        Assert.IsNull(judge, "쉬는 동안의 클릭은 무시");
        game.Tick(t + 0.81);
        Assert.IsFalse(game.resting);
    }

    [Test]
    public void 구간을_그냥_지나치면_실패()
    {
        Hook("carp");
        int hp = game.hp;
        game.Tick(game.zoneTo + 0.2);
        Assert.AreEqual((Judge?)Judge.Miss, judge);
        Assert.AreEqual(hp, game.hp);
    }

    [Test]
    public void 제한_시간과_겹친_마지막_타격은_입력_시각으로_가른다()
    {
        save.damage = data.Upgrade(UpgradeKind.피해).Max;
        foreach (var (offset, want) in new[] { (0, Phase.Caught), (1e-4, Phase.Escaped) })
        {
            // 제한 시간이 구간 안에 들어오는 배치를 찾는다.
            bool overlaps = false;
            for (int i = 0; i < 100 && !overlaps; i++)
            {
                game = Start();
                Hook("minnow");
                roll = i / 100f;
                for (int n = 0; n < 50 && game.phase == Phase.Fight && !overlaps; n++)
                {
                    overlaps = !game.resting && game.zoneFrom < game.until && game.zoneTo > game.until;
                    if (!overlaps) game.Tick(game.resting ? game.restUntil : game.zoneTo + 0.2);
                }
            }
            Assert.IsTrue(overlaps);
            double click = game.until + offset;
            game.Click(click);
            game.Tick(click + 0.15); // 화면 프레임은 제한 시간 뒤에 온다
            Assert.AreEqual(want, game.phase);
        }
    }

    [Test]
    public void 시간_초과면_도망가고_다시_던진다()
    {
        double t = Hook("carp");
        for (; t < 40 && game.phase == Phase.Fight; t += 0.05) game.Tick(t);
        Assert.AreEqual(Phase.Escaped, game.phase);
        Assert.AreEqual(20 + data.Value(UpgradeKind.입질시간, save), t, 0.2);
        game.Tick(t + 1.3);
        Assert.AreEqual(Phase.Cast, game.phase);
    }

    [Test]
    public void 입질을_두면_저절로_보통_품질로_낚고_다시_던진다()
    {
        int landed = 0;
        game.Landed += () => landed++;
        game.Tick(1);
        game.Tick(20);
        game.Tick(26.01);
        Assert.AreEqual((Phase.Stowed, true, 1), (game.phase, game.auto, landed));
        Assert.AreEqual(("minnow", 0, true), (game.caught.fish, game.caught.quality, game.caught.auto));
        game.Click(26.5);
        Assert.AreEqual(Phase.Stowed, game.phase, "담는 동안의 클릭은 무시");
        game.Tick(27.6);
        Assert.AreEqual(Phase.Cast, game.phase);
        // 다음 물고기를 직접 낚으면 저절로 낚은 것이 아니다
        game.Tick(30);
        game.Tick(40);
        game.Click(40);
        Assert.AreEqual((Phase.Fight, false), (game.phase, game.auto));
    }

    [Test]
    public void 힘이_모자라면_저절로_낚기_어렵고_강해도_다섯_번에_한_번은_놓친다()
    {
        var whale = data.Fish("moonwhale");
        foreach (var (level, r, want) in new[] { (0, 0.5f, Phase.Escaped), (0, 0.01f, Phase.Stowed), (18, 0.79f, Phase.Stowed), (18, 0.81f, Phase.Escaped) })
        {
            save.damage = level;
            game = Start();
            game.Bite(whale);
            roll = r;
            game.Tick(data.Value(UpgradeKind.입질시간, save) + 0.01);
            Assert.AreEqual(want, game.phase, $"챔질 {level}, 난수 {r}");
        }
        // 첫 월드의 일반 물고기는 처음부터 가장 높은 확률로 낚는다
        save.damage = 0;
        foreach (var f in data.worlds[0].fish.Where(f => f.hp <= 8)) Assert.AreEqual(0.8f, Fishing.AutoChance(data, save, f), f.name);
    }

    [Test]
    public void 피해와_품질_계산()
    {
        Assert.AreEqual(1, Fishing.Damage(1, false));
        Assert.AreEqual(52, Fishing.Damage(26, true));
        float best = data.bestChance, good = data.goodChance;
        Assert.AreEqual(2, Fishing.Quality(data, 1, best - 0.01f));
        Assert.AreEqual(1, Fishing.Quality(data, 1, best + 0.01f));
        Assert.AreEqual(1, Fishing.Quality(data, 1, best + good - 0.01f));
        Assert.AreEqual(0, Fishing.Quality(data, 1, best + good + 0.01f));
        Assert.AreEqual(1, Fishing.Quality(data, 0.5f, best - 0.01f), "완벽이 절반이면 최상도 절반");
        Assert.AreEqual(1, Fishing.Quality(data, 0, 0), "완벽이 없으면 최상도 없다");
    }

    [Test]
    public void 완벽만_치면_모든_물고기를_낚는다()
    {
        save.damage = data.Upgrade(UpgradeKind.피해).Max;
        foreach (var f in data.worlds[0].fish)
        {
            game = Start();
            Hook(f.id);
            for (int i = 0; i < 100 && game.phase == Phase.Fight; i++) game.Click(Mid);
            Assert.AreEqual(Phase.Caught, game.phase, f.name);
            Assert.AreEqual(2, game.caught.quality);
            Assert.That(game.caught.cm, Is.InRange(f.minCm, f.maxCm));
        }
    }

    [Test]
    public void 등장_확률()
    {
        foreach (var w in data.worlds) Assert.AreEqual(100, w.fish.Sum(f => f.weight), 1e-3, w.title);
        Assert.AreEqual("minnow", data.worlds[0].Roll(0).id);
        Assert.AreEqual("crucian", data.worlds[0].Roll(0.2301f).id);
        Assert.AreEqual("moonwhale", data.worlds[0].Roll(0.9999f).id);
        Assert.AreEqual("moonwhale", data.worlds[0].Roll(1).id);
    }
}
