using System;
using UnityEngine;
using UnityEngine.UI;

/// 놀이 방법. 고른 항목이 말하는 자리를 빨간 느낌표가 가리킨다.
/// 안 읽은 항목이 남아 있으면 메뉴 단추 옆에도 느낌표가 떠 있다.
public class GuidePopup : Popup
{
    [Serializable]
    struct Topic
    {
        public string title;
        [TextArea] public string text;
        [Tooltip("느낌표의 아래 끝이 놓이는 자리. Hud 안의 좌표 (그림 픽셀)")] public Vector2 spot;
    }

    [Tooltip("저장 파일이 순서로 기억하므로 새 항목은 끝에 넣는다 (32개까지)")] [SerializeField] Topic[] topics;
    [Tooltip("항목 단추가 들어가는 곳")] [SerializeField] RectTransform list;
    [SerializeField] GuideCell cellPrefab;
    [SerializeField] Text body;
    [Header("빨간 느낌표")]
    [Tooltip("안 읽은 항목이 있을 때 메뉴 단추 옆에 뜬다")] [SerializeField] GuideMark menuMark;
    [Tooltip("고른 항목의 자리를 가리킨다")] [SerializeField] GuideMark spotMark;

    int picked;

    public override void Bind(Session session)
    {
        base.Bind(session);
        session.Changed += ShowMarks;
        // 싸우는 동안에는 고리를 가리지 않는다
        session.PhaseChanged += _ => ShowMarks();
        ShowMarks();
    }

    bool Read(int i) => (Save.guideRead & 1 << i) != 0;

    /// 다 읽었으면 -1.
    int FirstUnread()
    {
        for (int i = 0; i < topics.Length; i++)
            if (!Read(i)) return i;
        return -1;
    }

    /// 안 읽은 첫 항목을 편다. 다 읽었으면 마지막에 보던 것을 편다.
    protected override void Opened()
    {
        int unread = FirstUnread();
        if (unread >= 0) picked = unread;
        Save.guideRead |= 1 << picked;
        session.Write();
    }

    void Pick(int i)
    {
        picked = i;
        Save.guideRead |= 1 << i;
        session.Commit();
    }

    protected override void Refresh()
    {
        Ui.Clear(list);
        for (int i = 0; i < topics.Length; i++)
        {
            int n = i;
            Instantiate(cellPrefab, list).Show(topics[i].title, i == picked, !Read(i), () => Pick(n));
        }
        body.text = topics[picked].text;
        ShowMarks();
    }

    void OnDisable() => ShowMarks();

    void ShowMarks()
    {
        if (session == null || !menuMark || !spotMark) return; // 게임을 끄는 중에는 먼저 사라질 수 있다
        bool open = gameObject.activeSelf;
        menuMark.gameObject.SetActive(!open && FirstUnread() >= 0);
        spotMark.gameObject.SetActive(open && session.Fishing.phase != Phase.Fight);
        spotMark.Place(topics[picked].spot);
    }
}
