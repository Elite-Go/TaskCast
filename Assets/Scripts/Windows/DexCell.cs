using System;
using UnityEngine;
using UnityEngine.UI;

/// 도감의 물고기 한 칸.
[RequireComponent(typeof(Button), typeof(SelectEffect))]
public class DexCell : MonoBehaviour
{
    [SerializeField] Image slot, fish, frame;
    [SerializeField] Text title;
    [Tooltip("칸 바탕")] [SerializeField] Sprite normal, selected;
    [Tooltip("못 잡은 물고기의 실루엣 색")] [SerializeField] Color unknown;

    public void OnClick(Action act) => GetComponent<Button>().onClick.AddListener(() => act());

    public void Show(FishDef f, bool found, Color grade, bool picked)
    {
        Ui.Put(fish, f.sprite);
        fish.color = found ? Color.white : unknown;
        title.text = found ? f.name : "???";
        frame.color = grade;
        slot.sprite = picked ? selected : normal;
        GetComponent<SelectEffect>().Selected = picked;
    }
}
