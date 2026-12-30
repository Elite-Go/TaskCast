using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

/// 낚시터의 스프라이트가 마우스를 받게 한다. 그려진 픽셀만 받으므로 빈 곳의 클릭은 바탕화면으로 간다.
/// 마우스를 받을 스프라이트에는 PressArea, ClickArea, WindowHandle 중 하나를 붙인다.
[RequireComponent(typeof(Camera))]
public class SpriteRaycaster : BaseRaycaster
{
    readonly List<SpriteRenderer> sprites = new();
    Camera cam;

    public override Camera eventCamera => cam ? cam : cam = GetComponent<Camera>();

    protected override void Start()
    {
        base.Start();
        foreach (var s in FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include))
        {
            if (!s.TryGetComponent<IEventSystemHandler>(out _)) continue;
            if (s.sprite.texture.isReadable) sprites.Add(s);
            else Debug.LogWarning($"{s.name}: 그림이나 아틀라스의 Read/Write가 꺼져 있어 마우스를 받지 못합니다.", s.sprite.texture);
        }
    }

    public override void Raycast(PointerEventData data, List<RaycastResult> results)
    {
        var world = eventCamera.ScreenToWorldPoint(data.position);
        foreach (var s in sprites)
            if (s.enabled && s.gameObject.activeInHierarchy && Hit(s, world))
                results.Add(new RaycastResult { gameObject = s.gameObject, module = this, sortingOrder = s.sortingOrder, screenPosition = data.position, index = results.Count });
    }

    static bool Hit(SpriteRenderer s, Vector3 world)
    {
        var sprite = s.sprite;
        Vector2 p = (Vector2)s.transform.InverseTransformPoint(world) * sprite.pixelsPerUnit + sprite.pivot;
        var rect = sprite.textureRect; // 아틀라스 안의 자리
        if (p.x < 0 || p.y < 0 || p.x >= rect.width || p.y >= rect.height) return false;
        return sprite.texture.GetPixel((int)(rect.x + p.x), (int)(rect.y + p.y)).a > 0.5f;
    }
}
