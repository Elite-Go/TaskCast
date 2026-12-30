using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class Catch
{
    public string fish;
    public float cm;
    public int quality;
}

[Serializable]
public class DexEntry
{
    public string fish, first;
    public float maxCm;
    public int count;
}

[Serializable]
public class SaveData
{
    static readonly int[] QualityPercent = { 100, 140, 220 };
    public static readonly string[] QualityName = { "보통", "우수", "최상" };

    public int version;
    public int coins;
    /// 강화 단계. Level로 읽고 쓴다.
    public int damage, reel, sight, bucket;
    /// 지금 있는 월드와, 가장 멀리 해금한 월드 (GameData의 순서).
    public int world, unlocked;
    public string rod;
    public List<string> rods = new();
    public List<Catch> kept = new();
    public List<DexEntry> dex = new();
    /// 판매/보관을 고르기 전에 꺼도 잃지 않도록 저장한다.
    public Catch pending = new();
    /// 화면 크기(1 작게, 2 보통, 3 크게). 0이면 화면에 맞춰 고른다.
    public int scale;
    /// 소리 크기 0(끔)~3. 이 값이 없던 저장 파일은 기본값으로 열린다.
    public int volume = 2;
    /// 낚시터의 자리. 처음에는 오른쪽 끝.
    public int windowLeft = 1_000_000;

    public bool HasPending => !string.IsNullOrEmpty(pending?.fish);

    public static SaveData New(GameData d)
    {
        var s = new SaveData { version = 1 };
        s.Repair(d);
        return s;
    }

    /// 화면 크기, 소리, 자리만 남기고 처음으로 되돌린다. 같은 객체를 쓰므로 들고 있던 쪽은 그대로 쓰면 된다.
    public void Reset(GameData d)
    {
        var fresh = New(d);
        (fresh.scale, fresh.volume, fresh.windowLeft) = (scale, volume, windowLeft);
        JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(fresh), this);
    }

    public static int Price(GameData d, Catch c) => (d.Fish(c.fish).price * QualityPercent[c.quality] + 50) / 100;

    // ---- 상점. 살 수 없으면 아무것도 바꾸지 않고 false.

    public ref int Level(UpgradeKind kind)
    {
        switch (kind)
        {
            case UpgradeKind.피해: return ref damage;
            case UpgradeKind.바늘속도: return ref reel;
            case UpgradeKind.판정구간: return ref sight;
            case UpgradeKind.양동이: return ref bucket;
            default: throw new ArgumentOutOfRangeException(nameof(kind));
        }
    }

    public bool Upgrade(UpgradeDef u)
    {
        ref int level = ref Level(u.kind);
        if (level >= u.Max || !Pay(u.costs[level + 1])) return false;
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

    public void SellKept(GameData d, Catch c)
    {
        if (kept.Remove(c)) coins += Price(d, c);
    }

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
        volume = Mathf.Clamp(volume, 0, 3);
        unlocked = Mathf.Clamp(unlocked, 0, d.worlds.Length - 1);
        world = Mathf.Clamp(world, 0, unlocked);
        foreach (var u in d.upgrades) Level(u.kind) = Mathf.Clamp(Level(u.kind), 0, u.Max);
        rods.RemoveAll(id => !Array.Exists(d.rods, r => r.id == id));
        if (!rods.Contains(d.rods[0].id)) rods.Insert(0, d.rods[0].id);
        if (!rods.Contains(rod)) rod = d.rods[0].id;
        dex.RemoveAll(e => d.Fish(e.fish) == null);
        kept.RemoveAll(c => d.Fish(c.fish) == null);
        foreach (var c in kept) c.quality = Mathf.Clamp(c.quality, 0, 2);
        // 수조가 있던 때의 저장 파일은 물고기가 더 많을 수 있다. 모두 담기는 단계까지 양동이를 넓혀 준다.
        while (bucket < d.Upgrade(UpgradeKind.양동이).Max && kept.Count > Room(d)) bucket++;
        if (HasPending && d.Fish(pending.fish) == null) pending = new Catch();
        if (HasPending) pending.quality = Mathf.Clamp(pending.quality, 0, 2);
    }
}
