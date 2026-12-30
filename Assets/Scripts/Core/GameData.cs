using System;
using UnityEngine;

[Serializable]
public class ItemDef
{
    [Tooltip("화면에 나오는 이름")] public string name;
    [Tooltip("저장 파일에 쓰는 이름. 바꾸면 이미 산 기록이 사라진다")] public string id;
    public int price;
    [Tooltip("기다릴 때의 그림")] public Sprite sprite;
    [Tooltip("물고기를 당길 때의 그림")] public Sprite pulled;
    [Tooltip("상점에 나오는 그림")] public Sprite icon;
}

public enum UpgradeKind { 피해, 바늘속도, 판정구간, 양동이 }

[Serializable]
public class UpgradeDef
{
    [Tooltip("상점에 나오는 이름")] public string name;
    [Tooltip("무엇을 바꾸는 강화인지. 종류마다 하나씩만 둔다")] public UpgradeKind kind;
    public Sprite icon;
    [Tooltip("상점 설명. 앞말, 숫자 모양(0 또는 0%), 뒷말")] public string prefix;
    public string format = "0", suffix;
    [Tooltip("단계별 값. 첫 칸은 처음부터 가진 값이다")] public float[] values;
    [Tooltip("그 단계로 올리는 값. 첫 칸은 쓰지 않는다")] public int[] costs;

    public int Max => values.Length - 1;

    public string Describe(int level) =>
        prefix + values[level].ToString(format) + (level < Max ? "→" + values[level + 1].ToString(format) : "") + suffix;
}

/// 게임 전체의 목록과 수치. 물고기는 월드마다 WorldData에 있다.
[CreateAssetMenu(menuName = "Task&Cast/Game Data")]
public class GameData : ScriptableObject
{
    [Tooltip("해금 순서대로. 저장 파일이 순서로 기억하므로 새 월드는 끝에 넣는다")] public WorldData[] worlds;
    [Tooltip("일반, 고급, 희귀, 에픽, 전설 순서")] public Color[] gradeColor;

    [Header("싸움: 맞힐 때마다 늘어나는 시간(초)")]
    public float goodTime = 0.6f;
    public float perfectTime = 1;

    [Header("품질: 낚을 때 정해지는 확률")]
    [Tooltip("모두 완벽으로 맞혔을 때 최상이 나올 확률. 완벽이 절반이면 이 확률도 절반이다")] [Range(0, 1)] public float bestChance = 0.35f;
    [Tooltip("우수가 나올 확률. 나머지는 보통이다")] [Range(0, 1)] public float goodChance = 0.45f;

    [Header("상점")]
    public UpgradeDef[] upgrades;
    public ItemDef[] rods;

    /// 모든 월드에서 찾는다. 양동이와 도감에는 다른 월드의 물고기도 있다.
    public FishDef Fish(string id)
    {
        foreach (var w in worlds)
            foreach (var f in w.fish)
                if (f.id == id) return f;
        return null;
    }

    public ItemDef Rod(string id) => Array.Find(rods, r => r.id == id);
    public UpgradeDef Upgrade(UpgradeKind kind) => Array.Find(upgrades, u => u.kind == kind);
    /// 지금 단계의 값.
    public float Value(UpgradeKind kind, SaveData save) => Upgrade(kind).values[save.Level(kind)];
}
