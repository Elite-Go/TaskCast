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

public enum UpgradeKind { 피해, 바늘속도, 판정구간, 양동이, 판매가, 의뢰 }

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

    [Tooltip("월드를 해금할 때마다 오를 수 있는 마지막 단계. 첫 칸은 첫 월드. 비우면 처음부터 끝까지 오른다")] public int[] worldMax = { };

    public int Max => values.Length - 1;
    /// 가장 멀리 해금한 월드에서 오를 수 있는 단계.
    public int Cap(int unlocked) => worldMax.Length == 0 ? Max : Mathf.Min(Max, worldMax[Mathf.Min(unlocked, worldMax.Length - 1)]);

    public string Describe(int level) =>
        prefix + values[level].ToString(format) + (level < Max ? "→" + values[level + 1].ToString(format) : "") + suffix;
}

/// 도감의 테두리. 같은 물고기를 count번 낚으면 씌워진다.
[Serializable]
public class MedalDef
{
    public string name;
    public int count;
    public Sprite frame;
}

/// 게임 전체의 목록과 수치. 물고기는 월드마다 WorldData에 있다.
[CreateAssetMenu(menuName = "Task&Cast/Game Data")]
public class GameData : ScriptableObject
{
    [Tooltip("해금 순서대로. 저장 파일이 순서로 기억하므로 새 월드는 끝에 넣는다")] public WorldData[] worlds;
    [Tooltip("일반, 고급, 희귀, 에픽, 전설 순서")] public Color[] gradeColor;

    [Header("입질: 던진 뒤 물 때까지 기다리는 시간(초)")]
    [Tooltip("가장 짧을 때. 줄이면 자주 물고, 그만큼 돈도 빨리 모인다")] public float waitMin = 45;
    [Tooltip("가장 길 때")] public float waitMax = 90;
    [Tooltip("문 뒤 누를 수 있는 시간. 지나면 낚시꾼이 혼자 당긴다")] public float biteTime = 20;

    [Header("싸움: 맞힐 때마다 늘어나는 시간(초)")]
    public float goodTime = 0.6f;
    public float perfectTime = 1;

    [Header("품질: 낚을 때 정해지는 확률")]
    [Tooltip("모두 완벽으로 맞혔을 때 최상이 나올 확률. 완벽이 절반이면 이 확률도 절반이다")] [Range(0, 1)] public float bestChance = 0.35f;
    [Tooltip("우수가 나올 확률. 나머지는 보통이다")] [Range(0, 1)] public float goodChance = 0.45f;

    [Header("저절로 낚기: 입질에 손대지 않았을 때")]
    [Tooltip("낚을 확률은 (이 값 x 챔질의 피해 / 물고기 체력)")] public float autoPower = 8;
    [Tooltip("아무리 강해도 낚을 확률은 이보다 높지 않다. 0.8이면 다섯 번에 한 번은 놓친다")] [Range(0, 1)] public float autoBest = 0.8f;
    [Tooltip("저절로 낚은 물고기의 판매가. 0.85면 직접 낚은 것의 85%")] [Range(0, 1)] public float autoPrice = 0.85f;
    [Tooltip("양동이가 가득 차 저절로 팔 때 받는 값. 0.5면 판매가의 절반")] [Range(0, 1)] public float autoSell = 0.5f;

    [Header("의뢰")]
    [Tooltip("보상은 기본 판매가의 몇 배인지. 최상 품질의 판매가(2.2배)보다 커야 납품할 이유가 있다")] public float orderReward = 2.5f;
    [Tooltip("크기 조건이 붙은 의뢰의 보상 배수")] public float bigOrderReward = 3.5f;
    [Tooltip("납품한 뒤 다음 의뢰가 올 때까지(초)")] public int orderWait = 60;
    [Tooltip("의뢰를 바꾼 뒤 다시 바꿀 수 있을 때까지(초)")] public int orderSwapWait = 300;

    [Header("도감")]
    [Tooltip("적은 횟수부터 순서대로. 닿은 것 중 마지막 테두리가 보인다")] public MedalDef[] medals;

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

    public WorldData WorldOf(FishDef fish) => Array.Find(worlds, w => Array.IndexOf(w.fish, fish) >= 0);
    public ItemDef Rod(string id) => Array.Find(rods, r => r.id == id);
    public UpgradeDef Upgrade(UpgradeKind kind) => Array.Find(upgrades, u => u.kind == kind);
    /// 이만큼 낚았을 때의 도감 테두리. 아직 없으면 null.
    public MedalDef Medal(int count) => Array.FindLast(medals, m => count >= m.count);
    /// 지금 단계의 값.
    public float Value(UpgradeKind kind, SaveData save) => Upgrade(kind).values[save.Level(kind)];
}
