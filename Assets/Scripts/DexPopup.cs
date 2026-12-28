using UnityEngine;
using UnityEngine.UI;

public class DexPopup : Popup
{
    [SerializeField] Text found;
    [Tooltip("물고기 칸이 들어가는 곳. 칸 크기와 간격은 Grid Layout Group에서 바꾼다")] [SerializeField] RectTransform list;
    [SerializeField] DexCell cellPrefab;
    [Header("아래쪽 기록")]
    [SerializeField] Text hint;
    [SerializeField] GameObject record;
    [SerializeField] Text title, grade, size, count, first;

    string picked;

    public override void Refresh()
    {
        found.text = $"발견 {Save.dex.Count} / {Data.fish.Length}";
        Ui.Clear(list);
        foreach (var f in Data.fish)
            Instantiate(cellPrefab, list).Show(f, Save.dex.Exists(e => e.fish == f.id), Data.gradeColor[(int)f.grade], () => { picked = f.id; Refresh(); });

        var entry = Save.dex.Find(e => e.fish == picked);
        record.SetActive(entry != null);
        hint.gameObject.SetActive(entry == null);
        if (entry == null)
        {
            hint.text = picked == null ? "물고기를 고르면 기록이 보여요" : "아직 잡지 못한 물고기예요";
            return;
        }
        var fish = Data.Fish(picked);
        title.text = fish.name;
        grade.text = fish.grade.ToString();
        size.text = $"최대 크기  {entry.maxCm:0.0} cm";
        count.text = $"잡은 수  {entry.count} 마리";
        first.text = $"첫 기록  {entry.first}";
    }
}
