using System;
using UnityEngine;
using UnityEngine.UI;

/// 의뢰 카드 한 장. 납품하면 다음 의뢰가 올 때까지 남은 시간을 보여 준다.
public class OrderCell : MonoBehaviour
{
    [Tooltip("진행 중일 때 보이는 것")] [SerializeField] GameObject work;
    [SerializeField] Image icon;
    [SerializeField] Text title, count, world, size, reward;
    [SerializeField] LabelButton deliver;
    [Tooltip("교체. 글자 자리에 다시 바꿀 수 있을 때까지 남은 시간이 나온다")] [SerializeField] LabelButton swap;
    [Tooltip("납품한 뒤에 보이는 것")] [SerializeField] GameObject done;
    [SerializeField] Text nextTime;

    Order order;
    long shown = -1;

    public void Show(GameData data, SaveData save, Order order, Action onDeliver, Action onSwap)
    {
        this.order = order;
        work.SetActive(!order.Done);
        done.SetActive(order.Done);
        var fish = data.Fish(order.fish);
        int held = Mathf.Min(save.Held(order), order.count);
        Ui.Put(icon, fish.sprite);
        title.text = fish.name;
        count.text = $"{held}/{order.count}마리";
        world.text = data.WorldOf(fish).title;
        size.text = order.minCm > 0 ? $"{order.minCm:0}cm 이상" : "크기 무관";
        reward.text = $"{Ui.Coins(save.Reward(data, order))} 코인";
        deliver.Show("납품", held == order.count);
        deliver.OnClick(onDeliver);
        swap.OnClick(onSwap);
        Update();
    }

    // 창을 다시 채우지 않고 시간만 고쳐 쓴다. 기다림이 끝나면 Session이 새 의뢰를 걸고 창을 다시 채운다
    void Update()
    {
        long left = Math.Max(0, (order.Done ? order.nextAt : order.swapAt) - Session.Clock);
        if (left == shown) return;
        shown = left;
        if (order.Done) nextTime.text = Ui.Clock(left);
        else swap.Show(left > 0 ? Ui.Clock(left) : "", left == 0);
    }
}
