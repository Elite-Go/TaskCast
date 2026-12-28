using UnityEngine;

/// 이정표가 여는 팝업 3개와 설정. 한 번에 하나만 열린다.
public class Popups : MonoBehaviour
{
    [Tooltip("아쿠아리움, 도감, 상점, 설정 순서. 설정은 맨 끝이어야 한다")] [SerializeField] Popup[] windows;

    Popup open;

    /// 놓은 소품의 좌표가 기준으로 삼는 수조 크기.
    public Vector2 TankSize => ((AquariumPopup)windows[0]).Size;

    public void Setup(Game game)
    {
        foreach (var w in windows)
        {
            w.gameObject.SetActive(false);
            w.Setup(game, Close);
        }
    }

    public void Toggle(int index) => Open(windows[index] == open ? null : windows[index]);
    public void Close() => Open(null);

    public void Refresh()
    {
        if (open) open.Refresh();
    }

    void Open(Popup next)
    {
        if (open) open.gameObject.SetActive(false);
        open = next;
        if (!open) return;
        open.gameObject.SetActive(true);
        open.Opened();
        open.Refresh();
    }
}
