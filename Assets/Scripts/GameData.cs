using System;
using UnityEngine;

public enum Grade { 일반, 고급, 희귀, 에픽, 전설 }

[Serializable]
public class FishDef
{
    public string id, name;
    public Grade grade;
    public int hp;
    [Tooltip("초")] public float limit;
    [Tooltip("도/초")] public float speed;
    [Tooltip("도")] public float zone;
    public int price;
    public float weight, minCm, maxCm;
}

[Serializable]
public class ItemDef
{
    public string id, name;
    public int price;
}

/// 밸런스 수치의 유일한 원본. 비용 배열의 n번째 값은 n단계로 올리는 값이다.
[CreateAssetMenu]
public class GameData : ScriptableObject
{
    public FishDef[] fish;
    public int[] damage, damageCost;
    public float[] reel;
    public int[] reelCost;
    /// 판정 구간의 너비 배율.
    public float[] sight;
    public int[] sightCost;
    public int[] tankSize, tankSizeCost, tankCost;
    public ItemDef[] rods, props;

    public FishDef Fish(string id) => Array.Find(fish, f => f.id == id);

    public FishDef Roll(float r)
    {
        float total = 0;
        foreach (var f in fish) total += f.weight;
        r *= total;
        foreach (var f in fish)
            if ((r -= f.weight) < 0) return f;
        return fish[^1];
    }
}
