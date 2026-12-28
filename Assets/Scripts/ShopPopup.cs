using System;
using UnityEngine;
using UnityEngine.UI;

public class ShopPopup : Popup
{
    [SerializeField] Text coins;
    [Tooltip("강화, 낚싯대, 수조, 소품")] [SerializeField] LabelButton[] tabs;
    [Tooltip("상품 칸이 들어가는 곳. 칸 크기와 간격은 Grid Layout Group에서 바꾼다")] [SerializeField] RectTransform list;
    [SerializeField] ShopCell cellPrefab;
    [Header("상품 그림 (낚싯대와 소품은 GameData에 있다)")]
    [SerializeField] Sprite damageIcon;
    [SerializeField] Sprite reelIcon, sightIcon, tankIcon;

    int tab;

    public override void Setup(Game game, Action closed)
    {
        base.Setup(game, closed);
        for (int i = 0; i < tabs.Length; i++)
        {
            int n = i;
            tabs[i].OnClick(() => { tab = n; Refresh(); });
        }
    }

    public override void Refresh()
    {
        coins.text = $"{Save.coins:N0} 코인";
        for (int i = 0; i < tabs.Length; i++) tabs[i].Show(tabs[i].label.text, i == tab ? LabelButton.State.Selected : LabelButton.State.Normal);
        Ui.Clear(list);
        if (tab == 0)
        {
            int d = Save.damage, r = Save.reel, z = Save.sight;
            bool top = d + 1 == Data.damage.Length, slow = r + 1 == Data.reel.Length, wide = z + 1 == Data.sight.Length;
            Sale(damageIcon, $"챔질 강화 {d + 1}/{Data.damage.Length}", $"피해 {Data.damage[d]}" + (top ? "" : $" → {Data.damage[d + 1]}"),
                top ? -1 : Data.damageCost[d + 1], () => Save.UpgradeDamage(Data));
            Sale(reelIcon, $"느긋한 릴 {r}/{Data.reel.Length - 1}", $"바늘 {Data.reel[r]:0%}" + (slow ? "" : $" → {Data.reel[r + 1]:0%}"),
                slow ? -1 : Data.reelCost[r + 1], () => Save.UpgradeReel(Data));
            Sale(sightIcon, $"밝은 눈 {z}/{Data.sight.Length - 1}", $"구간 {Data.sight[z]:0%}" + (wide ? "" : $" → {Data.sight[z + 1]:0%}"),
                wide ? -1 : Data.sightCost[z + 1], () => Save.UpgradeSight(Data));
        }
        else if (tab == 1)
            foreach (var item in Data.rods)
            {
                if (!Save.rods.Contains(item.id)) Sale(item.icon, item.name, "외형", item.price, () => Save.BuyRod(item));
                else Cell(item.icon, item.name, "외형", Save.rod == item.id ? "사용 중" : "사용", Save.rod != item.id, () => Save.rod = item.id);
            }
        else if (tab == 2)
        {
            for (int i = 0; i < Save.tanks.Count; i++)
            {
                int n = i, size = Save.tanks[i];
                bool full = size + 1 == Data.tankSize.Length;
                Sale(tankIcon, $"수조 {i + 1} 크기", $"{Data.tankSize[size]}" + (full ? "마리" : $" → {Data.tankSize[size + 1]}마리"),
                    full ? -1 : Data.tankSizeCost[size + 1], () => Save.UpgradeTank(Data, n));
            }
            if (Save.tanks.Count < Data.tankCost.Length)
                Sale(tankIcon, $"새 수조 {Save.tanks.Count + 1}", $"{Data.tankSize[0]}마리", Data.tankCost[Save.tanks.Count], () => Save.BuyTank(Data));
        }
        else
            foreach (var item in Data.props)
                if (Save.props.Contains(item.id)) Cell(item.icon, item.name, "수조 소품", "보유", false, null);
                else Sale(item.icon, item.name, "수조 소품", item.price, () => Save.BuyProp(item));
    }

    /// price가 음수면 더 살 수 없는 항목.
    void Sale(Sprite icon, string name, string detail, int price, Action buy) =>
        Cell(icon, name, detail, price < 0 ? "최대" : $"{price:N0}", price >= 0 && Save.coins >= price, buy);

    void Cell(Sprite icon, string name, string detail, string button, bool enabled, Action act) =>
        Instantiate(cellPrefab, list).Show(icon, name, detail, button, enabled, () => { act(); game.Changed(); });
}
