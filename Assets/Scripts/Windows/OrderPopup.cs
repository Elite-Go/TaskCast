using UnityEngine;
using UnityEngine.UI;

/// 의뢰. 양동이에 모은 물고기를 납품하면 파는 것보다 많이 받는다. 칸이 창보다 많으면 좌우로 넘긴다.
/// 보상 배수와 기다리는 시간, 칸의 수(강화)는 GameData에 있다.
public class OrderPopup : Popup
{
    [Tooltip("의뢰 카드가 들어가는 곳. 카드 크기와 간격은 Grid Layout Group에서 바꾼다")] [SerializeField] GridLayoutGroup list;
    [SerializeField] OrderCell cellPrefab;

    protected override void Refresh()
    {
        Ui.Clear(list.transform);
        foreach (var o in Save.orders)
            Instantiate(cellPrefab, list.transform).Show(Data, Save, o, () => session.Deliver(o), () => session.SwapOrder(o));
        // 카드가 적으면 창의 폭에 맞춰 가운데에 놓인다
        var t = (RectTransform)list.transform;
        float cards = Save.orders.Count * (list.cellSize.x + list.spacing.x) - list.spacing.x;
        t.sizeDelta = new Vector2(Mathf.Max(cards, ((RectTransform)t.parent).rect.width), t.sizeDelta.y);
    }
}
