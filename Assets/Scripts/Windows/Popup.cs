using UnityEngine;
using UnityEngine.UI;

/// 메뉴 창 하나. 틀과 배치는 씬에 있고, 코드는 내용만 채운다.
/// 새 창은 이 클래스를 물려받아 Refresh만 쓰고, MenuBar에 단추와 짝지으면 된다.
[RequireComponent(typeof(Window))]
public abstract class Popup : MonoBehaviour, IGameView
{
    [SerializeField] Button close;

    bool placed;

    protected Session session { get; private set; }
    protected GameData Data => session.Data;
    protected SaveData Save => session.Save;

    public virtual void Bind(Session session)
    {
        this.session = session;
        gameObject.SetActive(false);
        close.onClick.AddListener(Toggle);
        session.Changed += RefreshIfOpen;
        // 싸움이 시작되면 고리를 가리지 않게 닫는다
        session.PhaseChanged += phase => { if (phase == Phase.Fight) gameObject.SetActive(false); };
    }

    public void Toggle()
    {
        gameObject.SetActive(!gameObject.activeSelf);
        if (!gameObject.activeSelf) return;
        // 처음에는 낚시터 옆에, 그 뒤로는 마지막에 둔 자리에 열린다
        if (!placed) GetComponent<Window>().PlaceNearPond();
        placed = true;
        transform.SetAsLastSibling();
        Opened();
        Refresh();
    }

    protected void RefreshIfOpen()
    {
        if (gameObject.activeSelf) Refresh();
    }

    /// 열릴 때마다 한 번.
    protected virtual void Opened() { }

    /// 열려 있는 동안 상태가 바뀔 때마다 내용을 다시 채운다.
    protected abstract void Refresh();
}
