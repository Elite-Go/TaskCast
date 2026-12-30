using UnityEngine;
using UnityEngine.UI;

/// 낚은 물고기를 팔지 보관할지 고르는 창. 낚을 때마다 낚시터 위에 뜬다.
[RequireComponent(typeof(Window))]
public class CatchCard : MonoBehaviour, IGameView
{
    [SerializeField] Image fish, gradeSlot;
    [Tooltip("제목 줄")] [SerializeField] Text banner;
    [SerializeField] Text title, grade, size, quality;
    [SerializeField] LabelButton sell, keep;

    Session session;

    public void Bind(Session session)
    {
        this.session = session;
        gameObject.SetActive(false);
        sell.OnClick(session.SellPending);
        keep.OnClick(session.KeepPending);
        session.PhaseChanged += phase =>
        {
            gameObject.SetActive(phase == Phase.Caught);
            if (phase != Phase.Caught) return;
            GetComponent<Window>().PlaceNearPond();
            transform.SetAsLastSibling();
            Refresh();
        };
        // 보관할 자리가 생기거나 없어지면 단추도 바뀐다
        session.Changed += () =>
        {
            if (gameObject.activeSelf && session.Save.HasPending) Refresh();
        };
    }

    void Refresh()
    {
        var c = session.Save.pending;
        var f = session.Data.Fish(c.fish);
        Ui.Put(fish, f.big);
        banner.text = session.Save.Wanted(c) ? "낚았다! 의뢰 물고기" : "낚았다!";
        title.text = f.name;
        grade.text = f.grade.ToString();
        gradeSlot.color = session.Data.gradeColor[(int)f.grade];
        size.text = $"{c.cm:0.0} cm";
        quality.text = SaveData.QualityName[c.quality];
        sell.Show($"판매 {SaveData.Price(session.Data, c):N0}", true);
        bool room = session.Save.HasRoom(session.Data);
        keep.Show(room ? "보관" : "가득 참", room);
    }
}
