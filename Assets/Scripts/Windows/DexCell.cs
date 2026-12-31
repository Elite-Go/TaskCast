using System;
using UnityEngine;
using UnityEngine.UI;

/// 도감의 물고기 한 칸. 이름은 고르면 창 아래에 나온다.
[RequireComponent(typeof(Button), typeof(SelectEffect))]
public class DexCell : MonoBehaviour
{
    [SerializeField] Image slot, fish;
    [Tooltip("직접 낚은 횟수에 따라 씌우는 테두리. 그림과 횟수는 GameData에 있다")] [SerializeField] Image medal;
    [Tooltip("칸 바탕")] [SerializeField] Sprite normal, selected;
    [Tooltip("못 잡은 물고기의 실루엣 색")] [SerializeField] Color unknown;

    public void OnClick(Action act) => GetComponent<Button>().onClick.AddListener(() => act());

    public void Show(FishDef f, bool found, Sprite frame, bool picked)
    {
        Ui.Put(fish, f.sprite);
        fish.color = found ? Color.white : unknown;
        medal.sprite = frame;
        medal.enabled = frame;
        slot.sprite = picked ? selected : normal;
        GetComponent<SelectEffect>().Selected = picked;
    }
}
