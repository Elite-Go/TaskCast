using System;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

/// 모니터의 작업 영역을 덮는 창. 투명하고, 항상 위에 있고, 포커스를 가져가지 않는다. 에디터에서는 아무 일도 하지 않는다.
public static class DesktopWindow
{
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
    const int GWL_STYLE = -16, GWL_EXSTYLE = -20;
    const long WS_POPUP = 0x80000000, WS_VISIBLE = 0x10000000, WS_SYSMENU = 0x80000, WS_MINIMIZEBOX = 0x20000, WS_MINIMIZE = 0x20000000;
    const long EX_TOPMOST = 0x8, EX_TRANSPARENT = 0x20, EX_APPWINDOW = 0x40000, EX_LAYERED = 0x80000, EX_NOACTIVATE = 0x8000000;
    const uint SWP_NOACTIVATE = 0x10, SWP_FRAMECHANGED = 0x20;

    static IntPtr hwnd;
    static bool through, hidden, covered;
    static int state;
    static float nextFullscreenCheck;
    static uint reframe;

    /// 최소화했거나 전체 화면 앱 때문에 숨었으면 false.
    public static bool Visible => !hidden && !IsIconic(hwnd);

    /// 창이 덮은 영역. 모든 모니터를 합친 좌표이고 y는 아래로 갈수록 커진다.
    public static RectInt Area { get; private set; }
    /// 자동 숨김 작업 표시줄이 올라와 창의 아래쪽을 가린 높이.
    public static int Lift { get; private set; }
    public static int ScreenCursorX { get { GetCursorPos(out var p); return p.x; } }

    public static void Open()
    {
        var found = IntPtr.Zero;
        EnumThreadWindows(GetCurrentThreadId(), (h2, _) =>
        {
            var name = new StringBuilder(64);
            GetClassName(h2, name, 64);
            if (name.ToString() != "UnityWndClass") return true;
            found = h2;
            return false;
        }, IntPtr.Zero);
        hwnd = found;
        through = false;
        SetWindowLongPtr(hwnd, GWL_STYLE, (IntPtr)(WS_POPUP | WS_VISIBLE | WS_SYSMENU | WS_MINIMIZEBOX));
        // APPWINDOW: 작업 표시줄 단추가 숨긴 창의 복원과 종료를 맡는다.
        SetWindowLongPtr(hwnd, GWL_EXSTYLE, (IntPtr)(EX_LAYERED | EX_APPWINDOW | EX_NOACTIVATE));
        SetLayeredWindowAttributes(hwnd, 0, 255, 2);
        // 모니터를 덮는 창을 Windows가 전체 화면 앱으로 여겨 작업 표시줄을 내리지 않게 한다.
        SetProp(hwnd, "NonRudeHWND", (IntPtr)1);
        var all = new Margins { a = -1, b = -1, c = -1, d = -1 };
        DwmExtendFrameIntoClientArea(hwnd, ref all);
        reframe = SWP_FRAMECHANGED;
    }

    /// x가 있는 모니터를 덮는다. overFullscreen이면 영상 같은 전체 화면 위에도 남는다.
    public static void Follow(int x, bool overFullscreen)
    {
        // 바탕 화면도 모니터를 다 덮는 창이라, 누르면 전체 화면 앱처럼 보인다. 이때는 숨거나 작업 표시줄 밑으로 내려가지 않는다.
        var active = GetForegroundWindow();
        bool shell = IsShell(active);
        if (Time.unscaledTime >= nextFullscreenCheck)
        {
            nextFullscreenCheck = Time.unscaledTime + 0.5f;
            SHQueryUserNotificationState(out state);
            // 2 테두리 없는 전체 화면(브라우저 영상 등), 3 독점 전체 화면, 4 발표 모드
            bool hide = state >= (overFullscreen || shell ? 3 : 2) && state <= 4;
            if (hide != hidden) ShowWindow(hwnd, (hidden = hide) ? 0 : 8);
        }
        if (IsIconic(hwnd)) return;
        GetWindowRect(hwnd, out var now);
        var info = new MonitorInfo { size = Marshal.SizeOf<MonitorInfo>() };
        GetMonitorInfo(MonitorFromPoint(new Point { x = x, y = (now.t + now.b) / 2 }, 2), ref info);
        // 전체 화면 앱이 작업 표시줄을 가린 동안에는 화면 맨 아래까지 쓴다.
        bool wasCovered = covered;
        covered = overFullscreen && state == 2 && !shell && GetWindowRect(active, out var front)
            && front.l <= info.monitor.l && front.t <= info.monitor.t && front.r >= info.monitor.r && front.b >= info.monitor.b;
        var work = covered ? info.monitor : info.work;
        work.t++; // 모니터와 똑같은 크기면 전체 화면 앱으로 오인된다
        Area = new RectInt(work.l, work.t, work.Width, work.Height);
        // 자동 숨김 작업 표시줄은 작업 영역에 반영되지 않으므로 실제 위치를 본다. 창은 그대로 두고 낚시터만 올린다.
        bool tray = GetWindowRect(FindWindow("Shell_TrayWnd", null), out var bar) && bar.Width > bar.Height
            && bar.l < work.r && bar.r > work.l && bar.t > work.b - work.Height / 2 && !covered;
        Lift = tray ? Mathf.Max(0, work.b - bar.t) : 0;
        bool topmost = ((long)GetWindowLongPtr(hwnd, GWL_EXSTYLE) & EX_TOPMOST) != 0;
        if (reframe != 0 || !topmost || covered && !wasCovered || now.l != work.l || now.t != work.t || now.Width != work.Width || now.Height != work.Height)
            SetWindowPos(hwnd, (IntPtr)(-1), work.l, work.t, work.Width, work.Height, SWP_NOACTIVATE | reframe);
        reframe = 0;
    }

