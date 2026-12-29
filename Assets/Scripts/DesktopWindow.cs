using System;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

/// 투명, 테두리 없음, 항상 위, 포커스를 가져가지 않는 창. 에디터에서는 아무 일도 하지 않는다.
public static class DesktopWindow
{
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
    const int GWL_STYLE = -16, GWL_EXSTYLE = -20;
    const long WS_POPUP = 0x80000000, WS_VISIBLE = 0x10000000, WS_SYSMENU = 0x80000, WS_MINIMIZEBOX = 0x20000, WS_MINIMIZE = 0x20000000;
    const long EX_TOPMOST = 0x8, EX_TRANSPARENT = 0x20, EX_APPWINDOW = 0x40000, EX_LAYERED = 0x80000, EX_NOACTIVATE = 0x8000000;
    const uint SWP_NOACTIVATE = 0x10, SWP_FRAMECHANGED = 0x20;

    static IntPtr hwnd;
    static int left, width, height;
    static bool through, hidden;
    static float nextFullscreenCheck;

    public static int Left => left;
    /// 최소화했거나 전체 화면 앱 때문에 숨었으면 false.
    public static bool Visible => !hidden && !IsIconic(hwnd);

    public static void Open(int savedLeft, int w, int h)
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
        width = w;
        height = h;
        left = savedLeft;
        SetWindowLongPtr(hwnd, GWL_STYLE, (IntPtr)(WS_POPUP | WS_VISIBLE | WS_SYSMENU | WS_MINIMIZEBOX));
        // APPWINDOW: 작업 표시줄 단추가 숨긴 창의 복원과 종료를 맡는다.
        SetWindowLongPtr(hwnd, GWL_EXSTYLE, (IntPtr)(EX_LAYERED | EX_APPWINDOW | EX_NOACTIVATE));
        SetLayeredWindowAttributes(hwnd, 0, 255, 2);
        var all = new Margins { a = -1, b = -1, c = -1, d = -1 };
        DwmExtendFrameIntoClientArea(hwnd, ref all);
        Follow(w, w, SWP_FRAMECHANGED);
    }

    /// 화면 안에 들어와 있는 창의 왼쪽과 오른쪽 (창 안의 픽셀).
    public static (float left, float right) VisibleX { get; private set; } = (0, float.MaxValue);

    /// 작업 표시줄 위에 붙인다. 좌우의 빈 여백(픽셀)은 화면 밖으로 나가도 된다.
    public static void Follow(int emptyLeft, int emptyRight, uint flags = 0)
    {
        if (Time.unscaledTime >= nextFullscreenCheck)
        {
            nextFullscreenCheck = Time.unscaledTime + 0.5f;
            SHQueryUserNotificationState(out int state);
            bool fullscreen = state >= 2 && state <= 4;
            if (fullscreen != hidden) ShowWindow(hwnd, (hidden = fullscreen) ? 0 : 8);
        }
        if (IsIconic(hwnd)) return;
        var work = WorkArea(left);
        left = Mathf.Clamp(left, work.l - emptyLeft, Mathf.Max(work.l - emptyLeft, work.r - width + emptyRight));
        VisibleX = (work.l - left, work.r - left);
        int bottom = work.b;
        // 자동 숨김 작업 표시줄은 작업 영역에 반영되지 않으므로 실제 위치를 따라간다.
        if (GetWindowRect(FindWindow("Shell_TrayWnd", null), out var tray) && tray.Width > tray.Height
            && tray.l < work.r && tray.r > work.l && tray.t > work.b - work.Height / 2)
            bottom = Mathf.Min(bottom, tray.t);
        GetWindowRect(hwnd, out var now);
        bool topmost = ((long)GetWindowLongPtr(hwnd, GWL_EXSTYLE) & EX_TOPMOST) != 0;
        if (flags != 0 || !topmost || now.l != left || now.b != bottom || now.Width != width || now.Height != height)
            SetWindowPos(hwnd, (IntPtr)(-1), left, bottom - height, width, height, SWP_NOACTIVATE | flags);
    }

    public static void MoveBy(int dx) => left += dx;

    public static void Resize(int w, int h) => (width, height) = (w, h);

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

    static Rect4 WorkArea(int x)
    {
        // 창의 아래쪽 가운데가 있는 모니터를 고른다.
        GetWindowRect(hwnd, out var r);
        var info = new MonitorInfo { size = Marshal.SizeOf<MonitorInfo>() };
        GetMonitorInfo(MonitorFromPoint(new Point { x = x + width / 2, y = r.b - 1 }, 2), ref info);
        return info.work;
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
    [DllImport("user32.dll")] static extern bool SetLayeredWindowAttributes(IntPtr h, uint key, byte alpha, uint flags);
    [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int w, int hh, uint flags);
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out Rect4 r);
    [DllImport("user32.dll")] static extern bool GetCursorPos(out Point p);
    [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr h, int cmd);
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] static extern IntPtr MonitorFromPoint(Point p, uint flags);
    [DllImport("user32.dll", EntryPoint = "GetMonitorInfoW")] static extern bool GetMonitorInfo(IntPtr m, ref MonitorInfo i);
    [DllImport("dwmapi.dll")] static extern int DwmExtendFrameIntoClientArea(IntPtr h, ref Margins m);
    [DllImport("shell32.dll")] static extern int SHQueryUserNotificationState(out int state);
#else
    static int left;
    public static int Left => left;
    public static bool Visible => true;
    public static void Open(int savedLeft, int w, int h) => left = savedLeft;
    public static (float left, float right) VisibleX => (0, float.MaxValue);
    public static void Follow(int emptyLeft, int emptyRight) { }
    public static void MoveBy(int dx) => left += dx;
    public static void Resize(int w, int h) { }
    public static void Minimize() { }
    public static void SetClickThrough(bool on) { }
    public static Vector2 Cursor() => UnityEngine.InputSystem.Mouse.current?.position.ReadValue() ?? Vector2.zero;
#endif
}
