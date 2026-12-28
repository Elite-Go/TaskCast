using System;
using UnityEngine;
using UnityEngine.UI;

/// 팝업 하나. 틀과 배치는 씬에 있고, 코드는 내용만 채운다.
public abstract class Popup : MonoBehaviour
{
    [SerializeField] Button close;

    protected Game game;
    protected GameData Data => game.Data;
    protected SaveData Save => game.Save;

    public virtual void Setup(Game game, Action closed)
    {
        this.game = game;
        close.onClick.AddListener(() => closed());
    }

    /// 새로 열릴 때 한 번.
    public virtual void Opened() { }

    /// 상태가 바뀔 때마다 내용을 다시 채운다.
    public abstract void Refresh();
}
