using System;
using UnityEngine;
using UnityEngine.UI;

public class ShopPopup : Popup
{
    [SerializeField] Text coins;
    [Tooltip("강화, 낚싯대")] [SerializeField] LabelButton[] tabs;
    [Tooltip("상품 칸이 들어가는 곳. 칸 크기와 간격은 Grid Layout Group에서 바꾼다")] [SerializeField] RectTransform list;
    [SerializeField] ShopCell cellPrefab;
    [Header("상품 그림 (낚싯대는 GameData에 있다)")]
    [SerializeField] Sprite damageIcon;
    [SerializeField] Sprite reelIcon, sightIcon, bucketIcon;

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
            int d = Save.damage, r = Save.reel, z = Save.sight, b = Save.bucket;
            bool top = d + 1 == Data.damage.Length, slow = r + 1 == Data.reel.Length, wide = z + 1 == Data.sight.Length, deep = b + 1 == Data.bucketSize.Length;
            Sale(damageIcon, $"챔질 강화 {d + 1}/{Data.damage.Length}", $"피해 {Data.damage[d]}" + (top ? "" : $"→{Data.damage[d + 1]}"),
                top ? -1 : Data.damageCost[d + 1], () => Save.UpgradeDamage(Data));
            Sale(reelIcon, $"느긋한 릴 {r}/{Data.reel.Length - 1}", $"바늘 {Data.reel[r]:0%}" + (slow ? "" : $"→{Data.reel[r + 1]:0%}"),
                slow ? -1 : Data.reelCost[r + 1], () => Save.UpgradeReel(Data));
            Sale(sightIcon, $"밝은 눈 {z}/{Data.sight.Length - 1}", $"구간 {Data.sight[z]:0%}" + (wide ? "" : $"→{Data.sight[z + 1]:0%}"),
                wide ? -1 : Data.sightCost[z + 1], () => Save.UpgradeSight(Data));
            Sale(bucketIcon, $"양동이 용량 {b}/{Data.bucketSize.Length - 1}", $"{Data.bucketSize[b]}" + (deep ? "마리" : $"→{Data.bucketSize[b + 1]}마리"),
                deep ? -1 : Data.bucketCost[b + 1], () => Save.UpgradeBucket(Data));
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
        Instantiate(cellPrefab, list).Show(icon, name, detail, button, enabled, () => { act(); game.Changed(); });
}
