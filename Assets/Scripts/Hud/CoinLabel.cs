using UnityEngine;
using UnityEngine.UI;

/// 지금 가진 코인. 줄면 바로 바뀌고, 늘면 날아온 코인이 닿을 무렵부터 차오른다.
[RequireComponent(typeof(Text))]
public class CoinLabel : MonoBehaviour, IGameView
{
    [Tooltip("늘어난 뒤 숫자가 차오르기 시작할 때까지(초)")] [SerializeField] float wait = 0.6f;
    [Tooltip("숫자가 차오르는 시간(초)")] [SerializeField] float rollTime = 0.4f;

    SaveData save;
    int shown, from, target;
    float since;

    public void Bind(Session session)
    {
        save = session.Save;
        Show(target = save.coins);
    }

    // 닫혀 있던 창의 숫자는 열릴 때 맞춘다
    void OnEnable()
    {
        if (save != null) Show(target = save.coins);
    }

    void Update()
    {
        if (save.coins != target) (from, target, since) = (shown, save.coins, Time.unscaledTime);
        if (shown == target) return;
        float t = target < from ? 1 : Mathf.Clamp01((Time.unscaledTime - since - wait) / rollTime);
        Show(t == 1 ? target : from + (int)((target - from) * (double)t));
    }

    void Show(int coins)
    {
        shown = coins;
        GetComponent<Text>().text = coins.ToString("N0");
    }
}
