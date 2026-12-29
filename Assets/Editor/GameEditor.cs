using System.Linq;
using UnityEditor;
using UnityEngine;

/// Game 인스펙터 위쪽의 미리보기 단추. 재생하지 않고 화면을 바꿔 보며 고칠 수 있다.
/// 켜고 끈 상태가 씬에 저장돼도 게임은 시작할 때 모두 다시 정하므로 문제없다.
[CustomEditor(typeof(Game))]
public class GameEditor : Editor
{
    static readonly string[] Screens = { "기다림", "입질", "싸움", "낚은 카드", "양동이", "도감", "상점", "설정" };

    public override void OnInspectorGUI()
    {
        if (!Application.isPlaying)
        {
            EditorGUILayout.LabelField("미리보기", EditorStyles.boldLabel);
            int screen = GUILayout.SelectionGrid(-1, Screens, 4);
            if (screen >= 0) ShowScreen(screen);
            int time = GUILayout.SelectionGrid(-1, new[] { "낮", "해 질 녘", "밤" }, 3);
            if (time >= 0) ShowTime(time);

            EditorGUILayout.LabelField("고칠 곳 열기", EditorStyles.boldLabel);
            int open = GUILayout.SelectionGrid(-1, new[] { "물고기·낚싯대·가격", "그림 폴더", "소리 폴더", "반복되는 칸 (프리팹)", "시간대별 빛", "창과 HUD 그림" }, 2);
            if (open == 4) Selection.activeObject = ((SceneLight)Ref("lights")).gameObject;
            else if (open >= 0) Open(new[] { "Assets/GameData.asset", "Assets/Art/Pond", "Assets/Sound/bite.wav", "Assets/Prefabs/ShopCell.prefab", "", "Assets/Art/Window" }[open]);
            EditorGUILayout.Space();
        }
        DrawDefaultInspector();
    }

    static void Open(string path)
    {
        var asset = AssetDatabase.LoadMainAssetAtPath(path);
        Selection.activeObject = asset;
        EditorGUIUtility.PingObject(asset);
    }

    public void ShowScreen(int n)
    {
        bool fight = n == 2, caught = n == 3;
        Active(n == 1, "bite");
        Active(fight, "fight", "verdict", "damage", "gain", "linePull");
        Active(n == 1 || fight, "pondFish");
        Active(!fight && !caught, "line");
        Active(!caught, "bobber");
        Active(caught, "card");
        Active(false, "splashes");
        var windows = new SerializedObject(Ref("popups")).FindProperty("windows");
        for (int i = 0; i < windows.arraySize; i++) Active(windows.GetArrayElementAtIndex(i), n == 4 + i);
        Picture("angler", (Sprite)Ref(fight ? "anglerPull" : caught ? "anglerHappy" : "anglerIdle"));
        var rod = ((GameData)Ref("data")).rods[0];
        Picture("rod", fight ? rod.pulled : rod.sprite);
        ((SpriteRenderer)Ref("rod")).enabled = !caught;
    }

    public void ShowTime(int n)
    {
        var light = (SceneLight)Ref("lights");
        foreach (var o in light.GetComponentsInChildren<Component>(true)) Undo.RecordObject(o, "미리보기");
        light.Show((Daylight)n);
        EditorUtility.SetDirty(light.gameObject);
    }

    Object Ref(string field) => serializedObject.FindProperty(field).objectReferenceValue;

    void Picture(string image, Sprite sprite)
    {
        var i = (SpriteRenderer)Ref(image);
        Undo.RecordObject(i, "미리보기");
        i.sprite = sprite;
        EditorUtility.SetDirty(i);
    }

    void Active(bool on, params string[] fields)
    {
        foreach (var p in fields.Select(serializedObject.FindProperty))
            if (p.isArray)
                for (int i = 0; i < p.arraySize; i++) Active(p.GetArrayElementAtIndex(i), on);
            else Active(p, on);
    }

    static void Active(SerializedProperty p, bool on)
    {
        var o = p.objectReferenceValue;
        if (!o) return;
        var g = o as GameObject ? (GameObject)o : ((Component)o).gameObject;
        Undo.RecordObject(g, "미리보기");
        g.SetActive(on);
    }
}
