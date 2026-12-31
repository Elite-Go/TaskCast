using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class SaveTests
{
    [TestCase(9, null), TestCase(10, "medal_bronze"), TestCase(24, "medal_bronze"), TestCase(25, "medal_silver"), TestCase(39, "medal_silver"), TestCase(40, "medal_gold"), TestCase(59, "medal_gold"), TestCase(60, "medal_rainbow")]
    public void 많이_낚을수록_도감_테두리가_좋아진다(int count, string frame) => Assert.AreEqual(frame, data.Medal(count)?.frame.name);

    [Test]
    public void 팔거나_납품할_때만_번_코인을_알린다()
    {
        var s = new Session(data, path, false);
        int earned = 0;
        s.Earned += n => earned += n;
        s.Save.pending = new Catch { fish = "carp", cm = 50, quality = 2 };
        s.SellPending();
        s.Save.kept.Add(new Catch { fish = "carp", cm = 50 });
        s.SellKept(s.Save.kept[0]);
        var o = s.Save.orders[0];
        for (int i = 0; i < o.count; i++) s.Save.kept.Add(new Catch { fish = o.fish, cm = 999 });
        s.Deliver(o);
        Assert.AreEqual(s.Save.coins, earned);
        Assert.Greater(earned, o.reward);
        int before = earned;
        s.SwapOrder(s.Save.orders[1]);
        Assert.AreEqual(before, earned);
    }

    Order Wants(string id, int count, float minCm = 0)
    {
        var o = new Order { fish = id, count = count, minCm = minCm, reward = 500 };
        save.orders.Add(o);
        return o;
    }

    [Test]
    public void 의뢰는_조건에_맞는_싼_물고기부터_가져간다()
    {
        var o = Wants("carp", 2, 20);
        save.kept.Add(new Catch { fish = "carp", cm = 50, quality = 2 });
        save.kept.Add(new Catch { fish = "carp", cm = 19, quality = 0 });
        save.kept.Add(new Catch { fish = "carp", cm = 50, quality = 0 });
        save.kept.Add(new Catch { fish = "trout", cm = 50, quality = 0 });
        save.kept.Add(new Catch { fish = "carp", cm = 50, quality = 1 });
        Assert.IsTrue(save.Deliver(data, o, 1000));
        Assert.AreEqual(500, save.coins);
        CollectionAssert.AreEqual(new[] { "carp2", "carp0", "trout0" }, save.kept.Select(c => c.fish + c.quality));
        Assert.AreEqual(19, save.kept[1].cm, "작은 것은 그대로");
    }

    [Test]
    public void 납품하면_3분_뒤에_다음_의뢰가_오고_껐다_켜도_이어진다()
    {
        save.FillOrders(data, () => 0, 1000);
        var o = save.orders[0];
        for (int i = 0; i < o.count * 2; i++) save.kept.Add(new Catch { fish = o.fish, cm = 999 });
        Assert.IsTrue(save.Deliver(data, o, 1000));
        int coins = save.coins;
        Assert.IsFalse(save.Deliver(data, o, 1001), "두 번 받을 수 없다");
        Assert.IsFalse(save.SwapOrder(data, o, () => 0, 1001), "기다림을 교체로 건너뛸 수 없다");
        Assert.IsFalse(save.Wanted(save.kept[0]));
        Assert.AreEqual(coins, save.coins);
        save.Write(path);
        var s = SaveData.Load(path, data);
        Assert.IsFalse(s.FillOrders(data, () => 0, 1179));
        Assert.IsTrue(s.orders[0].Done);
        Assert.IsTrue(s.FillOrders(data, () => 0, 1180));
        Assert.IsFalse(s.orders[0].Done);
        Assert.AreEqual(2, s.orders.Count);
    }

    [Test]
    public void 의뢰는_무료로_바꾸고_5분_뒤에_다시_바꿀_수_있다()
    {
        save.FillOrders(data, () => 0, 1000);
        var other = save.orders[1];
        Assert.IsTrue(save.SwapOrder(data, save.orders[0], () => 0, 1000));
        Assert.AreEqual(0, save.coins);
        Assert.AreSame(other, save.orders[1]);
        Assert.IsFalse(save.SwapOrder(data, save.orders[0], () => 0, 1299));
        Assert.IsTrue(save.SwapOrder(data, other, () => 0, 1000), "칸마다 따로 기다린다");
        Assert.IsTrue(save.SwapOrder(data, save.orders[0], () => 0, 1300));
        // 시계를 하루 뒤로 돌려도 5분만 기다리면 된다
        save.FillOrders(data, () => 0, 1300 - 86400);
        Assert.IsTrue(save.SwapOrder(data, save.orders[0], () => 0, 1600 - 86400));
    }

    [Test]
    public void 의뢰_칸은_강화한_만큼_늘고_잡아_본_물고기가_없어도_채워진다()
    {
        for (int level = 0; level < 4; level++)
        {
            save.board = level;
            Assert.IsTrue(save.FillOrders(data, () => 0.5f, 0));
            Assert.AreEqual(2 + level, save.orders.Count);
            Assert.IsFalse(save.FillOrders(data, () => 0.5f, 0));
        }
        save.board = 0;
        Assert.IsTrue(save.FillOrders(data, () => 0, 0));
        Assert.AreEqual(2, save.orders.Count);
    }

    [Test]
    public void 판매가_강화는_판매와_의뢰_보상에_함께_붙는다()
    {
        var o = Wants("carp", 1);
        var c = Fish("carp", 2);
        Assert.AreEqual((209, 500), (save.Price(data, c), save.Reward(data, o)));
        save.sale = 1;
        Assert.AreEqual((230, 550), (save.Price(data, c), save.Reward(data, o)));
        save.sale = 10;
        Assert.AreEqual((418, 1000), (save.Price(data, c), save.Reward(data, o)));
        save.kept.Add(c);
        save.SellKept(data, c);
        Assert.AreEqual(418, save.coins);
    }

    [Test]
    public void 모자란_의뢰는_납품할_수_없고_필요한_물고기를_알려_준다()
    {
        var o = Wants("carp", 1, 20);
        Assert.IsFalse(save.Wanted(new Catch { fish = "carp", cm = 19 }));
        Assert.IsTrue(save.Wanted(new Catch { fish = "carp", cm = 20 }));
        Assert.IsFalse(save.Deliver(data, o, 0));
        Assert.AreEqual(0, save.coins);
        save.kept.Add(new Catch { fish = "carp", cm = 20 });
        Assert.IsFalse(save.Wanted(new Catch { fish = "carp", cm = 20 }), "다 모았으면 더 필요 없다");
    }

    [Test]
    public void 새_의뢰는_늘_할_수_있는_것이고_파는_것보다_낫다()
    {
        var random = new System.Random(1);
        for (int n = 0; n < 400; n++)
        {
            var s = SaveData.New(data);
            s.world = s.unlocked = n % data.worlds.Length;
            if (n % 3 == 0) foreach (var w in data.worlds) foreach (var f in w.fish) s.Land(new Catch { fish = f.id }, DateTime.Now);
            s.sale = n % 11;
            s.FillOrders(data, () => n % 5 == 0 ? 1 : (float)random.NextDouble(), 0);
            Assert.AreEqual(2, s.orders.Select(o => o.fish).Distinct().Count());
            foreach (var o in s.orders)
            {
                var f = data.Fish(o.fish);
                Assert.IsTrue(f.grade == Grade.일반 || f.grade <= Grade.희귀 && s.Record(f) != null, f.name);
                Assert.LessOrEqual(o.count, data.Upgrade(UpgradeKind.양동이).values[0]);
                Assert.Greater(o.count, 0);
                Assert.IsTrue(o.minCm == 0 || o.minCm > f.minCm && o.minCm < f.maxCm, f.name);
                Assert.Greater(s.Reward(data, o), o.count * s.Price(data, new Catch { fish = f.id, quality = 2 }), f.name);
            }
        }
    }

    [Test]
    public void 의뢰와_입질_설정이_없던_저장_파일도_열리고_의뢰는_다시_켜도_같다()
    {
        File.WriteAllText(path, "{\"version\":1,\"coins\":88,\"kept\":[{\"fish\":\"carp\",\"cm\":50}]}");
        var first = new Session(data, path, false).Save;
        Assert.AreEqual(88, first.coins);
        Assert.AreEqual(1, first.kept.Count);
        Assert.IsFalse(first.biteMuted);
        Assert.IsFalse(first.overFullscreen);
        Assert.AreEqual(2, first.orders.Count);
        Assert.AreEqual(JsonUtility.ToJson(first), JsonUtility.ToJson(new Session(data, path, false).Save));
    }

    [Test]
    public void 강화는_해금한_월드의_단계까지만_오른다()
    {
        foreach (var u in data.upgrades)
        {
            Assert.AreEqual(u.values.Length, u.costs.Length, u.name);
            Assert.AreEqual(u.Max, u.Cap(data.worlds.Length - 1), u.name + ": 마지막 월드에서는 끝까지 오른다");
            for (save.unlocked = 0; save.unlocked < data.worlds.Length; save.unlocked++)
            {
                save.coins = int.MaxValue;
                while (save.Upgrade(u)) { }
                Assert.AreEqual(u.Cap(save.unlocked), save.Level(u.kind), u.name);
            }
        }
        Assert.Less(data.Upgrade(UpgradeKind.피해).Cap(0), data.Upgrade(UpgradeKind.피해).Cap(1));
    }

    [Test]
    public void 저장_파일이_잠겨도_멈추지_않고_풀리면_저장된다()
    {
        var session = new Session(data, path, false);
        session.Commit();
        int notified = 0;
        session.Changed += () => notified++;
        session.Save.coins = 77;
        using (new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.None)) session.Commit();
        Assert.AreEqual(1, notified, "화면에는 바로 알린다");
        Assert.AreEqual(0, SaveData.Load(path, data).coins);
        session.Commit();
        Assert.AreEqual(77, SaveData.Load(path, data).coins);
    }

    GameData data;
    SaveData save;
    string dir, path;

    [SetUp]
    public void SetUp()
    {
        data = AssetDatabase.LoadAssetAtPath<GameData>("Assets/Data/GameData.asset");
        save = SaveData.New(data);
        dir = Path.Combine(Path.GetTempPath(), "taskcast-" + Guid.NewGuid());
        Directory.CreateDirectory(dir);
        path = Path.Combine(dir, "save.json");
    }

    [TearDown]
    public void TearDown() => Directory.Delete(dir, true);

    bool Buy(UpgradeKind kind) => save.Upgrade(data.Upgrade(kind));
    Catch Fish(string id, int quality = 0) => new() { fish = id, cm = 10, quality = quality };

    [Test]
    public void 코인이_부족하면_아무것도_바뀌지_않는다()
    {
        save.coins = 29;
        Assert.IsFalse(Buy(UpgradeKind.피해));
        Assert.IsFalse(Buy(UpgradeKind.바늘속도));
        Assert.IsFalse(Buy(UpgradeKind.판정구간));
        Assert.IsFalse(save.BuyRod(data.rods[1]));
        Assert.IsFalse(Buy(UpgradeKind.양동이));
        Assert.AreEqual(29, save.coins);
        Assert.AreEqual(0, save.damage);
        save.coins = 30;
        Assert.IsTrue(Buy(UpgradeKind.피해));
        Assert.AreEqual(0, save.coins);
        Assert.AreEqual(1, save.damage);
    }

    [Test]
    public void 전부_사면_더_살_수_없고_합계가_계획과_같다()
    {
        save.coins = 1_000_000;
        while (Buy(UpgradeKind.피해)) { }
        while (Buy(UpgradeKind.바늘속도)) { }
        while (Buy(UpgradeKind.판정구간)) { }
        Assert.AreEqual(12640 + 6130 + 7060, 1_000_000 - save.coins);
        int before = save.coins;
        foreach (var r in data.rods) save.BuyRod(r);
        while (Buy(UpgradeKind.양동이)) { }
        Assert.AreEqual(6000, before - save.coins);
        Assert.IsFalse(save.BuyRod(data.rods[1]));
        Assert.AreEqual(20, save.Room(data));
    }

    [Test]
    public void 판매가는_품질만큼_오른다()
    {
        Assert.AreEqual(910, save.Price(data, Fish("salmon", 1)));
        Assert.AreEqual(5720, save.Price(data, Fish("goldkoi", 2)));
    }

    [Test]
    public void 양동이가_가득_차면_보관은_막히고_판매는_된다()
    {
        for (int i = 0; i < 5; i++)
        {
            save.Land(Fish("minnow"), DateTime.Today);
            Assert.IsTrue(save.KeepPending(data));
        }
        save.Land(Fish("minnow"), DateTime.Today);
        Assert.IsFalse(save.KeepPending(data));
        Assert.IsTrue(save.HasPending);
        save.SellPending(data);
        Assert.AreEqual(30, save.coins);
        Assert.IsFalse(save.HasPending);
        save.coins = 150;
        Assert.IsTrue(Buy(UpgradeKind.양동이));
        Assert.AreEqual(8, save.Room(data));
    }

    [Test]
    public void 값이_오르기_전에_걸린_의뢰도_파는_것보다_낫다()
    {
        string path = Path.GetTempFileName();
        File.WriteAllText(path, "{\"version\":1,\"orders\":[{\"fish\":\"trout\",\"count\":2,\"reward\":180},{\"fish\":\"carp\",\"count\":1,\"minCm\":50,\"reward\":67}]}");
        var s = SaveData.Load(path, data);
        File.Delete(path);
        Assert.AreEqual(2, s.orders.Count);
        foreach (var o in s.orders) Assert.Greater(s.Reward(data, o), o.count * s.Price(data, Fish(o.fish, 2)), o.fish);
    }

    [Test]
    public void 저절로_낚은_물고기는_85퍼센트_값이다()
    {
        var c = Fish("carp");
        Assert.AreEqual(95, save.Price(data, c));
        c.auto = true;
        Assert.AreEqual(81, save.Price(data, c));
    }

    /// 저절로 낚아 담는다.
    void Stow(string fish, float cm = 20)
    {
        save.Land(new Catch { fish = fish, cm = cm }, DateTime.Now);
        save.Stow(data);
        Assert.IsFalse(save.HasPending);
    }

    [Test]
    public void 저절로_낚은_물고기는_담고_가득_차면_절반_값에_판다()
    {
        save.orders.Clear();
        for (int i = 0; i < 5; i++) Stow("carp");
        Assert.AreEqual((5, 0), (save.kept.Count, save.coins));
        Stow("salmon");
        Assert.AreEqual((5, 325), (save.kept.Count, save.coins));
        Assert.IsTrue(save.kept.All(c => c.fish == "carp"), "담아 둔 것은 건드리지 않는다");
    }

    [Test]
    public void 가득_차도_의뢰_물고기는_쓸데없는_것과_바꿔_담는다()
    {
        save.orders.Clear();
        save.orders.Add(new Order { fish = "trout", count = 1, reward = 1 });
        save.orders.Add(new Order { fish = "minnow", count = 1, reward = 1 });
        save.kept.Add(new Catch { fish = "crucian", cm = 10, quality = 2 });
        for (int i = 0; i < 4; i++) Stow("minnow");
        Stow("trout");
        // 남는 피라미 하나가 15코인에 팔리고, 품질이 좋은 붕어는 남는다
        CollectionAssert.AreEquivalent(new[] { "crucian", "minnow", "minnow", "minnow", "trout" }, save.kept.Select(c => c.fish));
        Assert.AreEqual(15, save.coins);
        Stow("trout"); // 다 모았으면 바꾸지 않는다
        Assert.AreEqual((1, 15 + 90), (save.kept.Count(c => c.fish == "trout"), save.coins));
    }

    [Test]
    public void 도감은_최대_크기와_첫_기록을_남긴다()
    {
        save.Land(new Catch { fish = "carp", cm = 50 }, new DateTime(2026, 12, 28));
        save.Land(new Catch { fish = "carp", cm = 40 }, new DateTime(2027, 1, 1));
        var e = save.dex.Single();
        Assert.AreEqual((50f, 2, "26.12.28"), (e.maxCm, e.count, e.first));
    }

    [Test]
    public void 도감_테두리는_직접_낚은_것만_센다()
    {
        for (int i = 0; i < 12; i++) save.Land(new Catch { fish = "carp", auto = i % 4 == 0 }, DateTime.Today);
        save.Write(path);
        var e = SaveData.Load(path, data).dex.Single();
        Assert.AreEqual((12, 9), (e.count, e.ByHand));
        Assert.IsNull(data.Medal(e.ByHand));
    }

    [Test]
    public void 저장하고_다시_읽는다()
    {
        save.coins = 77;
        save.Land(Fish("eel", 2), DateTime.Today);
        save.Write(path);
        var s = SaveData.Load(path, data);
        Assert.AreEqual(77, s.coins);
        Assert.AreEqual("eel", s.pending.fish);
        Assert.AreEqual(Phase.Caught, new Fishing(data, s, () => 0, 0).phase);
    }

    [TestCase("")]
    [TestCase("{\"coins\": 5")]
    [TestCase("{}")]
    [TestCase("\0\0\0\0")]
    public void 손상된_파일은_직전_저장으로_복구한다(string broken)
    {
        save.coins = 10;
        save.Write(path);
        save.coins = 20;
        save.Write(path);
        File.WriteAllText(path, broken);
        Assert.AreEqual(10, SaveData.Load(path, data).coins);
        Assert.AreEqual(broken, File.ReadAllText(path + ".corrupt"));
        File.WriteAllText(path + ".bak", broken);
        Assert.AreEqual(0, SaveData.Load(path, data).coins);
    }

    [TestCase("", 0)]
    [TestCase(",\"bait\":1", 2)]
    [TestCase(",\"bait\":3", 6)]
    [TestCase(",\"bait\":3,\"fightTime\":4", 4)]
    public void 옛_저장의_입질_시간_강화는_같은_초로_옮긴다(string field, int expected)
    {
        File.WriteAllText(path, "{\"version\":1" + field + "}");
        Assert.AreEqual(expected, SaveData.Load(path, data).fightTime);
    }

    [TestCase("", 55)]
    [TestCase(",\"volume\":0", 0)]
    [TestCase(",\"volume\":1", 25)]
    [TestCase(",\"volume\":9", 100)]
    [TestCase(",\"volume\":1,\"sound\":40", 40)]
    [TestCase(",\"sound\":999", 100)]
    public void 옛_저장의_소리_크기를_퍼센트로_옮긴다(string field, int expected)
    {
        File.WriteAllText(path, "{\"version\":1,\"coins\":5" + field + "}");
        var s = SaveData.Load(path, data);
        Assert.AreEqual((5, expected), (s.coins, s.sound));
    }

    [TestCase(0, Daylight.Day), TestCase(200, Daylight.Day), TestCase(345, Daylight.Dusk), TestCase(500, Daylight.Night), TestCase(600, Daylight.Day), TestCase(1100, Daylight.Night)]
    public void 하루는_10분마다_되풀이된다(double seconds, Daylight expected)
    {
        var (from, to, _) = DaylightClock.At(seconds, 600);
        Assert.AreEqual((expected, expected), (from, to));
    }

    [Test]
    public void 시간대는_끊기지_않고_이어진다()
    {
        // 시간대마다 그 빛이 차지하는 비중. 0.1초 사이에 크게 바뀌면 화면이 튄다
        float Share(double s, Daylight d)
        {
            var (from, to, mix) = DaylightClock.At(s, 600);
            return (from == d ? 1 - mix : 0) + (to == d ? mix : 0);
        }
        for (double s = 0; s < 1300; s += 0.1)
            foreach (Daylight d in Enum.GetValues(typeof(Daylight)))
                Assert.AreEqual(Share(s, d), Share(s + 0.1, d), 0.01f, $"{s}초 {d}");
    }

    [Test]
    public void 범위를_벗어난_값은_바로잡는다()
    {
        File.WriteAllText(path, "{\"version\":1,\"coins\":-5,\"damage\":99,\"reel\":-1,\"scale\":9,\"rod\":\"x\",\"bucket\":9,"
            + "\"kept\":[{\"fish\":\"nope\"},{\"fish\":\"carp\",\"quality\":9}]}");
        var s = SaveData.Load(path, data);
        Assert.AreEqual((0, 18, 0, "rod_0", 5), (s.coins, s.damage, s.reel, s.rod, s.bucket));
        Assert.AreEqual(3, s.scale);
        Assert.AreEqual(1, s.kept.Count);
        Assert.AreEqual(2, s.kept[0].quality);
    }

    [Test]
    public void 수조가_있던_저장의_물고기는_모두_양동이로_옮긴다()
    {
        string fish = string.Join(",", Enumerable.Repeat("{\"fish\":\"carp\",\"tank\":1,\"shown\":true}", 13));
        File.WriteAllText(path, "{\"version\":1,\"coins\":7,\"tanks\":[1,0],\"props\":[\"arch\"],\"kept\":[" + fish + "]}");
        var s = SaveData.Load(path, data);
        Assert.AreEqual((13, 14, 7), (s.kept.Count, s.Room(data), s.coins));
    }

    [Test]
    public void 월드는_순서대로_골드를_내고_해금한다()
    {
        int price = data.worlds[1].price;
        save.coins = price - 1;
        Assert.IsFalse(save.UnlockWorld(data));
        Assert.AreEqual((price - 1, 0), (save.coins, save.unlocked));
        save.coins = 100_000_000;
        while (save.UnlockWorld(data)) { }
        Assert.AreEqual(data.worlds.Length - 1, save.unlocked);
        Assert.AreEqual(data.worlds.Skip(1).Sum(w => w.price), 100_000_000 - save.coins);
    }

    [Test]
    public void 다른_월드의_물고기와_기록은_다시_읽어도_남는다()
    {
        var far = data.worlds[^1].fish[0];
        save.Land(Fish(far.id), DateTime.Today);
        save.KeepPending(data);
        save.Write(path);
        var s = SaveData.Load(path, data);
        Assert.AreEqual((far.id, 1), (s.kept.Single().fish, s.Record(far).count));
        File.WriteAllText(path, "{\"version\":1,\"world\":99,\"unlocked\":1}");
        s = SaveData.Load(path, data);
        Assert.AreEqual((1, 1), (s.world, s.unlocked));
    }

    [Test]
    public void 초기화하면_설정만_남는다()
    {
        save.coins = 500;
        Buy(UpgradeKind.피해);
        save.unlocked = save.world = 1;
        save.Land(Fish("carp"), DateTime.Today);
        save.KeepPending(data);
        save.Land(Fish("eel"), DateTime.Today);
        (save.scale, save.sound, save.biteMuted, save.musicMuted, save.overFullscreen, save.windowLeft) = (3, 1, true, true, true, 77);
        save.Reset(data);
        var want = SaveData.New(data);
        (want.scale, want.sound, want.biteMuted, want.musicMuted, want.overFullscreen, want.windowLeft) = (3, 1, true, true, true, 77);
        Assert.AreEqual(JsonUtility.ToJson(want), JsonUtility.ToJson(save));
        Assert.IsFalse(save.HasPending);
    }

    [Test]
    public void 월드가_갈수록_물고기가_달라지고_체력이_높아진다()
    {
        var all = data.worlds.SelectMany(w => w.fish).ToArray();
        Assert.AreEqual(all.Length, all.Select(f => f.id).Distinct().Count(), "겹치는 id");
        for (int i = 1; i < data.worlds.Length; i++)
            foreach (var (a, b) in data.worlds[i - 1].fish.GroupBy(f => f.grade).Join(data.worlds[i].fish.GroupBy(f => f.grade), g => g.Key, g => g.Key, (a, b) => (a, b)))
                Assert.Greater(b.Min(f => f.hp), a.Max(f => f.hp), $"{data.worlds[i].title} {a.Key}");
    }
}

