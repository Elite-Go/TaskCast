using UnityEngine;
using UnityEngine.UI;

/// 이정표가 여는 팝업 3개와 설정. 한 번에 하나만 열리고, 상태가 바뀌면 통째로 다시 그린다.
public class Popups
{
    const int W = 262;
    static readonly RectInt View = new(6, 56, 250, 122);

    readonly Game game;
    readonly RectTransform root;
    int open, shopTab, tank;
    string dexFish;
    Catch picked;

    GameData Data => game.Data;
    SaveData Save => game.Save;

    public Popups(Game game, RectTransform root)
    {
        this.game = game;
        this.root = root;
    }

    /// 0은 닫힘, 1 아쿠아리움, 2 도감, 3 상점, 4 설정.
    public void Toggle(int tab)
    {
        open = tab == open ? 0 : tab;
        picked = null;
        Refresh();
    }

    public void Close()
    {
        open = 0;
        Refresh();
    }

    public void Refresh()
    {
        Ui.Clear(root);
        if (open == 0) return;
        if (open == 4)
        {
            Settings();
            return;
        }
        string[] art = { "", "popup_tank", "popup_dex", "popup_shop" }, title = { "", "아쿠아리움", "도감", "상점" };
        Ui.Img(root, art[open], 0, 0);
        Ui.Img(root, "tail", 128, -6);
        Ui.Label(root, title[open], 10, 188, 80, 11, TextAnchor.MiddleLeft, Ui.Title);
        Ui.Btn(Ui.Img(root, "btn_close", W - 16, 185), Close);
        if (open == 1) Aquarium();
        else if (open == 2) Dex();
        else Shop();
    }

    void Header(string text) => Ui.Label(root, text, 100, 184, W - 120, 9, TextAnchor.MiddleRight, Ui.Cream);

    // ---- 설정. 수조를 접어도 쓸 수 있게 연못 쪽에 뜬다.

    void Settings()
    {
        var box = Ui.Group(root, "Settings", 158);
        Ui.Img(box, "popup_settings", 0, 0);
        Ui.Img(box, "tail", 24, -6);
        Ui.Label(box, "설정", 10, 83, 60, 11, TextAnchor.MiddleLeft, Ui.Title);
        Ui.Btn(Ui.Img(box, "btn_close", 88, 80), Close);
        Ui.Label(box, "크기", 10, 55, 24);
        for (int i = 1; i <= 3; i++)
        {
            int scale = i;
            Ui.Btn(box, "x" + i, 14 + i * 21, 54, 20, 15, () => game.SetScale(scale), i != game.Scale && game.Fits(i), "ui_button", i == game.Scale ? "ui_tab_on" : "ui_button_off");
        }
        Ui.Label(box, "소리", 10, 36, 24);
        for (int i = 0; i <= 3; i++)
        {
            int volume = i;
            Ui.Btn(box, i == 0 ? "끔" : i.ToString(), 35 + i * 15, 35, 14, 15, () => game.SetVolume(volume), i != Save.volume, "ui_button", "ui_tab_on");
        }
        Ui.Btn(box, "게임 종료", 10, 11, 84, 18, game.Quit);
    }

    // ---- 아쿠아리움

    void Aquarium()
    {
        tank = Mathf.Min(tank, Save.tanks.Count - 1);
        if (picked != null && (picked.tank != tank || !Save.kept.Contains(picked))) picked = null;
        Header($"{Save.CountIn(tank)} / {Data.tankSize[Save.tanks[tank]]} 마리");
        Ui.Img(root, "tank_view", View.x, View.y);
        foreach (var p in Save.placed.FindAll(p => p.tank == tank)) DragProp(PropImage(p), p);
        foreach (var c in Save.kept.FindAll(c => c.tank == tank))
        {
            var i = Ui.Img(root, "fish_" + c.fish, 0, 0);
            i.alphaHitTestMinimumThreshold = 0; // 작은 물고기도 누르기 쉽게
            Swimmer.Add(i, c, new RectInt(View.x + 1, View.y + 16, View.width - 2, View.height - 18));
            Ui.Btn(i, () => { picked = c; Panel(); });
        }
        if (Save.tanks.Count > 1)
            for (int i = 0; i < Save.tanks.Count; i++)
            {
                int n = i;
                Ui.Btn(root, "수조 " + (i + 1), View.x + 4 + i * 38, View.yMax - 17, 36, 14, () => { tank = n; Refresh(); }, i != tank, "ui_tab", "ui_tab_on");
            }
        panel = Ui.Group(root, "Panel", View.x, 6);
        Panel();
    }

    RectTransform panel;

    void Panel()
    {
        Ui.Clear(panel);
        if (picked == null) Tray();
        else FishInfo(picked);
    }

