using System;
using UnityEngine;
using UnityEngine.UI;

/// 의뢰 한 칸.
public class OrderCell : MonoBehaviour
{
    [SerializeField] Image icon;
    [SerializeField] Text title, detail, reward;
    [SerializeField] LabelButton deliver, swap;

    public void Show(GameData data, SaveData save, Order order, Action onDeliver, Action onSwap)
    {
        var fish = data.Fish(order.fish);
        int held = Mathf.Min(save.Held(order), order.count), price = save.SwapPrice(data, order);
        Ui.Put(icon, fish.sprite);
        title.text = $"{fish.name} {held}/{order.count}";
        detail.text = data.WorldOf(fish).title + (order.minCm > 0 ? $", {order.minCm:0}cm 이상" : "");
        reward.text = $"보상 {Ui.Coins(order.reward)} 코인";
        deliver.Show("납품", held == order.count);
        deliver.OnClick(onDeliver);
        swap.Show($"교체 {Ui.Coins(price)}", save.coins >= price);
        swap.OnClick(onSwap);
    }
}
