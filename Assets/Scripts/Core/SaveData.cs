using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

[Serializable]
public class Catch
{
    public string fish;
    public float cm;
    public int quality;
    /// 저절로 낚은 것은 조금 싸다.
    public bool auto;
}

[Serializable]
public class DexEntry
{
    public string fish, first;
    public float maxCm;
    public int count;
    /// count 중 저절로 낚은 수.
    public int auto;

    public int ByHand => count - auto;
}

/// 의뢰. 조건에 맞는 물고기를 양동이에서 납품하면 보상을 받는다.
[Serializable]
public class Order
{
    public string fish;
    public int count;
    /// 이보다 커야 한다. 0이면 크기를 따지지 않는다.
    public float minCm;
    /// 판매가 강화를 곱하기 전의 보상. 받는 값은 SaveData.Reward로 구한다.
    public int reward;
    /// 납품을 마쳐 다음 의뢰가 오는 시각. 0이면 아직 진행 중이다. 시각은 게임을 꺼도 흐르는 UTC 초.
    public long nextAt;
    /// 다시 바꿀 수 있는 시각.
    public long swapAt;

    public bool Done => nextAt > 0;
    public bool Accepts(Catch c) => !Done && c.fish == fish && c.cm >= minCm;
}

[Serializable]
public class SaveData
{
    static readonly int[] QualityPercent = { 100, 140, 220 };
    public static readonly string[] QualityName = { "보통", "우수", "최상" };

    public int version;
    public int coins;
    /// 강화 단계. Level로 읽고 쓴다.
    public int damage, reel, sight, bucket, sale, board;
    /// 입질 시간 강화의 단계. -1이면 아직 정하지 않아 bait에서 옮긴다.
    public int fightTime = -1;
    /// 입질 시간이 1초씩 세 단계였던 때의 값. 옛 저장 파일을 읽을 때만 쓴다.
    public int bait;
    /// 지금 있는 월드와, 가장 멀리 해금한 월드 (GameData의 순서).
    public int world, unlocked;
    public string rod;
    public List<string> rods = new();
    public List<Catch> kept = new();
    public List<DexEntry> dex = new();
    public List<Order> orders = new();
    /// 판매/보관을 고르기 전에 꺼도 잃지 않도록 저장한다.
    public Catch pending = new();
    /// 화면 크기(1 작게, 2 보통, 3 크게). 0이면 화면에 맞춰 고른다.
    public int scale;
    /// 소리 크기 0(끔)~100. -1이면 아직 정하지 않아 volume에서 옮긴다.
    public int sound = -1;
    /// 소리를 네 단계로 고르던 때의 값 0~3. 옛 저장 파일을 읽을 때만 쓴다.
    public int volume = 2;
    /// 입질 소리만 끈다.
    public bool biteMuted;
    /// 배경음만 끈다.
    public bool musicMuted;
    /// 전체 화면 영상 위에도 보인다.
    public bool overFullscreen;
    /// 읽은 가이드 항목. 항목의 순서대로 한 비트씩 쓴다.
    public int guideRead;
    /// 낚시터의 자리. 처음에는 오른쪽 끝.
    public int windowLeft = 1_000_000;

    public bool HasPending => !string.IsNullOrEmpty(pending?.fish);

    public static SaveData New(GameData d)
    {
        var s = new SaveData { version = 1 };
        s.Repair(d);
        return s;
    }

