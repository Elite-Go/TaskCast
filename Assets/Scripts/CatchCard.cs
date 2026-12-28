using System;
using UnityEngine;
using UnityEngine.UI;

/// 낚은 물고기를 팔지 보관할지 고르는 카드.
public class CatchCard : MonoBehaviour
{
    [SerializeField] Image fish, gradeSlot;
    [SerializeField] Text title, grade, size, quality;
    [SerializeField] LabelButton sell, keep;

    float height;

    public void Setup(Action sold, Action kept)
    {
        sell.OnClick(sold);
        keep.OnClick(kept);
        height = fish.rectTransform.anchoredPosition.y;
    }

    public void Show(GameData data, SaveData save)
    {
        var c = save.pending;
        var f = data.Fish(c.fish);
        Ui.Put(fish, f.big);
        // 카드 위쪽 틀에 걸치되, 키가 큰 물고기도 이름 칸을 덮지 않는다
        var t = fish.rectTransform;
        float half = t.sizeDelta.y / 2;
        t.anchoredPosition = new Vector2(t.anchoredPosition.x, Mathf.Max(height - 27, height - Mathf.Floor(half)) + half);
        title.text = f.name;
        grade.text = f.grade.ToString();
        gradeSlot.color = data.gradeColor[(int)f.grade];
        size.text = $"{c.cm:0.0} cm";
        quality.text = SaveData.QualityName[c.quality];
        sell.Show($"판매 {SaveData.Price(data, c):N0}", true);
        bool room = save.FreeTank(data) >= 0;
        keep.Show(room ? "보관" : "수조 가득 참", room);
    }
}
