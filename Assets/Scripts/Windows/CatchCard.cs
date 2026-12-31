using UnityEngine;
using UnityEngine.UI;

/// 낚은 물고기를 팔지 보관할지 고르는 창. 낚을 때마다 낚시터 위에 뜬다.
[RequireComponent(typeof(Window))]
public class CatchCard : MonoBehaviour, IGameView
{
    [SerializeField] Image fish, gradeSlot;
    [Tooltip("물고기가 들어가는 곳. 물고기가 이보다 크면 카드도 그만큼 커진다")] [SerializeField] RectTransform picture;
    [Tooltip("제목 줄")] [SerializeField] Text banner;
    [SerializeField] Text title, grade, size, quality;
    [SerializeField] LabelButton sell, keep;

    /// 물고기 둘레에 남기는 여백 (그림 픽셀).
    const int Margin = 4;

    Session session;
    Vector2 smallest, room;

    public void Bind(Session session)
    {
        this.session = session;
        smallest = ((RectTransform)transform).sizeDelta;
        room = picture.rect.size;
        gameObject.SetActive(false);
        sell.OnClick(session.SellPending);
        keep.OnClick(session.KeepPending);
        session.PhaseChanged += phase =>
        {
            gameObject.SetActive(phase == Phase.Caught);
            if (phase != Phase.Caught) return;
            GetComponent<Window>().PlaceNearPond();
            Fit(session.Data.Fish(session.Save.pending.fish).big.rect.size);
            transform.SetAsLastSibling();
            Refresh();
        };
        // 보관할 자리가 생기거나 없어지면 단추도 바뀐다
        session.Changed += () =>
        {
            if (gameObject.activeSelf && session.Save.HasPending) Refresh();
        };
    }

    /// 큰 물고기가 다 들어가게 카드를 키운다. 짝수로 키워야 가운데가 정수 픽셀에 놓인다.
    void Fit(Vector2 fish)
    {
        var more = Vector2.Max(Vector2.zero, fish + Vector2.one * Margin * 2 - room);
        more = new Vector2(Mathf.Ceil(more.x / 2), Mathf.Ceil(more.y / 2)) * 2;
        var t = (RectTransform)transform;
        t.sizeDelta = smallest + more;
        t.anchoredPosition += Vector2.left * more.x / 2;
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
        sell.Show($"판매 {Ui.Coins(session.Save.Price(session.Data, c))}", true);
        bool open = session.Save.HasRoom(session.Data);
        keep.Show(open ? "보관" : "가득 참", open);
    }
}
