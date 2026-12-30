using UnityEngine;

/// 선착장의 양동이. 담긴 양에 따라 그림이 바뀌고, 누르면 양동이 창이 열린다.
[RequireComponent(typeof(ClickArea), typeof(SpriteRenderer))]
public class BucketView : MonoBehaviour, IGameView
{
    [Tooltip("비었을 때, 물고기가 있을 때, 가득 찼을 때")] [SerializeField] Sprite[] bucketSprites;
    [SerializeField] Popup window;

    Session session;

    public void Bind(Session session)
    {
        this.session = session;
        GetComponent<ClickArea>().clicked = window.Toggle;
        session.Changed += Refresh;
        Refresh();
    }

    void Refresh() => GetComponent<SpriteRenderer>().sprite =
        bucketSprites[session.Save.kept.Count == 0 ? 0 : session.Save.HasRoom(session.Data) ? 1 : 2];
}
