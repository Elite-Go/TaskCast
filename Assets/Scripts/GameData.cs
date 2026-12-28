using System;
using UnityEngine;

public enum Grade { 일반, 고급, 희귀, 에픽, 전설 }

[Serializable]
public class FishDef
{
    [Tooltip("화면에 나오는 이름")] public string name;
    [Tooltip("저장 파일에 쓰는 이름. 바꾸면 이미 잡은 기록이 사라진다")] public string id;
    [Tooltip("연못, 수조, 도감에 쓰는 작은 그림. 물결에 밀릴 자리로 위아래 1픽셀을 비워 둔다")] public Sprite sprite;
    [Tooltip("낚았을 때 카드에 나오는 큰 그림")] public Sprite big;
    public Grade grade;
    [Tooltip("체력")] public int hp;
    [Tooltip("제한 시간(초)")] public float limit;
    [Tooltip("바늘 속도(도/초)")] public float speed;
    [Tooltip("판정 구간(도)")] public float zone;
    [Tooltip("기본 판매가")] public int price;
    [Tooltip("등장 가중치. 클수록 자주 나온다")] public float weight;
    [Tooltip("크기 범위(cm)")] public float minCm, maxCm;
}

[Serializable]
public class ItemDef
{
    [Tooltip("화면에 나오는 이름")] public string name;
    [Tooltip("저장 파일에 쓰는 이름. 바꾸면 이미 산 기록이 사라진다")] public string id;
    public int price;
    [Tooltip("낚싯대는 기다릴 때, 소품은 수조에 놓았을 때의 그림")] public Sprite sprite;
    [Tooltip("낚싯대만: 물고기를 당길 때의 그림")] public Sprite pulled;
    [Tooltip("상점에 나오는 그림")] public Sprite icon;
}

/// 밸런스 수치와 상품 그림의 유일한 원본. 비용 배열의 n번째 값은 n단계로 올리는 값이다.
[CreateAssetMenu]
public class GameData : ScriptableObject
{
    [Header("물고기")]
    public FishDef[] fish;
    [Tooltip("일반, 고급, 희귀, 에픽, 전설 순서")] public Color[] gradeColor;

    [Header("싸움: 맞힐 때마다 늘어나는 시간(초)")]
    public float goodTime = 0.6f;
    public float perfectTime = 1;

    [Header("강화")]
    [Tooltip("챔질 강화: 단계별 피해")] public int[] damage;
    public int[] damageCost;
    [Tooltip("느긋한 릴: 단계별 바늘 속도 배율")] public float[] reel;
    public int[] reelCost;
    [Tooltip("밝은 눈: 단계별 판정 구간 배율")] public float[] sight;
    public int[] sightCost;

    [Header("수조")]
    [Tooltip("단계별 마릿수")] public int[] tankSize;
    public int[] tankSizeCost;
    [Tooltip("첫 번째, 두 번째, 세 번째 수조의 값")] public int[] tankCost;

    [Header("상품")]
    public ItemDef[] rods;
    public ItemDef[] props;

    public FishDef Fish(string id) => Array.Find(fish, f => f.id == id);
    public ItemDef Rod(string id) => Array.Find(rods, r => r.id == id);
    public ItemDef Prop(string id) => Array.Find(props, p => p.id == id);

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
