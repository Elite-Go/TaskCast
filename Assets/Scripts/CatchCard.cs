using System;
using UnityEngine;
using UnityEngine.UI;

/// 낚은 물고기를 팔지 보관할지 고르는 카드.
public class CatchCard : MonoBehaviour
{
    [SerializeField] Image fish, gradeSlot;
    [SerializeField] Text title, grade, size, quality;
    [SerializeField] LabelButton sell, keep;

    public void Setup(Action sold, Action kept)
    {
        sell.OnClick(sold);
        keep.OnClick(kept);
    }

    public void Show(GameData data, SaveData save)
    {
        var c = save.pending;
        var f = data.Fish(c.fish);
        Ui.Put(fish, f.big);
        title.text = f.name;
        grade.text = f.grade.ToString();
        gradeSlot.color = data.gradeColor[(int)f.grade];
        size.text = $"{c.cm:0.0} cm";
        quality.text = SaveData.QualityName[c.quality];
        sell.Show($"판매 {SaveData.Price(data, c):N0}", true);
        bool room = save.HasRoom(data);
        keep.Show(room ? "보관" : "가득 참", room);
    }
}
