using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.LowLevel;

namespace PeakTextChatFix;

// 게임 폰트에 없는 글자(□)를 한글 폰트로 대신 그리게 하는 보조 모드.
// TextMeshPro의 "전역 대체 폰트" 목록 맨 뒤에 폰트를 추가할 뿐,
// PeakTextChat이나 게임 파일은 수정하지 않는다.
[BepInPlugin(Guid, "PeakTextChat_Fix", Version)]
public class PeakTextChatFixPlugin : BaseUnityPlugin
{
    public const string Guid = "com.calvinhbhan.peaktextchat_fix";
    public const string Version = "1.0.0";

    const string TestText = "안녕하세요";

    static ManualLogSource log;
    static List<TMP_FontAsset> fonts;

    void Awake()
    {
        log = Logger;
        SceneManager.sceneLoaded += OnSceneLoaded;
        log.LogInfo("PeakTextChat_Fix loaded");
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        try
        {
            Apply();
        }
        catch (Exception e)
        {
            log.LogError("Failed to register the Korean fallback font: " + e);
        }
    }

    static void Apply()
    {
        if (TMP_Settings.instance == null)
            return;

        if (fonts == null)
        {
            fonts = CreateFonts();
            if (fonts.Count == 0)
                log.LogError("No usable Korean font found. Put a Korean .ttf/.otf next to PeakTextChat_Fix.dll and restart.");
        }

        var fallbacks = TMP_Settings.fallbackFontAssets;
        if (fallbacks == null)
        {
            fallbacks = new List<TMP_FontAsset>();
            TMP_Settings.fallbackFontAssets = fallbacks;
        }
        foreach (var font in fonts)
        {
            if (!fallbacks.Contains(font))
            {
                fallbacks.Add(font);
                log.LogInfo("Korean fallback font registered");
            }
        }
    }

    // 모드 폴더에 직접 넣은 폰트(있다면)를 먼저, 그 뒤에 윈도우 기본 한글 폰트를 둔다.
    // 앞 폰트에 없는 글자는 뒤 폰트가 채운다.
    static List<TMP_FontAsset> CreateFonts()
    {
        EnsureShader();
        var result = new List<TMP_FontAsset>();

        foreach (string path in CustomFontFiles())
        {
            var font = FromFile(path);
            if (font != null)
                result.Add(font);
        }

        var systemFont = CreateSystemFont();
        if (systemFont != null)
            result.Add(systemFont);
        return result;
    }

    static TMP_FontAsset CreateSystemFont()
    {
        string winDir = Environment.GetEnvironmentVariable("WINDIR");
        if (string.IsNullOrEmpty(winDir))
            winDir = @"C:\Windows";
        foreach (string name in new[] { "malgun.ttf", "gulim.ttc", "batang.ttc" })
        {
            string path = Path.Combine(winDir, "Fonts", name);
            var font = File.Exists(path) ? FromFile(path) : null;
            if (font != null)
                return font;
        }

        foreach (string family in new[] { "Malgun Gothic", "Noto Sans CJK KR", "Noto Sans KR", "Gulim" })
        {
            var font = TryCreate(family, () => TMP_FontAsset.CreateFontAsset(family, "Regular", 60));
            if (font != null)
                return font;
        }
        return null;
    }

    static IEnumerable<string> CustomFontFiles()
    {
        string modDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        if (string.IsNullOrEmpty(modDir) || !Directory.Exists(modDir))
            return new string[0];
        return Directory.GetFiles(modDir)
            .Where(f => f.EndsWith(".ttf", StringComparison.OrdinalIgnoreCase)
                     || f.EndsWith(".otf", StringComparison.OrdinalIgnoreCase))
            .OrderBy(f => f, StringComparer.OrdinalIgnoreCase);
    }

    static TMP_FontAsset FromFile(string path)
    {
        return TryCreate(path, () => TMP_FontAsset.CreateFontAsset(
            path, 0, 60, 6, GlyphRenderMode.SDFAA, 2048, 2048));
    }

    static TMP_FontAsset TryCreate(string label, Func<TMP_FontAsset> create)
    {
        try
        {
            var font = create();
            if (font == null)
                return null;

            // 실제로 한글을 그릴 수 있는 폰트인지 확인한다.
            if (!font.TryAddCharacters(TestText, out string missing))
            {
                log.LogWarning($"Skipping '{label}': missing characters '{missing}'");
                return null;
            }

            font.name = "PeakTextChat_Fix Fallback";
            font.hideFlags = HideFlags.HideAndDontSave;
            log.LogInfo($"Using Korean font: {label}");
            return font;
        }
        catch (Exception e)
        {
            log.LogWarning($"Could not use '{label}': {e.Message}");
            return null;
        }
    }

    // 폰트 생성에 필요한 모바일 SDF 셰이더가 게임 빌드에서 빠져 있으면 일반 SDF 셰이더로 대신한다.
    static void EnsureShader()
    {
        if (Shader.Find("TextMeshPro/Mobile/Distance Field") != null)
            return;
        var shader = Shader.Find("TextMeshPro/Distance Field");
        var field = typeof(ShaderUtilities).GetField("k_ShaderRef_MobileSDF",
            BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
        if (shader != null && field != null)
            field.SetValue(null, shader);
        else
            log.LogWarning("TextMeshPro SDF shader was not found; font creation may fail");
    }
}