    /// 바탕 화면, 작업 표시줄, 작업 보기처럼 Windows 셸(탐색기)이 띄운 창인지.
    static bool IsShell(IntPtr h)
    {
        var desktop = GetShellWindow();
        if (desktop == IntPtr.Zero) return false;
        GetWindowThreadProcessId(desktop, out uint shell);
        GetWindowThreadProcessId(h, out uint owner);
        return owner == shell;
    }

    public static void Minimize() => ShowWindow(hwnd, 6);

    /// 켜면 클릭이 뒤 프로그램으로 간다.
    public static void SetClickThrough(bool on)
    {
        if (on == through) return;
        through = on;
        long ex = (long)GetWindowLongPtr(hwnd, GWL_EXSTYLE);
        SetWindowLongPtr(hwnd, GWL_EXSTYLE, (IntPtr)(on ? ex | EX_TRANSPARENT : ex & ~EX_TRANSPARENT));
    }

    /// 통과 상태의 창은 마우스 메시지를 받지 못하므로 커서 위치를 직접 읽는다.
    public static Vector2 Cursor()
    {
        GetCursorPos(out var p);
        GetWindowRect(hwnd, out var r);
        return new Vector2(p.x - r.l + 0.5f, r.b - p.y - 0.5f);
    }

    struct Point { public int x, y; }
    struct Margins { public int a, b, c, d; }
    struct Rect4 { public int l, t, r, b; public int Width => r - l; public int Height => b - t; }
    struct MonitorInfo { public int size; public Rect4 monitor, work; public uint flags; }
    delegate bool EnumProc(IntPtr h, IntPtr l);

    [DllImport("kernel32.dll")] static extern uint GetCurrentThreadId();
    [DllImport("user32.dll")] static extern bool EnumThreadWindows(uint thread, EnumProc f, IntPtr l);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder s, int max);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr FindWindow(string cls, string title);
    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")] static extern IntPtr SetWindowLongPtr(IntPtr h, int i, IntPtr v);
    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")] static extern IntPtr GetWindowLongPtr(IntPtr h, int i);
    [DllImport("user32.dll", EntryPoint = "SetPropW", CharSet = CharSet.Unicode)] static extern bool SetProp(IntPtr h, string name, IntPtr v);
    [DllImport("user32.dll")] static extern bool SetLayeredWindowAttributes(IntPtr h, uint key, byte alpha, uint flags);
    [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int w, int hh, uint flags);
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out Rect4 r);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern IntPtr GetShellWindow();
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint process);
    [DllImport("user32.dll")] static extern bool GetCursorPos(out Point p);
    [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr h, int cmd);
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] static extern IntPtr MonitorFromPoint(Point p, uint flags);
    [DllImport("user32.dll", EntryPoint = "GetMonitorInfoW")] static extern bool GetMonitorInfo(IntPtr m, ref MonitorInfo i);
    [DllImport("dwmapi.dll")] static extern int DwmExtendFrameIntoClientArea(IntPtr h, ref Margins m);
    [DllImport("shell32.dll")] static extern int SHQueryUserNotificationState(out int state);
#else
    public static bool Visible => true;
    public static RectInt Area => new(0, 0, Screen.width, Screen.height);
    public static int Lift => 0;
    public static int ScreenCursorX => (int)Cursor().x;
    public static void Open() { }
    public static void Follow(int x, bool overFullscreen) { }
    public static void Minimize() { }
    public static void SetClickThrough(bool on) { }
    public static Vector2 Cursor() => UnityEngine.InputSystem.Mouse.current?.position.ReadValue() ?? Vector2.zero;
#endif
}
