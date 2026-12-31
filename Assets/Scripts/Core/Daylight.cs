/// 시간대. 게임을 켠 뒤 흐른 시간으로 정한다.
public enum Daylight { Day, Dusk, Night }

public static class DaylightClock
{
    /// 개발자 모드에서 고른 시간대. 없으면 시간이 흐른다.
    public static Daylight? Forced;

    /// 하루를 1로 본 흐름. end까지 from에서 to로 바뀐다. 게임을 켜면 낮에서 시작한다.
    static readonly (float end, Daylight from, Daylight to)[] Course =
    {
        (0.35f, Daylight.Day, Daylight.Day),
        (0.55f, Daylight.Day, Daylight.Dusk),
        (0.60f, Daylight.Dusk, Daylight.Dusk),
        (0.70f, Daylight.Dusk, Daylight.Night),
        (0.88f, Daylight.Night, Daylight.Night),
        (1, Daylight.Night, Daylight.Day),
    };

    /// mix는 from(0)에서 to(1)로 얼마나 넘어갔는지. dayLength는 하루의 길이(초).
    public static (Daylight from, Daylight to, float mix) At(double seconds, float dayLength)
    {
        float t = (float)(seconds / dayLength % 1), start = 0;
        foreach (var (end, from, to) in Course)
        {
            if (t < end) return (from, to, (t - start) / (end - start));
            start = end;
        }
        return (Daylight.Day, Daylight.Day, 0); // 반올림으로 t가 1이 된 때
    }
}
