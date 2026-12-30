using System;
using UnityEngine;
using UnityEngine.UI;

/// 지도의 월드 한 칸.
[RequireComponent(typeof(Button), typeof(SelectEffect))]
public class MapNode : MonoBehaviour
{
    [SerializeField] Image icon, outline;
    [SerializeField] Text label;
    [Tooltip("잠긴 월드에 보이는 자물쇠")] [SerializeField] GameObject locked;
    [Tooltip("지금 있는 월드에 보이는 깃발")] [SerializeField] GameObject here;
    [Tooltip("잠긴 월드의 그림 색")] [SerializeField] Color lockedColor = Color.gray;

    public void OnClick(Action act) => GetComponent<Button>().onClick.AddListener(() => act());

    public void Show(WorldData world, bool open, bool current, bool selected)
    {
        icon.sprite = world.mapIcon;
        outline.sprite = world.mapOutline;
        icon.color = open ? Color.white : lockedColor;
        label.text = world.title;
        locked.SetActive(!open);
        here.SetActive(current);
        GetComponent<SelectEffect>().Selected = selected;
    }
}