/// 인스펙터의 칸을 비워 두면 재생 중에야 드러나므로 미리 찾는다.
public class WindowTests
{
    [TestCase(0, "0")]
    [TestCase(999, "999")]
    [TestCase(1000, "1K")]
    [TestCase(1599, "1.5K")]
    [TestCase(117357, "117.3K")]
    [TestCase(999999, "999.9K")]
    [TestCase(1000000, "1M")]
    [TestCase(int.MaxValue, "2147.4M")]
    public void 코인은_단위로_줄여_쓰고_버림한다(int coins, string want) => Assert.AreEqual(want, Ui.Coins(coins));

    static readonly Rect Other = new(100, 100, 200, 150);

    [TestCase(304, 120, 300, 120, TestName = "오른쪽에 나란히")]
    [TestCase(47, 104, 50, 100, TestName = "왼쪽에 붙고 아래 끝을 맞춤")]
    [TestCase(103, 246, 100, 250, TestName = "위에 붙고 왼쪽 끝을 맞춤")]
    [TestCase(310, 120, 310, 120, TestName = "멀면 그대로")]
    [TestCase(302, 400, 302, 400, TestName = "세로로 떨어져 있으면 그대로")]
    public void 창은_가까운_테두리에_달라붙는다(float x, float y, float wantX, float wantY) =>
        Assert.AreEqual(new Vector2(wantX, wantY), Window.Snap(new Rect(x, y, 50, 40), new[] { Other }, 6));
}

