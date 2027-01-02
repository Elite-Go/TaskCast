using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

/// Game 인스펙터: 재생하지 않고 화면을 바꿔 보는 미리보기와, 고칠 곳으로 바로 가는 안내.
/// 미리보기로 켜고 끈 상태가 씬에 저장돼도 게임은 시작할 때 모두 다시 정하므로 문제없다.
[CustomEditor(typeof(Game))]
public class GameEditor : Editor
{
    static readonly string[] Phases = { "기다림", "입질", "싸움", "낚은 카드" };

    /// 무엇을 고치려면 어디를 여는지. 부품은 형식으로, 에셋과 폴더는 경로로 적는다.
    static readonly (string what, string hint, Type part, string path)[] Guide =
    {
        ("월드·물고기", "월드마다 물고기의 체력·가격·그림, 해금 가격", typeof(WorldData), "Assets/Data/Worlds"),
        ("강화·낚싯대·보상", "단계별 수치와 값, 낚싯대 그림, 도감 테두리의 횟수", typeof(GameData), "Assets/Data/GameData.asset"),
        ("낚시꾼", "자세 그림, 낚싯대 자리", typeof(AnglerView), null),
        ("연못", "찌, 줄, 물고기 그림자, 물 튐, 말풍선", typeof(PondView), null),
        ("양동이 (선착장)", "담긴 양에 따른 그림", typeof(BucketView), null),
        ("싸움 HUD", "고리, 체력, 시간, 판정 글자, 튀는 피해 숫자, 포기 깃발", typeof(FightHud), null),
        ("메뉴", "오른쪽 아래 단추, 펼쳐지는 항목과 창의 짝", typeof(MenuBar), null),
        ("코인 숫자", "낚시터의 코인. 숫자가 차오르는 시간", typeof(CoinLabel), null),
        ("코인 효과", "팔거나 납품할 때 퍼졌다 모이는 코인", typeof(CoinBurst), null),
        ("축하 효과", "월드를 해금할 때 지도의 섬 뒤에서 터지는 색종이", typeof(Confetti), null),
        ("이동 효과", "월드를 옮길 때 지나가는 뾰족한 물결", typeof(WorldWipe), null),
        ("지도 창", "월드 칸의 자리, 올리고 고를 때의 효과", typeof(MapPopup), null),
        ("상점 창", "상품 목록의 배치", typeof(ShopPopup), null),
        ("의뢰 창", "의뢰 카드의 배치. 보상 배수와 기다리는 시간은 강화·낚싯대·보상에", typeof(OrderPopup), null),
        ("도감 창", "월드 탭, 물고기 칸, 기록", typeof(DexPopup), null),
        ("양동이 창", "보관 칸, 고른 물고기 정보", typeof(BucketPopup), null),
        ("설정 창", "크기, 소리, 초기화, 종료", typeof(SettingsPopup), null),
        ("가이드 창", "항목의 제목과 설명, 빨간 느낌표가 가리키는 자리", typeof(GuidePopup), null),
        ("개발자 창", "시험용 기능", typeof(DevPopup), null),
        ("낚은 카드", "낚았을 때 뜨는 창", typeof(CatchCard), null),
        ("조명", "시간대별 해, 등불, 전체 빛", typeof(SceneLight), null),
        ("떠다니는 것", "반딧불이, 물방울, 눈, 반짝이의 움직임. 종류와 수는 월드·물고기에", typeof(MoodView), null),
        ("소리", "일마다 나는 효과음, 단추 소리, 배경음, 크기", typeof(GameSound), null),
        ("화면 배치", "낚시터의 자리와 크기", typeof(ScreenLayout), null),
        ("반복되는 칸", "상점·의뢰·도감·양동이·가이드·개발자 창의 한 칸 (프리팹)", null, "Assets/Prefabs"),
    };

    static readonly (string label, string path)[] Folders =
    {
        ("그림", "Assets/Art"), ("소리", "Assets/Sound"), ("데이터", "Assets/Data"), ("프리팹", "Assets/Prefabs"), ("코드", "Assets/Scripts"),
    };

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        if (Application.isPlaying) return;

        Title("미리보기");
        int phase = GUILayout.SelectionGrid(-1, Phases, 4);
        if (phase >= 0) ShowPhase(phase);
        var popups = All<Popup>().OrderBy(p => p.name).ToArray();
        int popup = GUILayout.SelectionGrid(-1, popups.Select(p => p.name).ToArray(), 4);
        if (popup >= 0) ShowPopup(popups[popup]);
        int time = GUILayout.SelectionGrid(-1, new[] { "낮", "해 질 녘", "밤" }, 3);
        if (time >= 0) ShowTime((Daylight)time);
        var worlds = ((GameData)serializedObject.FindProperty("data").objectReferenceValue).worlds;
        int world = GUILayout.SelectionGrid(-1, worlds.Select(w => w.title).ToArray(), 4);
        if (world >= 0) ShowWorld(worlds[world]);