    void FishInfo(Catch c)
    {
        var f = Data.Fish(c.fish);
        Ui.Box(panel, "ui_row", 0, 0, View.width, 47);
        Ui.Label(panel, f.name, 6, 31, 70, 10);
        Ui.Box(panel, "ui_slot", 72, 32, 26, 13, Ui.GradeColor[(int)f.grade]);
        Ui.Label(panel, f.grade.ToString(), 72, 32, 26, 8, TextAnchor.MiddleCenter, Ui.Cream);
        Ui.Label(panel, $"{c.cm:0.0} cm  {SaveData.QualityName[c.quality]}", 6, 17, 100);
        Ui.Label(panel, $"바탕화면 수조 {Save.ShownCount}마리", 6, 3, 100, 8, TextAnchor.MiddleLeft, Ui.Dim);
        Ui.Btn(panel, $"판매 {SaveData.Price(Data, c):N0}", 116, 25, 64, 17, () => { Save.SellKept(Data, c); picked = null; game.Changed(); }, true, "ui_button_gold");
        Ui.Btn(panel, "닫기", 184, 25, 60, 17, () => { picked = null; Panel(); });
        Ui.Btn(panel, c.shown ? "바탕화면에서 빼기" : "바탕화면에 보이기", 116, 5, 128, 17, () => { c.shown = !c.shown; game.Changed(); });
    }

    void Tray()
    {
        if (Save.props.Count == 0)
        {
            Ui.Label(panel, "상점에서 소품을 사면 여기서 끌어다 놓을 수 있어요", 0, 17, View.width, 9, TextAnchor.MiddleCenter, Ui.Dim);
            return;
        }
        for (int i = 0; i < Save.props.Count; i++)
        {
            string id = Save.props[i];
            bool used = Save.placed.Exists(p => p.id == id);
            var slot = Ui.Box(panel, "ui_row", i * 31, 6, 30, 36);
            var icon = Ui.Centered(slot.transform, "prop_" + id, 15, 18);
            if (used)
            {
                icon.color = new Color(1, 1, 1, 0.35f);
                continue;
            }
            var p = new PlacedProp { id = id, tank = tank };
            Image ghost = null;
            var d = slot.gameObject.AddComponent<DragArea>();
            d.begin = e => { ghost = PropImage(p); Follow(ghost, e.position); };
            d.drag = e => Follow(ghost, e.position);
            d.end = e => Drop(ghost, p);
        }
    }

    Image PropImage(PlacedProp p) => Ui.Img(root, "prop_" + p.id, View.x + p.x, View.y + p.y);

    void DragProp(Image image, PlacedProp p)
    {
        var d = image.gameObject.AddComponent<DragArea>();
        d.begin = _ => image.transform.SetAsLastSibling();
        d.drag = e => Follow(image, e.position);
        d.end = _ => Drop(image, p);
    }

    /// 그림의 가운데가 커서를 따라간다.
    void Follow(Image image, Vector2 screen)
    {
        var at = screen / game.Scale - root.anchoredPosition - image.rectTransform.sizeDelta / 2;
        image.rectTransform.anchoredPosition = new Vector2(Mathf.Round(at.x), Mathf.Round(at.y));
    }

    /// 물속에 놓으면 배치, 밖에 놓으면 치운다.
    void Drop(Image image, PlacedProp p)
    {
        var size = image.rectTransform.sizeDelta;
        var at = image.rectTransform.anchoredPosition;
        var center = at + size / 2;
        Save.placed.Remove(p);
        if (View.Contains(new Vector2Int((int)center.x, (int)center.y)))
        {
            p.x = Mathf.Clamp((int)at.x - View.x, 1, View.width - 1 - (int)size.x);
            p.y = Mathf.Clamp((int)at.y - View.y, 1, View.height - 1 - (int)size.y);
            Save.placed.Add(p);
        }
        game.Changed();
    }

    // ---- 도감

    void Dex()
    {
        Header($"발견 {Save.dex.Count} / {Data.fish.Length}");
        for (int i = 0; i < Data.fish.Length; i++)
        {
            var f = Data.fish[i];
            bool found = Save.dex.Exists(e => e.fish == f.id);
            var cell = Ui.Box(root, "ui_row", 7 + i % 4 * 62, 138 - i / 4 * 41, 61, 40);
            Ui.Centered(cell.transform, "fish_" + f.id, 30, 26).color = found ? Color.white : new Color(0.12f, 0.12f, 0.12f);
            Ui.Label(cell.transform, found ? f.name : "???", 0, 2, 61, 8, TextAnchor.MiddleCenter);
            Ui.Box(cell.transform, "ui_frame", 0, 0, 61, 40, Ui.GradeColor[(int)f.grade]);
            Ui.Btn(cell, () => { dexFish = f.id; Refresh(); });
        }
        Ui.Box(root, "ui_row", 7, 7, 247, 46);
        var entry = Save.dex.Find(e => e.fish == dexFish);
        if (entry == null)
        {
            Ui.Label(root, dexFish == null ? "물고기를 고르면 기록이 보여요" : "아직 잡지 못한 물고기예요", 7, 23, 247, 9, TextAnchor.MiddleCenter, Ui.Dim);
            return;
        }
        var fish = Data.Fish(dexFish);
        Ui.Label(root, fish.name, 14, 36, 80, 10);
        Ui.Label(root, fish.grade.ToString(), 14, 22, 80);
        Ui.Label(root, $"최대 크기  {entry.maxCm:0.0} cm", 130, 37, 120);
        Ui.Label(root, $"잡은 수  {entry.count} 마리", 130, 23, 120);
        Ui.Label(root, $"첫 기록  {entry.first}", 130, 9, 120);
    }