public class SlotTests
{
    [Test]
    public void 모든_그림은_아틀라스_하나에만_들어간다()
    {
        T[] All<T>(string type) where T : UnityEngine.Object => AssetDatabase.FindAssets("t:" + type, new[] { "Assets/Art" })
            .Select(g => AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(g))).ToArray();
        var atlases = All<UnityEngine.U2D.SpriteAtlas>("SpriteAtlas");
        foreach (var s in All<Sprite>("Sprite")) Assert.AreEqual(1, atlases.Count(a => a.CanBindTo(s)), s.name);
    }

    [Test]
    public void 효과음을_빼고_그림과_부품_칸이_비어_있지_않다()
    {
        var data = AssetDatabase.LoadAssetAtPath<GameData>("Assets/Data/GameData.asset");
        foreach (var w in data.worlds)
        {
            Assert.IsTrue(w.ground && w.waterBack && w.waterFront && w.mapIcon && w.mapOutline, w.title);
            foreach (var s in w.surface.Concat(w.weeds).Concat(w.reeds)) Assert.IsTrue(s, w.title);
            foreach (var f in w.fish) Assert.IsTrue(f.sprite && f.big, f.name);
        }
        foreach (var u in data.upgrades) Assert.IsTrue(u.icon, u.name);
        foreach (var w in data.worlds)
        {
            Assert.AreNotEqual(Mood.없음, w.mood, w.title);
            Assert.IsTrue(w.moodCount > 0 && w.moodSprites.Length > 0 && w.moodSprites.All(x => x), w.title);
        }
        foreach (var m in data.medals) Assert.IsTrue(m.frame, m.name);
        foreach (var r in data.rods) Assert.IsTrue(r.sprite && r.pulled && r.icon, r.name);

        var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenPreviewScene("Assets/Scenes/SampleScene.unity");
        try
        {
            foreach (var part in scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<MonoBehaviour>(true)))
            {
                Assert.IsNotNull(part, "스크립트를 찾을 수 없는 컴포넌트");
                if (part is not (IGameView or Game or Window or SelectEffect or MapNode or SideScroll or Flipbook)) continue;
                var p = new SerializedObject(part).GetIterator();
                while (p.NextVisible(true))
                    if (p.propertyType == SerializedPropertyType.ObjectReference && p.type != "PPtr<$AudioClip>")
                        Assert.IsTrue(p.objectReferenceValue, $"{part.name}의 {p.displayName}");
            }
            // 조명을 받는 그림에는 모두 노멀맵이 붙어 있어야 한다
            foreach (var s in scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<SpriteRenderer>(true)))
                if (s.sharedMaterial.shader.name.Contains("Sprite-Lit"))
                    Assert.AreEqual(1, s.sprite.GetSecondaryTextureCount(), s.sprite.name + "의 노멀맵");
        }
        finally { UnityEditor.SceneManagement.EditorSceneManager.ClosePreviewScene(scene); }
    }
}
