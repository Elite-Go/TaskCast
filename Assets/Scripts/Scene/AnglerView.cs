using UnityEngine;

/// 낚시꾼의 자세와 낚싯대. 낚싯대 그림은 GameData의 낚싯대 목록에서 온다.
public class AnglerView : MonoBehaviour, IGameView
{
    [SerializeField] SpriteRenderer angler, rod;
    [Header("자세")]
    [SerializeField] Sprite anglerIdle;
    [SerializeField] Sprite anglerPull, anglerHappy;

    Session session;

    public void Bind(Session session)
    {
        this.session = session;
        session.PhaseChanged += _ => Refresh();
        session.Changed += Refresh;
    }

    void Refresh()
    {
        var phase = session.Fishing.phase;
        angler.sprite = phase == Phase.Caught ? anglerHappy : phase == Phase.Fight ? anglerPull : anglerIdle;
        var item = session.Data.Rod(session.Save.rod);
        rod.sprite = phase == Phase.Fight ? item.pulled : item.sprite;
        rod.enabled = phase != Phase.Caught; // 낚은 자세는 낚싯대를 잡고 있지 않다
    }
}
