using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class Catch
{
    public string fish;
    public float cm;
    public int quality, tank;
    public bool shown;
}

[Serializable]
public class DexEntry
{
    public string fish, first;
    public float maxCm;
    public int count;
}

[Serializable]
public class PlacedProp
{
    public string id;
    public int tank, x, y;
}

[Serializable]
public class SaveData
{
    public const int MaxShown = 3;
    static readonly int[] QualityPercent = { 100, 125, 160 };
    public static readonly string[] QualityName = { "보통", "우수", "최상" };

    public int version;
    public int coins, damage, reel;
    public string rod;
    public List<string> rods = new(), props = new();
    /// 수조마다 크기 단계.
    public List<int> tanks = new();
    public List<PlacedProp> placed = new();
    public List<Catch> kept = new();
    public List<DexEntry> dex = new();
    /// 판매/보관을 고르기 전에 꺼도 잃지 않도록 저장한다.
    public Catch pending = new();
    public bool folded;
    /// 화면 배율. 0이면 화면에 맞춰 고른다.
    public int scale;
    /// 소리 크기 0(끔)~3. 이 값이 없던 저장 파일은 기본값으로 열린다.
    public int volume = 2;
    public int windowLeft = 1_000_000; // 처음에는 오른쪽 끝

    public bool HasPending => !string.IsNullOrEmpty(pending?.fish);

    public static SaveData New(GameData d)
    {
        var s = new SaveData { version = 1 };
        s.Repair(d);
        return s;
    }

    public static int Price(GameData d, Catch c) => (d.Fish(c.fish).price * QualityPercent[c.quality] + 50) / 100;

    // ---- 상점. 살 수 없으면 아무것도 바꾸지 않고 false.

    public bool UpgradeDamage(GameData d) => damage + 1 < d.damage.Length && Pay(d.damageCost[damage + 1]) && ++damage > 0;
    public bool UpgradeReel(GameData d) => reel + 1 < d.reel.Length && Pay(d.reelCost[reel + 1]) && ++reel > 0;
    public bool UpgradeTank(GameData d, int i) => tanks[i] + 1 < d.tankSize.Length && Pay(d.tankSizeCost[tanks[i] + 1]) && ++tanks[i] > 0;

    public bool BuyTank(GameData d)
    {
        if (tanks.Count >= d.tankCost.Length || !Pay(d.tankCost[tanks.Count])) return false;
        tanks.Add(0);
        return true;
    }

    public bool BuyRod(ItemDef item)
    {
        if (rods.Contains(item.id) || !Pay(item.price)) return false;
        rods.Add(item.id);
        rod = item.id;
        return true;
    }

    public bool BuyProp(ItemDef item)
    {
        if (props.Contains(item.id) || !Pay(item.price)) return false;
        props.Add(item.id);
        return true;
    }

    bool Pay(int price)
    {
        if (coins < price) return false;
        coins -= price;
        return true;
    }

    // ---- 물고기

    public int CountIn(int tank) => kept.FindAll(c => c.tank == tank).Count;

    /// 자리가 있는 첫 수조. 모두 찼으면 -1.
    public int FreeTank(GameData d)
    {
        for (int i = 0; i < tanks.Count; i++)
            if (CountIn(i) < d.tankSize[tanks[i]]) return i;
        return -1;
    }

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
        int tank = FreeTank(d);
        if (tank < 0) return false;
        pending.tank = tank;
        pending.shown = ShownCount < MaxShown;
        kept.Add(pending);
        pending = new Catch();
        return true;
    }

    public void SellKept(GameData d, Catch c)
    {
        if (kept.Remove(c)) coins += Price(d, c);
    }

    public int ShownCount => kept.FindAll(c => c.shown).Count;

    public bool ToggleShown(Catch c)
    {
        if (!c.shown && ShownCount >= MaxShown) return false;
        c.shown = !c.shown;
        return true;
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
        damage = Mathf.Clamp(damage, 0, d.damage.Length - 1);
        reel = Mathf.Clamp(reel, 0, d.reel.Length - 1);
        rods.RemoveAll(id => !Array.Exists(d.rods, r => r.id == id));
        if (!rods.Contains(d.rods[0].id)) rods.Insert(0, d.rods[0].id);
        if (!rods.Contains(rod)) rod = d.rods[0].id;
        props.RemoveAll(id => !Array.Exists(d.props, p => p.id == id));
        if (tanks.Count == 0) tanks.Add(0);
        for (int i = 0; i < tanks.Count; i++) tanks[i] = Mathf.Clamp(tanks[i], 0, d.tankSize.Length - 1);
        placed.RemoveAll(p => !props.Contains(p.id) || p.tank < 0 || p.tank >= tanks.Count);
        dex.RemoveAll(e => d.Fish(e.fish) == null);
        kept.RemoveAll(c => d.Fish(c.fish) == null);
        foreach (var c in kept)
        {
            c.tank = Mathf.Clamp(c.tank, 0, tanks.Count - 1);
            c.quality = Mathf.Clamp(c.quality, 0, 2);
        }
        if (HasPending && d.Fish(pending.fish) == null) pending = new Catch();
        if (HasPending) pending.quality = Mathf.Clamp(pending.quality, 0, 2);
    }
}
