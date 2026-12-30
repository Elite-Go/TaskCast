using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

/// 게임의 시작점. 저장을 읽어 Session을 만들고 씬의 부품(IGameView)에 나눠 준다.
/// 화면이나 소리를 바꾸려면 이 코드가 아니라 각 부품을 고친다. 어디에 있는지는 이 컴포넌트의 인스펙터에 나온다.
[DefaultExecutionOrder(-50)]
public class Game : MonoBehaviour
{
    [Tooltip("월드, 강화, 낚싯대의 목록과 수치")] [SerializeField] GameData data;
    [Tooltip("켜면 빌드한 게임의 설정 창에도 개발자 모드가 나온다. 에디터에서는 늘 나온다")] [SerializeField] bool devModeInBuild;

    public Session Session { get; private set; }

    void Awake()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
        string path = Path.Combine(Application.persistentDataPath, Application.isEditor ? "save-editor.json" : "save.json");
        Session = new Session(data, path, devModeInBuild || Application.isEditor);
        new GameObject("EventSystem", typeof(EventSystem)).AddComponent<Pointer>();
        foreach (var view in FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include).OfType<IGameView>()) view.Bind(Session);
    }

    void Update()
    {
        Session.Tick();
        // 바늘이 돌거나 무언가를 끌 때만 60번 그리고, 나머지는 절반만 그려 GPU를 아낀다. 입력과 판정은 늘 60번 처리한다.
        bool smooth = Session.Fishing.phase == Phase.Fight || Mouse.current?.leftButton.isPressed == true;
        OnDemandRendering.renderFrameInterval = smooth ? 1 : 2;
    }
}
