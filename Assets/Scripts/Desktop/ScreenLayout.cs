using UnityEngine;
using UnityEngine.UI;

/// 낚시터와 HUD를 모니터의 어디에 얼마나 크게 놓을지 정한다.
/// 게임 창은 모니터 전체를 덮는 투명한 창이고, 낚시터는 그 아래쪽 한 부분만 쓴다.
[DefaultExecutionOrder(-60)]
public class ScreenLayout : MonoBehaviour, IGameView
{
    /// 낚시터를 그리는 크기 (그림 픽셀). 카메라는 이만큼만 그려서, 창이 커져도 조명 계산은 늘지 않는다.
    const int PondWidth = 140, ViewHeight = 96;
    /// 크기를 고를 때 화면에 들어가야 하는 높이. 가장 큰 창이 낚시터 위에 놓이는 높이다.
    const int NeededHeight = 240;
    /// 저장 파일의 자리(windowLeft)는 낚시터 왼쪽으로 이만큼 떨어진 곳을 가리킨다.
    const int SavedMargin = 110;

    [SerializeField] Camera pondCamera;
    [SerializeField] CanvasScaler scaler;
    [Tooltip("낚시터를 따라다니는 UI. 씬에 놓인 높이만큼 아래에 손잡이 띠가 보인다")] [SerializeField] RectTransform hud;

    Session session;
    Vector2 hudHome;
    (int x, int y, int zoom, int width, int height) shown;

    /// 화면 크기 1~3. 그림 한 픽셀은 화면에서 이보다 하나 큰 정수 픽셀이 된다.
    public int Scale { get; private set; }
    int Zoom => Scale + 1;
    /// 모든 모니터를 합친 좌표에서 낚시터의 왼쪽.
    public int PondLeft { get; private set; }
    /// 씬에 놓인 자리에서 낚시터가 옮겨 간 거리 (그림 픽셀).
    public Vector2 Shift => hud.anchoredPosition - hudHome;

    public void Bind(Session session)
    {
        this.session = session;
        hudHome = hud.anchoredPosition;
        int saved = session.Save.scale;
        DesktopWindow.Open();
        Scale = saved > 0 && Fits(saved) ? saved : Fits(2) ? 2 : 1;
        MoveTo(session.Save.windowLeft + SavedMargin * Zoom);
    }

    void Update() => MoveTo(PondLeft);

    public void MoveTo(int left)
    {
        DesktopWindow.Follow(left + PondWidth * Zoom / 2, session.Save.overFullscreen);
        var area = DesktopWindow.Area;
        PondLeft = Mathf.Clamp(left, area.xMin, Mathf.Max(area.xMin, area.xMax - PondWidth * Zoom));
        session.Save.windowLeft = PondLeft - SavedMargin * Zoom;

        var now = (PondLeft - area.xMin, DesktopWindow.Lift, Zoom, Screen.width, Screen.height);
        if (now == shown) return;
        shown = now;
        scaler.scaleFactor = scaler.GetComponent<Canvas>().scaleFactor = Zoom;
        hud.anchoredPosition = new Vector2(now.Item1, now.Lift) / Zoom + Vector2.up * hudHome.y;
        pondCamera.pixelRect = new Rect(now.Item1, now.Lift, PondWidth * Zoom, ViewHeight * Zoom);
    }

    public void Save() => session.Write();

    /// 화면보다 큰 크기는 고를 수 없다.
    public bool Fits(int scale) => NeededHeight * (scale + 1) <= Screen.currentResolution.height;

    public void SetScale(int scale)
    {
        // 낚시터의 오른쪽 끝을 제자리에 둔다
        int left = PondLeft + PondWidth * (Scale - scale);
        session.Save.scale = Scale = scale;
        MoveTo(left);
        session.Commit();
    }
}
