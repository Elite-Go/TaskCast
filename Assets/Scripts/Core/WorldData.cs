using System;
using System.Collections.Generic;
using UnityEngine;

public enum Grade { 일반, 고급, 희귀, 에픽, 전설 }

/// 월드에 떠다니는 것. 움직임은 MoodView에 있다.
public enum Mood { 없음, 반딧불이, 물방울, 눈, 반짝이 }

[Serializable]
public class FishDef
{
    [Tooltip("화면에 나오는 이름")] public string name;
    [Tooltip("저장 파일에 쓰는 이름. 모든 월드에서 겹치면 안 되고, 바꾸면 이미 잡은 기록이 사라진다")] public string id;
    [Tooltip("연못, 양동이, 도감에 쓰는 작은 그림")] public Sprite sprite;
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

/// 월드 하나. 나오는 물고기, 해금 가격, 낚시터와 지도의 그림을 담는다.
/// 새 월드는 이 에셋을 복제해 GameData의 Worlds 끝에 넣고, 지도 창에 칸(MapNode)을 하나 늘리면 된다.
[CreateAssetMenu(menuName = "Task&Cast/World")]
public class WorldData : ScriptableObject
{
    public string title;
    [TextArea] public string description;
    [Tooltip("해금 가격. 첫 월드는 쓰지 않는다")] public int price;

    [Header("지도")]
    public Sprite mapIcon;
    [Tooltip("고르면 두르는 외곽선")] public Sprite mapOutline;

    [Header("낚시터 그림 (모든 월드가 같은 크기여야 한다)")]
    public Sprite ground;
    public Sprite waterBack, waterFront;
    [Tooltip("순서대로 되풀이한다")] public Sprite[] surface;
    public Sprite[] weeds, reeds;

    [Header("떠다니는 것")]
    [Tooltip("반딧불이는 등불이 켜질 때만 보인다")] public Mood mood;
    [Tooltip("반딧불이와 반짝이는 어두운 것부터 밝은 것 순서. 물방울과 눈은 섞어 쓴다")] public Sprite[] moodSprites;
    [Tooltip("한 번에 보이는 수")] public int moodCount;

    [Header("물고기")]
    public FishDef[] fish;

    public FishDef Roll(float r) => Roll(fish, r);

    /// 등장 가중치에 따라 하나를 고른다. r은 0에서 1까지의 난수.
    public static FishDef Roll(IReadOnlyList<FishDef> fish, float r)
    {
        float total = 0;
        foreach (var f in fish) total += f.weight;
        r *= total;
        foreach (var f in fish)
            if ((r -= f.weight) < 0) return f;
        return fish[^1];
    }
}
