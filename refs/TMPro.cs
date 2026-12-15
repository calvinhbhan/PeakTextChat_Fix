// Compile-time declarations only. The game's own Unity.TextMeshPro.dll is used at runtime,
// so this project is never shipped with the mod.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace TMPro
{
    public abstract class TMP_Asset : ScriptableObject { }

    public class TMP_FontAsset : TMP_Asset
    {
        public static TMP_FontAsset CreateFontAsset(string fontFilePath, int faceIndex, int samplingPointSize, int atlasPadding, GlyphRenderMode renderMode, int atlasWidth, int atlasHeight) => null;
        public static TMP_FontAsset CreateFontAsset(string familyName, string styleName, int pointSize = 90) => null;
        public bool TryAddCharacters(string characters, out string missingCharacters, bool includeFontFeatures = false)
        {
            missingCharacters = "";
            return true;
        }
    }

    public class TMP_Settings : ScriptableObject
    {
        public static TMP_Settings instance => null;
        public static List<TMP_FontAsset> fallbackFontAssets { get; set; }
    }

    public static class ShaderUtilities { }
}
