using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace UMGUI.EditorTools
{
    /// <summary>
    /// The two heavier presets of a TextMeshPro font, so bold is a weight of the game's own font rather than TMP's
    /// synthetic Bold style: "- Bold" (the face dilated, for dark words on light surfaces and button labels) and
    /// "- Bold Shadow" (the same with a soft drop shadow, for light words on dark cards). They sit next to the font
    /// asset. If a skin applier resets font materials, add both to its keep-list.
    /// </summary>
    public static class BoldFontPresets
    {
        /// <summary>How much heavier the bold face is. 0.22 reads as bold without filling the counters.</summary>
        public const float Dilate = 0.22f;

        public static string BoldPath(string fontPath) => Strip(fontPath) + " - Bold.mat";
        public static string BoldShadowPath(string fontPath) => Strip(fontPath) + " - Bold Shadow.mat";

        public static Material Bold(string fontPath) => AssetDatabase.LoadAssetAtPath<Material>(BoldPath(fontPath));
        public static Material BoldShadow(string fontPath) => AssetDatabase.LoadAssetAtPath<Material>(BoldShadowPath(fontPath));

        /// <summary>Makes whichever preset is missing; returns how many it made.</summary>
        public static int Ensure(string fontPath)
        {
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(fontPath);
            if (font == null || font.material == null) return 0;
            int made = 0;
            string boldPath = BoldPath(fontPath);
            if (AssetDatabase.LoadAssetAtPath<Material>(boldPath) == null)
            {
                var bold = new Material(font.material) { name = Path.GetFileNameWithoutExtension(boldPath) };
                bold.SetFloat("_FaceDilate", Dilate);
                AssetDatabase.CreateAsset(bold, boldPath);
                made++;
            }
            string shadowPath = BoldShadowPath(fontPath);
            if (AssetDatabase.LoadAssetAtPath<Material>(shadowPath) == null)
            {
                var shadow = new Material(font.material) { name = Path.GetFileNameWithoutExtension(shadowPath) };
                shadow.EnableKeyword("UNDERLAY_ON");
                shadow.SetColor("_UnderlayColor", new Color(0f, 0f, 0f, 0.7f));
                shadow.SetFloat("_UnderlayOffsetX", 0.4f);
                shadow.SetFloat("_UnderlayOffsetY", -0.45f);
                shadow.SetFloat("_UnderlayDilate", 0.4f);
                shadow.SetFloat("_UnderlaySoftness", 0.35f);
                shadow.SetFloat("_FaceDilate", Dilate);
                AssetDatabase.CreateAsset(shadow, shadowPath);
                made++;
            }
            if (made > 0) AssetDatabase.SaveAssets();
            return made;
        }

        [MenuItem("Assets/UMGUI/Make Bold Font Presets")]
        private static void MakeForSelection()
        {
            string path = AssetDatabase.GetAssetPath(Selection.activeObject);
            Debug.Log($"[UMGUI] {Ensure(path)} bold preset(s) made for {path}");
        }

        [MenuItem("Assets/UMGUI/Make Bold Font Presets", true)]
        private static bool CanMakeForSelection() => Selection.activeObject is TMP_FontAsset;

        private static string Strip(string path)
        {
            string folder = Path.GetDirectoryName(path)?.Replace('\\', '/');
            string name = Path.GetFileNameWithoutExtension(path);
            return string.IsNullOrEmpty(folder) ? name : folder + "/" + name;
        }
    }
}
