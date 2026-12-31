using System;
using System.IO;
using UnityEngine;

/// 진행 중인 게임. 데이터, 저장, 낚시 규칙을 묶고 바뀐 것을 신호로 알린다. 화면이 어떻게 생겼는지는 모른다.
public class Session
{
    /// 바늘을 그린 뒤 화면에 보이기까지 걸리는 시간(초). 본 순간에 눌러도 그만큼 늦게 들어오므로 빼 준다.
    /// 화면을 찍어 잰 값 약 18ms에 모니터가 그리는 시간을 더했다.
    const double DisplayLag = 0.025;

    public readonly GameData Data;
    public readonly SaveData Save;
    public readonly Fishing Fishing;
    public readonly bool DevMode;

    /// 저장하지 못했을 때 다시 해 보는 간격(초).
    const double RetryTime = 2;

    readonly string path;
    /// 저장하지 못한 내용이 있으면 다시 저장할 시각.
    double? retryAt;
    Phase shown = (Phase)(-1);

    /// 낚시 단계가 바뀌었다. 시작할 때도 한 번 온다.
    public event Action<Phase> PhaseChanged;
    /// 저장할 내용(코인, 양동이, 강화, 월드, 설정)이 바뀌었다.
    public event Action Changed;
    /// 물고기를 팔거나 납품해 코인을 벌었다. 번 양이 함께 온다.
    public event Action<int> Earned;

    public Session(GameData data, string path, bool devMode)
    {
        Data = data;
        DevMode = devMode;
        this.path = path;
        Save = SaveData.Load(path, data);
        if (Save.FillOrders(Data, Random, Clock)) Write(); // 다시 켜도 같은 의뢰가 나오도록 바로 저장한다
        Fishing = new Fishing(data, Save, Random, Now);
        Fishing.Landed += () =>
        {
            Save.Land(Fishing.caught, DateTime.Now);
            if (Fishing.auto) Save.Stow(Data);
            Commit();
        };
    }

    static float Random() => UnityEngine.Random.value;

    public static double Now => Time.realtimeSinceStartupAsDouble;
    /// 게임을 껐다 켜도 이어지는 시각(UTC 초). 의뢰의 기다리는 시간에 쓴다.
    public static long Clock => DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    public WorldData World => Data.worlds[Save.world];
    /// 싸우는 중이거나 낚은 물고기를 정하기 전에는 월드를 옮길 수 없다.
    public bool CanTravel => Fishing.phase is not (Phase.Fight or Phase.Caught);

    /// 지금 알리는 변화가 플레이어가 누른 것이 아니라 시간이 지나 일어난 것이다. 이때는 소리를 내지 않는다.
    public bool Idle { get; private set; }

    public void Tick()
    {
        Idle = true;
        if (Now >= retryAt) Write();
        if (Save.FillOrders(Data, Random, Clock)) Commit();
        Fishing.Tick(Now);
        if (Fishing.phase == Phase.Caught && Now >= Fishing.until)
        {
            // 직접 낚은 것이므로 자리가 없어도 제값에 판다
            if (!Save.KeepPending(Data)) Save.SellPending(Data);
            Recast();
        }
        Idle = false;
        if (shown == Fishing.phase) return;
        shown = Fishing.phase;
        PhaseChanged?.Invoke(shown);
    }

    public void Click(double time) => Fishing.Click(time - DisplayLag);

    /// 저장하고 화면에 알린다. Save를 바꾼 뒤에는 이것을 부른다.
    public void Commit()
    {
        Write();
        Changed?.Invoke();
    }

    /// 백신이나 백업 프로그램이 파일을 잠깐 잡고 있어도 게임은 멈추지 않고, 조금 뒤에 다시 저장한다.
    public void Write()
    {
        try
        {
            Save.Write(path);
            retryAt = null;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            retryAt = Now + RetryTime;
            Debug.LogWarning($"저장하지 못해 {RetryTime}초 뒤에 다시 합니다: {e.Message}");
        }
    }

    public void SellPending()
    {
        int price = Save.Price(Data, Save.pending);
        Save.SellPending(Data);
        Earned?.Invoke(price);
        Recast();
    }

    public void SellKept(Catch c)
    {
        Save.SellKept(Data, c);
        Earned?.Invoke(Save.Price(Data, c));
        Commit();
    }

    public void KeepPending()
    {
        if (Save.KeepPending(Data)) Recast();
    }

    public void Deliver(Order order)
    {
        if (!Save.Deliver(Data, order, Clock)) return;
        Earned?.Invoke(Save.Reward(Data, order));
        Commit();
    }

    public void SwapOrder(Order order)
    {
        if (Save.SwapOrder(Data, order, Random, Clock)) Commit();
    }

    /// 싸우던 물고기를 놓아주고 바로 다시 던진다.
    public void GiveUp()
    {
        if (Fishing.phase == Phase.Fight) Fishing.Resolve(Now);
    }

    public void Travel(int world)
    {
        if (!CanTravel || world > Save.unlocked) return;
        Save.world = world;
        Recast();
    }

    /// 처음 상태로 되돌린다. 화면 크기, 소리, 자리 설정은 남긴다. 직전 저장은 옆에 따로 남긴다.
    public void Reset()
    {
        Save.Write(path + ".before-reset");
        Save.Reset(Data);
        Save.FillOrders(Data, Random, Clock);
        Recast();
    }

    void Recast()
    {
        Fishing.Resolve(Now);
        Commit();
    }
}
