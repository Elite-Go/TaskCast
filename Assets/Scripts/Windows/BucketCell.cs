using System;
using UnityEngine;
using UnityEngine.UI;

/// 양동이의 한 칸. 물고기, 빈 칸, 아직 늘리지 않은 칸 중 하나다.
public class BucketCell : MonoBehaviour
{
    [SerializeField] Image slot, fish;
    [SerializeField] GameObject locked;
    [SerializeField] Sprite normal, selected, closed;

    public void Show(Sprite picture, bool open, bool picked, Action click)
    {
        slot.sprite = picked ? selected : open ? normal : closed;
        locked.SetActive(!open);
        fish.gameObject.SetActive(picture);
        if (!picture) return;
        Ui.Put(fish, picture);
        GetComponent<Button>().onClick.AddListener(() => click());
    }
}
