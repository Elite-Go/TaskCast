using System;

/// 시간대. PC 시각으로 정한다.
public enum Daylight { Day, Dusk, Night }

public static class DaylightClock
{
    /// 시험용: 실행 인자 "-hour 22"를 주면 시계 대신 그 시각을 쓴다.
    static readonly int fixedHour = Argument();

    /// 개발자 모드에서 고른 시간대. 없으면 시계를 따른다.
    public static Daylight? Forced;

    public static Daylight Now => Forced ?? At(fixedHour >= 0 ? fixedHour : DateTime.Now.Hour);

    /// 낮 6~17시, 해 질 녘 17~19시, 밤 19~6시.
    public static Daylight At(int hour) => hour is < 6 or >= 19 ? Daylight.Night : hour >= 17 ? Daylight.Dusk : Daylight.Day;

    static int Argument()
    {
        var a = Environment.GetCommandLineArgs();
        int i = Array.IndexOf(a, "-hour");
        return i >= 0 && i + 1 < a.Length && int.TryParse(a[i + 1], out int hour) ? hour : -1;
    }
}
