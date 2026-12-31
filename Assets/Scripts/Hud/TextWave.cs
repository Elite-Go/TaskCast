using UnityEngine;
using UnityEngine.UI;

/// 글자가 왼쪽부터 차례로 한 번씩 튀어오른다. Play를 부를 때마다 한 번만 물결친다.
/// 외곽선이 글자를 따라가도록 인스펙터에서 Outline보다 위에 둔다.
[RequireComponent(typeof(Text))]
public class TextWave : BaseMeshEffect
{
    [Tooltip("튀어오르는 높이 (그림 픽셀)")] [SerializeField] float height = 4;
    [Tooltip("한 글자가 올랐다 내려오는 시간(초)")] [SerializeField] float hop = 0.35f;
    [Tooltip("다음 글자가 뒤따르는 간격(초)")] [SerializeField] float delay = 0.09f;

    float start = float.NegativeInfinity;
    bool playing;

    public void Play()
    {
        start = Time.time;
        playing = true;
        graphic.SetVerticesDirty();
    }

    void Update()
    {
        if (!playing) return;
        playing = Time.time - start < hop + delay * graphic.GetComponent<Text>().text.Length;
        graphic.SetVerticesDirty(); // 끝난 프레임에도 한 번 더 그려 제자리에 놓는다
    }

    public override void ModifyMesh(VertexHelper mesh)
    {
        if (!playing) return;
        UIVertex v = default;
        for (int i = 0; i < mesh.currentVertCount; i++)
        {
            // 글자마다 점이 네 개다
            float t = (Time.time - start - i / 4 * delay) / hop;
            if (t is <= 0 or >= 1) continue;
            mesh.PopulateUIVertex(ref v, i);
            v.position.y += Mathf.Round(height * Mathf.Sin(t * Mathf.PI));
            mesh.SetUIVertex(v, i);
        }
    }
}
