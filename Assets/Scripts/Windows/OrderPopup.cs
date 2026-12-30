using UnityEngine;
using UnityEngine.UI;

/// 의뢰. 양동이에 모은 물고기를 납품하면 파는 것보다 많이 받는다. 보상 배수는 GameData에 있다.
public class OrderPopup : Popup
{
    [SerializeField] Text coins;
    [Tooltip("의뢰 칸이 들어가는 곳. 칸 크기와 간격은 Grid Layout Group에서 바꾼다")] [SerializeField] RectTransform list;
    [SerializeField] OrderCell cellPrefab;

    protected override void Refresh()
    {
        coins.text = $"{Save.coins:N0} 코인";
        Ui.Clear(list);
        foreach (var o in Save.orders)
            Instantiate(cellPrefab, list).Show(Data, Save, o, () => session.Deliver(o), () => session.SwapOrder(o));
    }
}
