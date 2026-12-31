using System;
using System.Runtime.InteropServices;

/// Esc 키. 게임 창은 포커스를 받지 않으므로 키 상태를 직접 읽는다.
/// 마지막으로 만진 것이 게임일 때만 받고, 그동안에는 뒤 프로그램(전체 화면 영상 등)에 Esc가 가지 않게 한다.
public static class EscapeKey
{
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
    const int Escape = 0x1B;

    static bool armed, reserved, wasDown;
    static IntPtr front;

    /// 게임을 눌렀다.
    public static void Arm()
    {
        armed = true;
        front = GetForegroundWindow();
    }

    /// 매 프레임 부른다. onGame은 마우스가 게임 위에 있는지, wanted는 닫을 창이 있는지.
    public static bool Pressed(bool onGame, bool wanted)
    {
        armed = armed && GetForegroundWindow() == front && !TouchedElsewhere(onGame);
        bool listen = armed && wanted;
        if (listen != reserved)
        {
            reserved = listen;
            // 다른 프로그램이 이미 차지했으면 실패하지만, 키 상태는 읽을 수 있어 창은 닫힌다
            if (listen) RegisterHotKey(IntPtr.Zero, 1, 0x4000, Escape); // 0x4000: 누르고 있어도 한 번만
            else UnregisterHotKey(IntPtr.Zero, 1);
        }
        bool down = Down(Escape), pressed = down && !wasDown;
        wasDown = down;
        return listen && pressed;
    }

    /// 게임 밖을 누르거나 다른 키를 쳤으면 이제 뒤 프로그램을 쓰는 중이다.
    static bool TouchedElsewhere(bool onGame)
    {
        if (!onGame && (Down(1) || Down(2) || Down(4))) return true; // 마우스 왼쪽, 오른쪽, 가운데
        for (int key = 8; key < 0xE0; key++)
            if (key != Escape && Down(key)) return true;
        return false;
    }

    static bool Down(int key) => GetAsyncKeyState(key) < 0;

    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr h, int id, uint modifiers, uint key);
    [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr h, int id);
#else
    public static void Arm() { }
    public static bool Pressed(bool onGame, bool wanted) => wanted && UnityEngine.InputSystem.Keyboard.current?.escapeKey.wasPressedThisFrame == true;
#endif
}
