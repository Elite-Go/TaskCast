using System;
using UnityEngine;
using UnityEngine.UI;

/// 상점. 강화와 낚싯대의 목록은 GameData에 있고, 칸의 모양은 ShopCell 프리팹에 있다.
public class ShopPopup : Popup
{
    [SerializeField] Text coins;
    [Tooltip("강화, 낚싯대")] [SerializeField] LabelButton[] tabs;
    [Tooltip("상품 칸이 들어가는 곳. 칸 크기와 간격은 Grid Layout Group에서 바꾼다")] [SerializeField] RectTransform list;
    [SerializeField] ShopCell cellPrefab;
    int tab;

    public override void Bind(Session session)
    {
        base.Bind(session);
        for (int i = 0; i < tabs.Length; i++)
        {
            int n = i;
            tabs[i].OnClick(() => { tab = n; Refresh(); });
        }
    }

    protected override void Refresh()
    {
        coins.text = $"{Save.coins:N0} 코인";
        for (int i = 0; i < tabs.Length; i++) tabs[i].Show(tabs[i].label.text, i == tab ? LabelButton.State.Selected : LabelButton.State.Normal);
        Ui.Clear(list);
        if (tab == 0)
            foreach (var u in Data.upgrades)
            {
                int level = Save.Level(u.kind);
                string title = $"{u.name} {level}/{u.Max}";
                if (level < u.Max && level >= u.Cap(Save.unlocked)) Cell(u.icon, title, "다음 월드에서", "잠김", false, null);
                else Sale(u.icon, title, u.Describe(level), level == u.Max ? -1 : u.costs[level + 1], () => Save.Upgrade(u));
            }
        else
            foreach (var item in Data.rods)
            {
                if (!Save.rods.Contains(item.id)) Sale(item.icon, item.name, "외형", item.price, () => Save.BuyRod(item));
                else Cell(item.icon, item.name, "외형", Save.rod == item.id ? "사용 중" : "사용", Save.rod != item.id, () => Save.rod = item.id);
            }
    }

    /// price가 음수면 더 살 수 없는 항목.
    void Sale(Sprite icon, string name, string detail, int price, Action buy) =>
        Cell(icon, name, detail, price < 0 ? "최대" : $"{price:N0}", price >= 0 && Save.coins >= price, buy);

    void Cell(Sprite icon, string name, string detail, string button, bool enabled, Action act) =>
        Instantiate(cellPrefab, list).Show(icon, name, detail, button, enabled, () => { act(); session.Commit(); });
}