    // ---- 상점

    void Shop()
    {
        Header($"{Save.coins:N0} 코인");
        string[] tabs = { "강화", "낚싯대", "수조", "소품" };
        for (int i = 0; i < 4; i++)
        {
            int n = i;
            Ui.Btn(root, tabs[i], 7 + i * 62, 164, 61, 14, () => { shopTab = n; Refresh(); }, i != shopTab, "ui_tab", "ui_tab_on");
        }
        int at = 0;
        if (shopTab == 0)
        {
            int d = Save.damage, r = Save.reel, z = Save.sight;
            bool top = d + 1 == Data.damage.Length, slow = r + 1 == Data.reel.Length, wide = z + 1 == Data.sight.Length;
            Sale(at++, "icon_damage", $"챔질 강화 {d + 1}/{Data.damage.Length}", $"피해 {Data.damage[d]}" + (top ? "" : $" → {Data.damage[d + 1]}"),
                top ? -1 : Data.damageCost[d + 1], () => Save.UpgradeDamage(Data));
            Sale(at++, "icon_reel", $"느긋한 릴 {r}/{Data.reel.Length - 1}", $"바늘 {Data.reel[r]:0%}" + (slow ? "" : $" → {Data.reel[r + 1]:0%}"),
                slow ? -1 : Data.reelCost[r + 1], () => Save.UpgradeReel(Data));
            Sale(at++, "icon_sight", $"밝은 눈 {z}/{Data.sight.Length - 1}", $"구간 {Data.sight[z]:0%}" + (wide ? "" : $" → {Data.sight[z + 1]:0%}"),
                wide ? -1 : Data.sightCost[z + 1], () => Save.UpgradeSight(Data));
        }
        else if (shopTab == 1)
            foreach (var item in Data.rods)
            {
                if (!Save.rods.Contains(item.id)) Sale(at++, "icon_" + item.id, item.name, "외형", item.price, () => Save.BuyRod(item));
                else Cell(at++, "icon_" + item.id, item.name, "외형", Save.rod == item.id ? "사용 중" : "사용", Save.rod != item.id, () => Save.rod = item.id);
            }
        else if (shopTab == 2)
        {
            for (int i = 0; i < Save.tanks.Count; i++)
            {
                int n = i, size = Save.tanks[i];
                bool full = size + 1 == Data.tankSize.Length;
                Sale(at++, "icon_tank", $"수조 {i + 1} 크기", $"{Data.tankSize[size]}" + (full ? "마리" : $" → {Data.tankSize[size + 1]}마리"),
                    full ? -1 : Data.tankSizeCost[size + 1], () => Save.UpgradeTank(Data, n));
            }
            if (Save.tanks.Count < Data.tankCost.Length)
                Sale(at, "icon_tank", $"새 수조 {Save.tanks.Count + 1}", $"{Data.tankSize[0]}마리", Data.tankCost[Save.tanks.Count], () => Save.BuyTank(Data));
        }
        else
            foreach (var item in Data.props)
                if (Save.props.Contains(item.id)) Cell(at++, "prop_" + item.id, item.name, "수조 소품", "보유", false, null);
                else Sale(at++, "prop_" + item.id, item.name, "수조 소품", item.price, () => Save.BuyProp(item));
    }

    /// price가 음수면 더 살 수 없는 항목.
    void Sale(int at, string icon, string name, string detail, int price, System.Action buy) =>
        Cell(at, icon, name, detail, price < 0 ? "최대" : $"{price:N0}", price >= 0 && Save.coins >= price, buy);

    void Cell(int at, string icon, string name, string detail, string button, bool enabled, System.Action act)
    {
        var cell = Ui.Box(root, "ui_row", 7 + at % 2 * 124, 124 - at / 2 * 39, 123, 38).transform;
        Ui.Centered(cell, icon, 17, 19);
        Ui.Label(cell, name, 34, 26, 88);
        Ui.Label(cell, detail, 34, 15, 88, 8, TextAnchor.MiddleLeft, Ui.Dim);
        Ui.Btn(cell, button, 74, 1, 46, 14, () => { act(); game.Changed(); }, enabled, "ui_button_gold");
    }
}
