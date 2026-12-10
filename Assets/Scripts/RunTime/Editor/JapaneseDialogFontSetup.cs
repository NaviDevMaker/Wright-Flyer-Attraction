#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

[InitializeOnLoad]
static class JapaneseDialogFontSetup
{
    const string FontPath = "Assets/TextMesh Pro/Fonts/NotoSansJP-Regular.ttf";
    const string FontAssetPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/NotoSansJP SDF.asset";
    const string LiberationPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";

    static int _attempts;

    static JapaneseDialogFontSetup()
    {
        EditorApplication.delayCall += TrySetup;
    }

    static void TrySetup()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorApplication.delayCall += TrySetup;
            return;
        }

        if (!File.Exists(FontPath))
        {
            return;
        }

        Font font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
        if (font == null)
        {
            _attempts++;
            if (_attempts == 1)
            {
                AssetDatabase.ImportAsset(FontPath, ImportAssetOptions.ForceUpdate);
            }

            if (_attempts < 30)
            {
                EditorApplication.delayCall += TrySetup;
            }
            else
            {
                Debug.LogWarning("[JapaneseDialogFontSetup] Noto Sans JP を読み込めませんでした。");
            }

            return;
        }

        TMP_FontAsset fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);
        if (fontAsset == null)
        {
            fontAsset = CreateFontAsset(font);
        }

        if (fontAsset == null)
        {
            return;
        }

        bool changed = false;
        if (TMP_Settings.instance != null)
        {
            List<TMP_FontAsset> fallbacks = TMP_Settings.fallbackFontAssets;
            if (fallbacks == null)
            {
                fallbacks = new List<TMP_FontAsset>();
                TMP_Settings.fallbackFontAssets = fallbacks;
            }

            if (!fallbacks.Contains(fontAsset))
            {
                fallbacks.Add(fontAsset);
                EditorUtility.SetDirty(TMP_Settings.instance);
                changed = true;
            }
        }

        TMP_FontAsset liberation = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(LiberationPath);
        if (liberation != null)
        {
            if (liberation.fallbackFontAssetTable == null)
            {
                liberation.fallbackFontAssetTable = new List<TMP_FontAsset>();
            }

            if (!liberation.fallbackFontAssetTable.Contains(fontAsset))
            {
                liberation.fallbackFontAssetTable.Add(fontAsset);
                EditorUtility.SetDirty(liberation);
                changed = true;
            }
        }

        if (changed)
        {
            AssetDatabase.SaveAssets();
            Debug.Log("[JapaneseDialogFontSetup] ダイアログ用に Noto Sans JP をフォールバックへ追加しました。");
        }
    }

    static TMP_FontAsset CreateFontAsset(Font font)
    {
        FontEngine.InitializeFontEngine();
        TMP_FontAsset fontAsset = TMP_FontAsset.CreateFontAsset(
            font,
            90,
            9,
            GlyphRenderMode.SDFAA,
            1024,
            1024,
            AtlasPopulationMode.Dynamic,
            true);
        if (fontAsset == null)
        {
            Debug.LogWarning("[JapaneseDialogFontSetup] Noto Sans JP のフォントアセットを作成できませんでした。", font);
            return null;
        }

        fontAsset.name = "NotoSansJP SDF";
        AssetDatabase.CreateAsset(fontAsset, FontAssetPath);
        if (fontAsset.atlasTextures != null)
        {
            for (int i = 0; i < fontAsset.atlasTextures.Length; i++)
            {
                Texture2D texture = fontAsset.atlasTextures[i];
                if (texture != null)
                {
                    AssetDatabase.AddObjectToAsset(texture, fontAsset);
                }
            }
        }

        if (fontAsset.material != null)
        {
            AssetDatabase.AddObjectToAsset(fontAsset.material, fontAsset);
        }

        EditorUtility.SetDirty(fontAsset);
        AssetDatabase.SaveAssets();
        AssetDatabase.ImportAsset(FontAssetPath);
        return AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);
    }
}
#endif
