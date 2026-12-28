using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AquariumPopup : Popup
{
    [SerializeField] Text counter;
    [Tooltip("소품을 놓을 수 있는 영역")] [SerializeField] RectTransform props;
    [Tooltip("물고기가 헤엄치는 영역")] [SerializeField] RectTransform water;
    [Tooltip("끌고 있는 소품이 놓이는 맨 위 층. 소품 영역과 같은 자리여야 한다")] [SerializeField] RectTransform dragging;
    [SerializeField] Swimmer fishPrefab;
    [Tooltip("수조가 둘 이상일 때 나오는 단추")] [SerializeField] RectTransform tabs;
    [SerializeField] LabelButton tabPrefab;
    [Header("아래쪽: 가진 소품")]
    [SerializeField] RectTransform tray;
    [SerializeField] TrayCell trayPrefab;
    [SerializeField] GameObject trayEmpty;
    [Header("아래쪽: 고른 물고기")]
    [SerializeField] GameObject info;
    [SerializeField] Text fishName, grade, stats, shownCount;
    [SerializeField] Image gradeSlot;
    [SerializeField] LabelButton sell, back, toggle;

    int tank;
    Catch picked;

    /// 놓은 소품의 좌표가 기준으로 삼는 크기.
    public Vector2 Size => props.rect.size;

    public override void Setup(Game game, Action closed)
    {
        base.Setup(game, closed);
        sell.OnClick(() => { Save.SellKept(Data, picked); picked = null; game.Changed(); });
        back.OnClick(() => { picked = null; Panel(); });
        toggle.OnClick(() => { picked.shown = !picked.shown; game.Changed(); });
    }

    public override void Opened() => picked = null;

    public override void Refresh()
    {
        tank = Mathf.Min(tank, Save.tanks.Count - 1);
        if (picked != null && (picked.tank != tank || !Save.kept.Contains(picked))) picked = null;
        counter.text = $"{Save.CountIn(tank)} / {Data.tankSize[Save.tanks[tank]]} 마리";

        Ui.Clear(props);
        Ui.Clear(dragging);
        foreach (var p in Save.placed.FindAll(p => p.tank == tank))
        {
            var i = Ui.Picture(props, Data.Prop(p.id).sprite, p.x, p.y);
            var d = i.gameObject.AddComponent<DragArea>();
            d.begin = _ => i.transform.SetParent(dragging, false);
            d.drag = e => Follow(i, e);
            d.end = _ => Drop(i, p);
        }

        Ui.Clear(water);
        foreach (var c in Save.kept.FindAll(c => c.tank == tank))
        {
            var i = Instantiate(fishPrefab, water).Begin(c, Data.Fish(c.fish).sprite);
            i.name = c.fish;
            i.gameObject.AddComponent<Button>().onClick.AddListener(() => { picked = c; Panel(); });
        }

        Ui.Clear(tabs);
        if (Save.tanks.Count > 1)
            for (int i = 0; i < Save.tanks.Count; i++)
            {
                int n = i;
                var b = Instantiate(tabPrefab, tabs);
                b.Show("수조 " + (i + 1), i == tank ? LabelButton.State.Selected : LabelButton.State.Normal);
                b.OnClick(() => { tank = n; Refresh(); });
            }
        Panel();
    }

    void Panel()
    {
        info.SetActive(picked != null);
        tray.gameObject.SetActive(picked == null);
        trayEmpty.SetActive(picked == null && Save.props.Count == 0);
        if (picked == null) Tray();
        else FishInfo(picked);
    }

    void FishInfo(Catch c)
    {
        var f = Data.Fish(c.fish);
        fishName.text = f.name;
        grade.text = f.grade.ToString();
        gradeSlot.color = Data.gradeColor[(int)f.grade];
        stats.text = $"{c.cm:0.0} cm  {SaveData.QualityName[c.quality]}";
        shownCount.text = $"바탕화면 수조 {Save.ShownCount}마리";
        sell.Show($"판매 {SaveData.Price(Data, c):N0}", true);
        toggle.Show(c.shown ? "바탕화면에서 빼기" : "바탕화면에 보이기", true);
    }

    void Tray()
    {
        Ui.Clear(tray);
        foreach (string id in Save.props)
        {
            var sprite = Data.Prop(id).sprite;
            var cell = Instantiate(trayPrefab, tray);
            bool used = Save.placed.Exists(p => p.id == id);
            cell.Show(sprite, used);
            if (used) continue;
            var p = new PlacedProp { id = id, tank = tank };
            Image ghost = null;
            var d = cell.gameObject.AddComponent<DragArea>();
            d.begin = e => { ghost = Ui.Picture(dragging, sprite, 0, 0); Follow(ghost, e); };
            d.drag = e => Follow(ghost, e);
            d.end = _ => Drop(ghost, p);
        }
    }

    /// 그림의 가운데가 커서를 따라간다.
    void Follow(Image image, PointerEventData e)
    {
        Vector2 at = (Vector2)dragging.InverseTransformPoint(e.position) - image.rectTransform.sizeDelta / 2;
        image.rectTransform.anchoredPosition = new Vector2(Mathf.Round(at.x), Mathf.Round(at.y));
    }

    /// 물속에 놓으면 배치, 밖에 놓으면 치운다.
    void Drop(Image image, PlacedProp p)
    {
        Vector2 size = image.rectTransform.sizeDelta, at = image.rectTransform.anchoredPosition;
        Save.placed.Remove(p);
        if (new Rect(Vector2.zero, Size).Contains(at + size / 2))
        {
            p.x = (int)Mathf.Clamp(at.x, 1, Size.x - 1 - size.x);
            p.y = (int)Mathf.Clamp(at.y, 1, Size.y - 1 - size.y);
            Save.placed.Add(p);
        }
        game.Changed();
    }
}
