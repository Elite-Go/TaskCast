using System.Linq;
using UnityEngine;
using UnityEngine.UI;

/// 월드 지도. 칸을 고르면 아래에 설명이 나오고, 해금하거나 옮겨 갈 수 있다.
public class MapPopup : Popup
{
    [Tooltip("월드 순서대로. 자리는 씬에서 옮기면 된다")] [SerializeField] MapNode[] nodes;
    [SerializeField] SideScroll scroll;
    [Tooltip("월드를 옮길 때 낚시터를 지나가는 물결")] [SerializeField] WorldWipe wipe;
    [Tooltip("해금한 섬 뒤에서 터지는 색종이")] [SerializeField] Confetti confetti;
    [Header("아래쪽 설명")]
    [SerializeField] Text title;
    [SerializeField] Text description, progress;
    [SerializeField] LabelButton action;

    int picked;

    public override void Bind(Session session)
    {
        base.Bind(session);
        for (int i = 0; i < nodes.Length; i++)
        {
            int n = i;
            nodes[i].OnClick(() =>
            {
                picked = n;
                scroll.Center((RectTransform)nodes[n].transform, false);
                Refresh();
            });
        }
        action.OnClick(Act);
        session.PhaseChanged += _ => RefreshIfOpen();
    }

    protected override void Opened()
    {
        picked = Save.world;
        scroll.Center((RectTransform)nodes[picked].transform, true);
    }

    protected override void Refresh()
    {
        for (int i = 0; i < nodes.Length; i++)
        {
            nodes[i].gameObject.SetActive(i < Data.worlds.Length);
            if (i < Data.worlds.Length) nodes[i].Show(Data.worlds[i], i <= Save.unlocked, i == Save.world, i == picked);
        }
        var w = Data.worlds[picked];
        bool open = picked <= Save.unlocked;
        title.text = w.title;
        description.text = open || picked == Save.unlocked + 1 ? w.description : "이전 월드를 먼저 해금하세요";
        progress.text = open ? $"발견 {w.fish.Count(f => Save.Record(f) != null)}/{w.fish.Length}" : $"물고기 {w.fish.Length}종";
        if (picked == Save.world) action.Show("현재 위치", false);
        else if (open) action.Show(session.CanTravel ? "이동" : "낚시 중", session.CanTravel);
        else action.Show($"해금 {Ui.Coins(w.price)}", picked == Save.unlocked + 1 && Save.coins >= w.price);
    }

    void Act()
    {
        if (picked <= Save.unlocked)
        {
            int to = picked;
            wipe.Play(to > Save.world ? 1 : -1, () => session.Travel(to));
        }
        else if (Save.UnlockWorld(Data))
        {
            session.Commit();
            confetti.Play((RectTransform)nodes[picked].transform);
        }
    }
}
