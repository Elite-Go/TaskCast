using UnityEditor;
using UnityEngine;

/// Resources/Art의 PNG는 모두 같은 설정으로 들어온다. 파일만 바꾸면 그림이 교체된다.
public class ArtImport : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith("Assets/Resources/Art/")) return;
        var t = (TextureImporter)assetImporter;
        t.textureType = TextureImporterType.Sprite;
        t.spriteImportMode = SpriteImportMode.Single;
        t.spritePixelsPerUnit = 100;
        t.filterMode = FilterMode.Point;
        t.textureCompression = TextureImporterCompression.Uncompressed;
        t.mipmapEnabled = false;
        t.npotScale = TextureImporterNPOTScale.None;
        t.isReadable = true; // 투명한 픽셀의 클릭 통과 판정에 쓴다
        // ui_ 로 시작하는 그림은 크기가 늘어나는 판이다.
        t.spriteBorder = System.IO.Path.GetFileName(assetPath).StartsWith("ui_") ? Vector4.one * 3 : Vector4.zero;
    }
}
