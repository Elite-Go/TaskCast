using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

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

    void Update() => Session.Tick();
}
