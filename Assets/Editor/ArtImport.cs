using System.IO;
using UnityEditor;
using UnityEngine;

/// Assets/Art에 새로 넣은 PNG를 픽셀 그림에 맞게 설정한다. 처음 한 번만이라 인스펙터에서 바꾼 값은 그대로 남는다.
/// 이름이 같고 _n으로 끝나는 그림은 노멀맵이다. 먼저 넣어 두면 본 그림에 저절로 붙는다.
public class ArtImport : AssetPostprocessor
{
    /// 모든 그림이 같은 크기의 픽셀을 쓴다.
    const int PixelsPerUnit = 16;

    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith("Assets/Art/") || !assetImporter.importSettingsMissing) return;
        var t = (TextureImporter)assetImporter;
        string name = Path.GetFileNameWithoutExtension(assetPath);
        bool normal = name.EndsWith("_n"), stretch = name.StartsWith("ui_");
        t.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Sprite;
        t.filterMode = FilterMode.Point;
        t.textureCompression = TextureImporterCompression.Uncompressed;
        t.mipmapEnabled = false;
        t.npotScale = TextureImporterNPOTScale.None;
        t.wrapMode = TextureWrapMode.Clamp;
        if (normal) return;

        var s = new TextureImporterSettings();
        t.ReadTextureSettings(s);
        s.spriteMode = (int)SpriteImportMode.Single;
        s.spritePixelsPerUnit = PixelsPerUnit;
        s.spriteMeshType = SpriteMeshType.FullRect;
        s.spriteAlignment = (int)SpriteAlignment.BottomLeft;
        // ui_ 로 시작하는 그림은 크기가 늘어나는 판이다. 창은 위쪽 14픽셀이 제목 줄이다.
        s.spriteBorder = !stretch ? Vector4.zero : name.StartsWith("ui_window") ? new Vector4(4, 4, 4, 15) : Vector4.one * 3;
        t.SetTextureSettings(s);
        t.isReadable = true; // 투명한 픽셀의 클릭 통과 판정에 쓴다

        var map = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath.Replace(".png", "_n.png"));
        if (map) t.secondarySpriteTextures = new[] { new SecondarySpriteTexture { name = "_NormalMap", texture = map } };
    }

    // 픽셀 글꼴의 가장자리가 흐려지지 않게 한다.
    void OnPreprocessAsset()
    {
        if (assetPath.StartsWith("Assets/Fonts/") && assetImporter.importSettingsMissing && assetImporter is TrueTypeFontImporter f)
            f.fontRenderingMode = FontRenderingMode.HintedRaster;
    }
}
