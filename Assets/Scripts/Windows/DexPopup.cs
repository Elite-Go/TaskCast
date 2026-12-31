using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

/// 도감. 월드마다 탭이 하나씩 있다.
public class DexPopup : Popup
{
    [SerializeField] Text found;
    [Tooltip("월드 탭이 들어가는 곳")] [SerializeField] RectTransform tabs;
    [SerializeField] LabelButton tabPrefab;
    [Tooltip("물고기 칸이 들어가는 곳. 칸 크기와 간격은 Grid Layout Group에서 바꾼다")] [SerializeField] RectTransform list;
    [SerializeField] DexCell cellPrefab;
    [Header("아래쪽 기록")]
    [SerializeField] Text hint;
    [SerializeField] GameObject record;
    [SerializeField] Text title, grade, size, count, first;
    [Tooltip("등급 글자의 색. 일반, 고급, 희귀, 에픽, 전설 순서. 밝은 바탕에서 읽히게 등급 색보다 진하다")] [SerializeField] Color[] gradeText;

    readonly List<LabelButton> tabButtons = new();
    readonly List<DexCell> cells = new();
    int world, shown = -1;
    string picked;

    public override void Bind(Session session)
    {
        base.Bind(session);
        for (int i = 0; i < Data.worlds.Length; i++)
        {
            int n = i;
            tabButtons.Add(Instantiate(tabPrefab, tabs));
            tabButtons[i].OnClick(() => { world = n; Refresh(); });
        }
    }

    protected override void Opened() => world = Save.world;

    protected override void Refresh()
    {
        world = Mathf.Min(world, Save.unlocked);
        found.text = $"발견 {Save.dex.Count} / {Data.worlds.Sum(w => w.fish.Length)}";
        for (int i = 0; i < tabButtons.Count; i++)
        {
            bool open = i <= Save.unlocked;
            tabButtons[i].Show(open ? Data.worlds[i].title : "???", i == world ? LabelButton.State.Selected : open ? LabelButton.State.Normal : LabelButton.State.Disabled);
        }
        if (shown != world) BuildCells();
        for (int i = 0; i < cells.Count; i++)
        {
            var f = Data.worlds[world].fish[i];
            var caught = Save.Record(f);
            cells[i].Show(f, caught != null, Data.Medal(caught?.ByHand ?? 0)?.frame, f.id == picked);
        }

        var fish = picked == null ? null : Data.Fish(picked);
        var entry = fish == null ? null : Save.Record(fish);
        record.SetActive(entry != null);
        hint.gameObject.SetActive(entry == null);
        hint.text = picked == null ? "물고기를 골라 보세요" : "아직 잡지 못한 물고기예요";
        if (entry == null) return;
        title.text = fish.name;
        grade.text = fish.grade.ToString();
        grade.color = gradeText[(int)fish.grade];
        size.text = $"최대 크기  {entry.maxCm:0.0} cm";
        count.text = $"잡은 수  {entry.count} (직접 {entry.ByHand})";
        first.text = $"첫 기록  {entry.first}";
    }

    /// 월드가 바뀔 때만 칸을 새로 만든다. 고를 때마다 만들면 선택 효과가 끊긴다.
    void BuildCells()
    {
        shown = world;
        picked = null; // 다른 월드에서 고른 물고기의 기록이 남지 않게 한다
        Ui.Clear(list);
        cells.Clear();
        foreach (var f in Data.worlds[world].fish)
        {
            var cell = Instantiate(cellPrefab, list);
            cell.OnClick(() => { picked = f.id; Refresh(); });
            cells.Add(cell);
        }
    }
}