        Title("무엇을 고칠까요?");
        foreach (var (what, hint, part, path) in Guide)
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button(what, GUILayout.Width(110))) Open(path != null ? Asset(path) : All<MonoBehaviour>().First(part.IsInstanceOfType).gameObject);
                EditorGUILayout.LabelField(hint, EditorStyles.miniLabel, GUILayout.MinWidth(60));
                using (new EditorGUI.DisabledScope(part == null))
                    if (GUILayout.Button("코드", GUILayout.Width(40))) AssetDatabase.OpenAsset(Script(part));
            }

        Title("폴더");
        int folder = GUILayout.SelectionGrid(-1, Folders.Select(f => f.label).ToArray(), Folders.Length);
        if (folder >= 0) Open(Asset(Folders[folder].path));
    }

    static void Title(string text)
    {
        EditorGUILayout.Space();
        EditorGUILayout.LabelField(text, EditorStyles.boldLabel);
    }

    static T[] All<T>() where T : Object => FindObjectsByType<T>(FindObjectsInactive.Include);

    static Object Asset(string path) => AssetDatabase.LoadMainAssetAtPath(path);

    public static Object Script(Type type) => AssetDatabase.FindAssets(type.Name + " t:MonoScript", new[] { "Assets/Scripts" })
        .Select(g => AssetDatabase.LoadAssetAtPath<MonoScript>(AssetDatabase.GUIDToAssetPath(g))).First(s => s.name == type.Name);

    static void Open(Object target)
    {
        Selection.activeObject = target;
        EditorGUIUtility.PingObject(target);
    }

    // ---- 미리보기

    public void ShowPhase(int n)
    {
        bool fight = n == 2, caught = n == 3;
        var pond = new SerializedObject(All<PondView>()[0]);
        Active(pond, n == 1, "bite");
        Active(pond, fight, "linePull");
        Active(pond, n == 1 || fight, "pondFish");
        Active(pond, !fight && !caught, "line");
        Active(pond, !caught, "bobber");
        Active(pond, false, "splashes");
        Active(new SerializedObject(All<FightHud>()[0]), fight, "fight", "verdict", "autoWord", "damage", "giveUp");
        SetActive(All<CatchCard>()[0].gameObject, caught);
        ShowPopup(null);

        var view = new SerializedObject(All<AnglerView>()[0]);
        Picture(view, "angler", (Sprite)view.FindProperty(fight ? "anglerPull" : caught ? "anglerHappy" : "anglerIdle").objectReferenceValue, true);
        var rod = ((GameData)serializedObject.FindProperty("data").objectReferenceValue).rods[0];
        Picture(view, "rod", fight ? rod.pulled : rod.sprite, !caught);
    }

    public void ShowPopup(Popup shown)
    {
        foreach (var p in All<Popup>()) SetActive(p.gameObject, p == shown);
    }

    public void ShowTime(Daylight time) => Change(All<SceneLight>()[0], v => v.Show(time));
    public void ShowWorld(WorldData world) => Change(All<WorldView>()[0], v => v.Show(world));

    static void Change<T>(T view, Action<T> act) where T : Component
    {
        var parts = view.GetComponentsInChildren<Component>(true);
        foreach (var o in parts) Undo.RecordObject(o, "미리보기");
        act(view);
        foreach (var o in parts) EditorUtility.SetDirty(o);
    }

    static void Picture(SerializedObject view, string field, Sprite sprite, bool on)
    {
        var i = (SpriteRenderer)view.FindProperty(field).objectReferenceValue;
        Undo.RecordObject(i, "미리보기");
        i.sprite = sprite;
        i.enabled = on;
        EditorUtility.SetDirty(i);
    }

    static void Active(SerializedObject view, bool on, params string[] fields)
    {
        foreach (var p in fields.Select(view.FindProperty))
            if (p.isArray)
                for (int i = 0; i < p.arraySize; i++) SetActive(p.GetArrayElementAtIndex(i).objectReferenceValue, on);
            else SetActive(p.objectReferenceValue, on);
    }

    static void SetActive(Object o, bool on)
    {
        if (!o) return;
        var g = o as GameObject ? (GameObject)o : ((Component)o).gameObject;
        Undo.RecordObject(g, "미리보기");
        g.SetActive(on);
    }
}
