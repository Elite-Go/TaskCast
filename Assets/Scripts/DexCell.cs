using System;
using UnityEngine;
using UnityEngine.UI;

/// 도감의 물고기 한 칸.
public class DexCell : MonoBehaviour
{
    [SerializeField] Image fish, frame;
    [SerializeField] Text title;
    [Tooltip("못 잡은 물고기의 실루엣 색")] [SerializeField] Color unknown;

    public void Show(FishDef f, bool found, Color grade, Action click)
    {
        Ui.Put(fish, f.sprite);
        fish.color = found ? Color.white : unknown;
        title.text = found ? f.name : "???";
        frame.color = grade;
        GetComponent<Button>().onClick.AddListener(() => click());
    }
}