    /// 화면 크기, 소리, 자리 설정만 남기고 처음으로 되돌린다. 같은 객체를 쓰므로 들고 있던 쪽은 그대로 쓰면 된다.
    public void Reset(GameData d)
    {
        var fresh = New(d);
        (fresh.scale, fresh.sound, fresh.biteMuted, fresh.musicMuted, fresh.overFullscreen, fresh.windowLeft) = (scale, sound, biteMuted, musicMuted, overFullscreen, windowLeft);
        JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(fresh), this);
    }

    public int Price(GameData d, Catch c) => Markup(d, Mathf.RoundToInt(d.Fish(c.fish).price * QualityPercent[c.quality] * (c.auto ? d.autoPrice : 1)));
    public int Reward(GameData d, Order o) => Markup(d, o.reward * 100);
    /// 판매가 강화를 곱한다. percent는 100배 한 값.
    int Markup(GameData d, int percent) => (int)(percent * (double)d.Value(UpgradeKind.판매가, this) / 100 + 0.5);

    // ---- 상점. 살 수 없으면 아무것도 바꾸지 않고 false.

    public ref int Level(UpgradeKind kind)
    {
        switch (kind)
        {
            case UpgradeKind.피해: return ref damage;
            case UpgradeKind.바늘속도: return ref reel;
            case UpgradeKind.판정구간: return ref sight;
            case UpgradeKind.양동이: return ref bucket;
            case UpgradeKind.판매가: return ref sale;
            case UpgradeKind.의뢰: return ref board;
            case UpgradeKind.입질시간: return ref fightTime;
            default: throw new ArgumentOutOfRangeException(nameof(kind));
        }
    }

    public bool Upgrade(UpgradeDef u)
    {
        ref int level = ref Level(u.kind);
        if (level >= u.Cap(unlocked) || !Pay(u.costs[level + 1])) return false;
        level++;
        return true;
    }

    public bool UnlockWorld(GameData d)
    {
        if (unlocked + 1 >= d.worlds.Length || !Pay(d.worlds[unlocked + 1].price)) return false;
        unlocked++;
        return true;
    }

    public bool BuyRod(ItemDef item)
    {
        if (rods.Contains(item.id) || !Pay(item.price)) return false;
        rods.Add(item.id);
        rod = item.id;
        return true;
    }

    bool Pay(int price)
    {
        if (coins < price) return false;
        coins -= price;
        return true;
    }

    // ---- 물고기

    public bool HasRoom(GameData d) => kept.Count < Room(d);
    public int Room(GameData d) => (int)d.Value(UpgradeKind.양동이, this);

    /// 도감의 기록. 아직 못 잡았으면 null.
    public DexEntry Record(FishDef f) => dex.Find(e => e.fish == f.id);

    /// 낚은 순간: 도감에 적고 선택을 기다린다.
    public void Land(Catch c, DateTime today)
    {
        pending = c;
        var e = dex.Find(x => x.fish == c.fish);
        if (e == null) dex.Add(e = new DexEntry { fish = c.fish, first = today.ToString("yy.MM.dd") });
        e.count++;
        if (c.auto) e.auto++;
        e.maxCm = Mathf.Max(e.maxCm, c.cm);
    }

    public void SellPending(GameData d)
    {
        coins += Price(d, pending);
        pending = new Catch();
    }

    public bool KeepPending(GameData d)
    {
        if (!HasRoom(d)) return false;
        kept.Add(pending);
        pending = new Catch();
        return true;
    }

    /// 저절로 낚은 물고기를 담는다. 가득 찼으면 싸게 판다.
    public void Stow(GameData d)
    {
        // 의뢰에 필요한 물고기면, 의뢰에 쓰지 않는 보통 품질 중 가장 싼 것을 대신 팔아 자리를 만든다
        if (!HasRoom(d) && Wanted(pending))
        {
            var spare = kept.Where(c => c.quality == 0 && orders.TrueForAll(o => !o.Accepts(c) || Held(o) > o.count)).OrderBy(c => Price(d, c)).FirstOrDefault();
            if (spare != null && kept.Remove(spare)) coins += AutoPrice(d, spare);
        }
        if (KeepPending(d)) return;
        coins += AutoPrice(d, pending);
        pending = new Catch();
    }

    int AutoPrice(GameData d, Catch c) => Mathf.RoundToInt(Price(d, c) * d.autoSell);

    public void SellKept(GameData d, Catch c)
    {
        if (kept.Remove(c)) coins += Price(d, c);
    }

    // ---- 의뢰

    public int Held(Order o) => kept.Count(o.Accepts);

    /// 이 물고기를 보관하면 아직 덜 모은 의뢰에 쓸 수 있는가.
    public bool Wanted(Catch c) => orders.Exists(o => o.Accepts(c) && Held(o) < o.count);

    /// 조건에 맞는 물고기 중 싼 것부터 내고 보상을 받는다.
    public bool Deliver(GameData d, Order o, long now)
    {
        if (o.Done || Held(o) < o.count) return false;
        foreach (var c in kept.Where(o.Accepts).OrderBy(c => Price(d, c)).Take(o.count).ToList()) kept.Remove(c);
        coins += Reward(d, o);
        o.nextAt = now + d.orderWait;
        return true;
    }

    public bool SwapOrder(GameData d, Order o, Func<float> random, long now)
    {
        if (o.Done || now < o.swapAt) return false;
        var next = NewOrder(d, random);
        next.swapAt = now + d.orderSwapWait;
        orders[orders.IndexOf(o)] = next;
        return true;
    }

    /// 의뢰 칸의 수를 강화 단계에 맞추고, 기다림이 끝난 칸에 새 의뢰를 건다. 바뀐 것이 있으면 true.
    public bool FillOrders(GameData d, Func<float> random, long now)
    {
        int slots = (int)d.Value(UpgradeKind.의뢰, this);
        bool changed = orders.Count != slots;
        if (orders.Count > slots) orders.RemoveRange(slots, orders.Count - slots);
        while (orders.Count < slots) orders.Add(NewOrder(d, random));
        for (int i = 0; i < slots; i++)
        {
            var o = orders[i];
            // PC 시계를 뒤로 돌려도 정해진 시간보다 오래 기다리지 않는다
            o.swapAt = Math.Min(o.swapAt, now + d.orderSwapWait);
            o.nextAt = Math.Min(o.nextAt, now + d.orderWait);
            if (!o.Done || now < o.nextAt) continue;
            orders[i] = NewOrder(d, random);
            orders[i].swapAt = o.swapAt;
            changed = true;
        }
        return changed;
    }

    /// 지금 월드에서 잡을 수 있는 물고기만 부탁한다: 일반이거나, 잡아 본 희귀까지. 이미 걸린 물고기는 뺀다.
    Order NewOrder(GameData d, Func<float> random)
    {
        List<FishDef> pool = null;
        for (int w = world; w >= 0 && pool is not { Count: > 0 }; w--)
            pool = d.worlds[w].fish.Where(f => (f.grade == Grade.일반 || f.grade <= Grade.희귀 && Record(f) != null) && !orders.Exists(o => o.fish == f.id)).ToList();
        // 칸이 많고 잡아 본 물고기가 적으면 모두 걸려 있을 수 있다. 그때는 겹쳐도 된다
        if (pool.Count == 0) pool = d.worlds[0].fish.Where(f => f.grade == Grade.일반).ToList();
        var fish = WorldData.Roll(pool, random());
        // 일반 2~4마리, 고급 1~3마리, 희귀 1~2마리
        int least = fish.grade == Grade.일반 ? 2 : 1, most = 4 - (int)fish.grade;
        int count = Mathf.Min(most, least + (int)((most - least + 1) * random()));
        bool big = random() < 0.5f;
        return new Order
        {
            fish = fish.id,
            count = count,
            minCm = big ? Mathf.Round(Mathf.Lerp(fish.minCm, fish.maxCm, 0.4f)) : 0,
            reward = BaseReward(d, fish, count, big),
        };
    }

    static int BaseReward(GameData d, FishDef fish, int count, bool big) =>
        Mathf.RoundToInt(fish.price * count * (big ? d.bigOrderReward : d.orderReward));

    // ---- 파일

    public static SaveData Load(string path, GameData d)
    {
        foreach (var p in new[] { path, path + ".bak" })
        {
            if (!File.Exists(p)) continue;
            SaveData s = null;
            try { s = JsonUtility.FromJson<SaveData>(File.ReadAllText(p)); }
            catch (ArgumentException e) { Debug.LogWarning($"저장 파일을 읽지 못함: {p} ({e.Message})"); }
            if (s != null && s.version == 1)
            {
                s.Repair(d);
                return s;
            }
            // 다음 저장이 덮어쓰기 전에 손상된 원본을 남긴다.
            File.Copy(p, p + ".corrupt", true);
        }
        return New(d);
    }

    public void Write(string path)
    {
        string temp = path + ".tmp";
        File.WriteAllText(temp, JsonUtility.ToJson(this, true));
        if (File.Exists(path)) File.Replace(temp, path, path + ".bak");
        else File.Move(temp, path);
    }

    /// 손으로 고쳤거나 데이터가 바뀐 저장 파일도 범위 안의 값으로 맞춘다.
    void Repair(GameData d)
    {
        coins = Mathf.Max(0, coins);
        scale = Mathf.Clamp(scale, 0, 3);
        if (sound < 0) sound = new[] { 0, 25, 55, 100 }[Mathf.Clamp(volume, 0, 3)];
        sound = Mathf.Min(sound, 100);
        unlocked = Mathf.Clamp(unlocked, 0, d.worlds.Length - 1);
        world = Mathf.Clamp(world, 0, unlocked);
        if (fightTime < 0) fightTime = bait * 2;
        foreach (var u in d.upgrades) Level(u.kind) = Mathf.Clamp(Level(u.kind), 0, u.Max);
        rods.RemoveAll(id => !Array.Exists(d.rods, r => r.id == id));
        if (!rods.Contains(d.rods[0].id)) rods.Insert(0, d.rods[0].id);
        if (!rods.Contains(rod)) rod = d.rods[0].id;
        dex.RemoveAll(e => d.Fish(e.fish) == null);
        kept.RemoveAll(c => d.Fish(c.fish) == null);
        orders.RemoveAll(o => d.Fish(o.fish) == null || o.count <= 0);
        // 물고기 값이 바뀐 뒤에도 걸려 있던 의뢰가 파는 것보다 손해가 되지 않게 한다
        foreach (var o in orders) o.reward = BaseReward(d, d.Fish(o.fish), o.count, o.minCm > 0);
        foreach (var c in kept) c.quality = Mathf.Clamp(c.quality, 0, 2);
        // 수조가 있던 때의 저장 파일은 물고기가 더 많을 수 있다. 모두 담기는 단계까지 양동이를 넓혀 준다.
        while (bucket < d.Upgrade(UpgradeKind.양동이).Max && kept.Count > Room(d)) bucket++;
        if (HasPending && d.Fish(pending.fish) == null) pending = new Catch();
        if (HasPending) pending.quality = Mathf.Clamp(pending.quality, 0, 2);
    }
}
