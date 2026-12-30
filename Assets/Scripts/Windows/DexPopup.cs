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

    int world;
    string picked;

    protected override void Opened() => world = Save.world;

    protected override void Refresh()
    {
        world = Mathf.Min(world, Save.unlocked);
        found.text = $"발견 {Save.dex.Count} / {Data.worlds.Sum(w => w.fish.Length)}";
        Ui.Clear(tabs);
        for (int i = 0; i < Data.worlds.Length; i++)
        {
            int n = i;
            bool open = i <= Save.unlocked;
            var tab = Instantiate(tabPrefab, tabs);
            tab.Show(open ? Data.worlds[i].title : "???", i == world ? LabelButton.State.Selected : open ? LabelButton.State.Normal : LabelButton.State.Disabled);
            tab.OnClick(() => { world = n; picked = null; Refresh(); });
        }
        Ui.Clear(list);
        foreach (var f in Data.worlds[world].fish)
            Instantiate(cellPrefab, list).Show(f, Save.Record(f) != null, Data.gradeColor[(int)f.grade], () => { picked = f.id; Refresh(); });

        var fish = picked == null ? null : Data.Fish(picked);
        var entry = fish == null ? null : Save.Record(fish);
        record.SetActive(entry != null);
        hint.gameObject.SetActive(entry == null);
        hint.text = picked == null ? "물고기를 고르면 기록이 보여요" : "아직 잡지 못한 물고기예요";
        if (entry == null) return;
        title.text = fish.name;
        grade.text = fish.grade.ToString();
        size.text = $"최대 크기  {entry.maxCm:0.0} cm";
        count.text = $"잡은 수  {entry.count} 마리";
        first.text = $"첫 기록  {entry.first}";
    }
}
