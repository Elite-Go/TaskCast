using System.Linq;
using UnityEngine;
using UnityEngine.UI;

/// 양동이. 보관한 물고기를 인벤토리처럼 보여 준다.
public class BucketPopup : Popup
{
    [SerializeField] Text counter;
    [Tooltip("칸이 들어가는 곳. 칸 크기와 간격은 Grid Layout Group에서 바꾼다")] [SerializeField] RectTransform list;
    [SerializeField] BucketCell cellPrefab;
    [Header("아래쪽: 고른 물고기")]
    [SerializeField] GameObject info;
    [SerializeField] GameObject hint;
    [SerializeField] Text fishName, grade, stats;
    [SerializeField] Image gradeBadge;
    [SerializeField] LabelButton sell;

    Catch picked;

    public override void Bind(Session session)
    {
        base.Bind(session);
        sell.OnClick(() => session.SellKept(picked));
    }

    protected override void Opened() => picked = null;

    protected override void Refresh()
    {
        if (!Save.kept.Contains(picked)) picked = null;
        int room = Save.Room(Data);
        counter.text = $"{Save.kept.Count}/{room}";
        Ui.Clear(list);
        // 용량을 줄이기 전에 담아 둔 물고기가 더 많으면 모두 보여 준다
        int cells = Mathf.Max((int)Data.Upgrade(UpgradeKind.양동이).values.Last(), Save.kept.Count);
        for (int i = 0; i < cells; i++)
        {
            var c = i < Save.kept.Count ? Save.kept[i] : null;
            Instantiate(cellPrefab, list).Show(c == null ? null : Data.Fish(c.fish).sprite, i < room, c != null && c == picked, () => { picked = c; Refresh(); });
        }
        info.SetActive(picked != null);
        hint.SetActive(picked == null);
        if (picked == null) return;
        var f = Data.Fish(picked.fish);
        fishName.text = f.name;
        grade.text = f.grade.ToString();
        gradeBadge.color = Data.gradeColor[(int)f.grade];
        stats.text = $"{picked.cm:0.0} cm  {(picked.auto ? "자동" : SaveData.QualityName[picked.quality])}";
        sell.Show($"판매 {Ui.Coins(Save.Price(Data, picked))}", true);
    }
}
