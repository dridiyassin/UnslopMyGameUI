using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace UMGUI.EditorTools
{
    /// <summary>
    /// Marks drawn in code, no painted or generated art: a hand-drawn ring for a choice, the wash that fills it, the
    /// strokes that cross something out, a box drawn with four strokes (sliced, so it stretches round a key or stays
    /// small round a tick), the tick, a loop drawn round a chosen word, a line to write on, and a backdrop for a card's
    /// picture. Each mark is white with the ink in its alpha, so an Image's colour is the ink and one texture serves
    /// every colour. Written once into <see cref="Folder"/>; delete a file, or call <see cref="Remake"/>, to have it
    /// made again (Remake keeps the GUID, so every reference survives).
    ///
    /// For a hand medium (ink, chalk, pencil) keep the pen's taper and unevenness. For a crisp one (etched glass, a
    /// vector HUD) draw new marks with Pen(..., taper: 1) and Inked(..., unevenness: 0).
    /// </summary>
    public static class MarkTextures
    {
        /// <summary>Where the marks are written. Set it before the first Ensure.</summary>
        public static string Folder = "Assets/UI/Marks";

        public static string Ring => Folder + "/T_MarkRing.png";
        public static string Wash => Folder + "/T_MarkWash.png";
        public static string Cross => Folder + "/T_MarkCross.png";
        public static string Box => Folder + "/T_MarkBox.png";
        public static string Tick => Folder + "/T_MarkTick.png";
        public static string Loop => Folder + "/T_MarkLoop.png";
        public static string Line => Folder + "/T_MarkLine.png";
        public static string Backdrop => Folder + "/T_Backdrop.png";

        /// <summary>The box's corners: kept whole when it stretches.</summary>
        public const float BoxBorder = 18f;

        /// <summary>The backdrop behind a card's picture: lighter in the middle, darker at the edges, a faint grain.
        /// Dark wood by default; set both before the first Ensure for another medium (smoked glass, slate...).</summary>
        public static Color BackdropMiddle = new Color(0.2f, 0.155f, 0.115f), BackdropEdge = new Color(0.09f, 0.068f, 0.05f);

        /// <summary>Makes whichever marks are missing; returns how many it made.</summary>
        public static int Ensure()
        {
            EnsureFolder(Folder);
            int made = 0;
            made += Make(Backdrop, 128, 128, BackdropPixels);
            made += Make(Ring, 128, 128, RingPixels, true);
            made += Make(Wash, 128, 128, WashPixels, true);
            made += Make(Cross, 128, 128, CrossPixels, true);
            made += Make(Box, 64, 64, BoxPixels, true, Vector4.one * BoxBorder);
            made += Make(Tick, 64, 64, TickPixels, true);
            made += Make(Loop, 256, 96, LoopPixels, true);
            made += Make(Line, 512, 64, LinePixels, true);
            return made;
        }

        public static Sprite Load(string path) => AssetDatabase.LoadAssetAtPath<Sprite>(path);

        private static readonly HashSet<string> Remaking = new HashSet<string>();

        /// <summary>Makes these marks again over the old files, keeping their GUIDs (and so every reference to them).</summary>
        public static int Remake(params string[] paths)
        {
            Remaking.UnionWith(paths);
            try { return Ensure(); }
            finally { Remaking.Clear(); }
        }

        /// <summary>Writes one texture as a sprite. Mipmaps for a mark drawn much smaller than its texture, so its
        /// pen lines stay smooth; a border makes it a sliced sprite.</summary>
        public static int Make(string path, int width, int height, System.Func<int, int, Color[]> pixels, bool mipmaps = false,
            Vector4 border = default)
        {
            if (File.Exists(path) && !Remaking.Contains(path)) return 0;
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.SetPixels(pixels(width, height));
            texture.Apply();
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = mipmaps;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.spriteBorder = border;
            importer.SaveAndReimport();
            return 1;
        }

        // ------------------------------------------------------------------
        // The backdrop
        // ------------------------------------------------------------------

        private static Color[] BackdropPixels(int w, int h)
        {
            var result = new Color[w * h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float dx = (x + 0.5f) / w - 0.5f, dy = (y + 0.5f) / h - 0.5f;
                float d = Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy) / 0.7071f);
                Color c = Color.Lerp(BackdropMiddle, BackdropEdge, Smooth(0.05f, 1f, d));
                float grain = (Mathf.PerlinNoise(x / 3f, y / 40f) - 0.5f) * 0.025f;
                c.r += grain;
                c.g += grain * 0.8f;
                c.b += grain * 0.6f;
                c.a = 1f;
                result[y * w + x] = c;
            }
            return result;
        }

        // ------------------------------------------------------------------
        // Marks: white, the ink in the alpha
        // ------------------------------------------------------------------

        // A ring drawn by hand: a little out of round, the stroke thicker and thinner as it goes, the ink a little
        // uneven, and a thin second ring inside it, like a seal.
        private static Color[] RingPixels(int w, int h)
        {
            var result = new Color[w * h];
            float cx = w * 0.5f, cy = h * 0.5f, radius = w * 0.4f;
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float dx = x + 0.5f - cx, dy = y + 0.5f - cy;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float angle = Mathf.Atan2(dy, dx);
                float c = Mathf.Cos(angle), s = Mathf.Sin(angle);
                float wobble = (Mathf.PerlinNoise(c * 0.9f + 3.1f, s * 0.9f + 7.7f) - 0.5f) * 0.07f;
                float r = radius * (1f + wobble);
                float half = 3.4f + (Mathf.PerlinNoise(c * 1.6f + 11f, s * 1.6f + 5f) - 0.5f) * 3.2f;
                float main = Mathf.Clamp01(half - Mathf.Abs(d - r) + 0.5f);
                float innerR = radius * 0.78f * (1f + wobble * 0.6f);
                float innerHalf = 0.9f + Mathf.PerlinNoise(c * 2.2f + 21f, s * 2.2f + 2f) * 0.6f;
                float inner = Mathf.Clamp01(innerHalf - Mathf.Abs(d - innerR) + 0.5f) * 0.75f;
                float density = 0.82f + Mathf.PerlinNoise(x / 9f + 40f, y / 9f + 40f) * 0.18f;
                result[y * w + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(Mathf.Max(main, inner) * density));
            }
            return result;
        }

        // The current choice: the ring filled with a wash, a little uneven. Also the hover under a written word.
        private static Color[] WashPixels(int w, int h)
        {
            var result = new Color[w * h];
            float cx = w * 0.5f, cy = h * 0.5f, radius = w * 0.4f;
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float dx = x + 0.5f - cx, dy = y + 0.5f - cy;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float angle = Mathf.Atan2(dy, dx);
                float r = radius * (1f + (Mathf.PerlinNoise(Mathf.Cos(angle) * 0.9f + 3.1f, Mathf.Sin(angle) * 0.9f + 7.7f) - 0.5f) * 0.07f);
                float edge = Mathf.Clamp01((r - d) / 2f + 0.5f);
                float density = 0.8f + Mathf.PerlinNoise(x / 14f + 9f, y / 14f + 9f) * 0.2f;
                result[y * w + x] = new Color(1f, 1f, 1f, edge * density);
            }
            return result;
        }

        // Locked or damaged: crossed out with three quick strokes, thin at their ends.
        private static Color[] CrossPixels(int w, int h)
        {
            var result = new float[w * h];
            Vector2[,] strokes =
            {
                { new Vector2(0.2f, 0.38f), new Vector2(0.8f, 0.7f) },
                { new Vector2(0.17f, 0.52f), new Vector2(0.84f, 0.8f) },
                { new Vector2(0.24f, 0.24f), new Vector2(0.78f, 0.56f) }
            };
            for (int i = 0; i < strokes.GetLength(0); i++)
            {
                Vector2 from = strokes[i, 0] * w, to = strokes[i, 1] * w;
                Vector2 along = to - from;
                Vector2 across = new Vector2(-along.y, along.x).normalized;
                float bend = (i - 1) * 2.5f + 3f;
                for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    var p = new Vector2(x + 0.5f, y + 0.5f);
                    float u = Mathf.Clamp01(Vector2.Dot(p - from, along) / along.sqrMagnitude);
                    Vector2 onStroke = from + along * u + across * (Mathf.Sin(u * Mathf.PI) * bend);
                    float half = 3.6f * Mathf.Pow(Mathf.Sin(u * Mathf.PI), 0.6f);
                    float cover = Mathf.Clamp01(half - Vector2.Distance(p, onStroke) + 0.5f);
                    result[y * w + x] = Mathf.Max(result[y * w + x], cover);
                }
            }
            var pixels = new Color[w * h];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color(1f, 1f, 1f, result[i]);
            return pixels;
        }

        // A box drawn with four strokes that overshoot a little at the corners. Sliced: it stretches round a key.
        private static Color[] BoxPixels(int w, int h)
        {
            var cover = new float[w * h];
            Pen(cover, w, h, new[] { new Vector2(5f, 56.5f), new Vector2(32f, 57.5f), new Vector2(59.5f, 57f) }, 2.5f, 0.55f, 1f);
            Pen(cover, w, h, new[] { new Vector2(56.5f, 60f), new Vector2(57.5f, 32f), new Vector2(56.8f, 4.5f) }, 2.4f, 0.55f, 2f);
            Pen(cover, w, h, new[] { new Vector2(60f, 7.2f), new Vector2(32f, 6.2f), new Vector2(4.5f, 6.8f) }, 2.5f, 0.55f, 3f);
            Pen(cover, w, h, new[] { new Vector2(7.2f, 3.5f), new Vector2(6.4f, 32f), new Vector2(7.6f, 59.5f) }, 2.4f, 0.55f, 4f);
            return Inked(cover, w, h, 7f);
        }

        // A tick: a short stroke down, then a long one up and away, thickest where the pen turns.
        private static Color[] TickPixels(int w, int h)
        {
            var cover = new float[w * h];
            var path = new Vector2[24];
            for (int i = 0; i < path.Length; i++)
            {
                float t = i / (path.Length - 1f);
                path[i] = t < 0.3f
                    ? Vector2.Lerp(new Vector2(11f, 33f), new Vector2(25f, 13f), t / 0.3f)
                    : Vector2.Lerp(new Vector2(25f, 13f), new Vector2(55f, 55f), (t - 0.3f) / 0.7f) +
                      new Vector2(-1f, 1f) * (Mathf.Sin((t - 0.3f) / 0.7f * Mathf.PI) * 3f);
            }
            Pen(cover, w, h, path, 4.4f, 0.45f, 5f);
            return Inked(cover, w, h, 8f);
        }

        // A loop drawn round a word: a little more than once round, wider than tall, tilted, the end running past
        // the start and a touch inside it, as a pen circles something on a form.
        private static Color[] LoopPixels(int w, int h)
        {
            var cover = new float[w * h];
            var path = new Vector2[160];
            float cx = w * 0.5f, cy = h * 0.5f, rx = w * 0.45f, ry = h * 0.39f;
            float tilt = -3f * Mathf.Deg2Rad, start = 200f * Mathf.Deg2Rad, sweep = 372f * Mathf.Deg2Rad;
            for (int i = 0; i < path.Length; i++)
            {
                float t = i / (path.Length - 1f);
                float a = start + sweep * t;
                float shrink = 1f - 0.07f * t + (Mathf.PerlinNoise(t * 3f, 1.7f) - 0.5f) * 0.05f;
                var p = new Vector2(Mathf.Cos(a) * rx * shrink, Mathf.Sin(a) * ry * shrink);
                path[i] = new Vector2(cx + p.x * Mathf.Cos(tilt) - p.y * Mathf.Sin(tilt), cy + p.x * Mathf.Sin(tilt) + p.y * Mathf.Cos(tilt));
            }
            Pen(cover, w, h, path, 3f, 0.35f, 6f);
            return Inked(cover, w, h, 12f);
        }

        // A line to write on: one stroke near the bottom, not quite straight, lifting a little at its end.
        private static Color[] LinePixels(int w, int h)
        {
            var cover = new float[w * h];
            var path = new Vector2[40];
            for (int i = 0; i < path.Length; i++)
            {
                float t = i / (path.Length - 1f);
                path[i] = new Vector2(Mathf.Lerp(8f, w - 8f, t), 10f + Mathf.Sin(t * 5.3f) * 1.1f + t * t * 2.5f);
            }
            Pen(cover, w, h, path, 2.6f, 0.4f, 7f);
            return Inked(cover, w, h, 10f);
        }

        // ------------------------------------------------------------------
        // The pen
        // ------------------------------------------------------------------

        /// <summary>A pen stroke along a path (in pixels, y up) into cover: thickest along its middle, thinner at its
        /// ends (taper is how thick the ends stay, from 0 to 1; 1 for an even line), the pressure wandering a little
        /// as it goes. half is half the stroke's width.</summary>
        public static void Pen(float[] cover, int w, int h, Vector2[] path, float half, float taper, float seed)
        {
            float total = 0f;
            for (int i = 0; i < path.Length - 1; i++) total += Vector2.Distance(path[i], path[i + 1]);
            if (total <= 0f) return;
            float run = 0f;
            for (int i = 0; i < path.Length - 1; i++)
            {
                Vector2 a = path[i], b = path[i + 1], along = b - a;
                float length = along.magnitude;
                if (length < 1e-4f) continue;
                float reach = half + 2f;
                int x0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.x, b.x) - reach)), x1 = Mathf.Min(w - 1, Mathf.CeilToInt(Mathf.Max(a.x, b.x) + reach));
                int y0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.y, b.y) - reach)), y1 = Mathf.Min(h - 1, Mathf.CeilToInt(Mathf.Max(a.y, b.y) + reach));
                for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    var p = new Vector2(x + 0.5f, y + 0.5f);
                    float t = Mathf.Clamp01(Vector2.Dot(p - a, along) / (length * length));
                    float u = (run + t * length) / total;
                    float pressure = taper + (1f - taper) * Mathf.Pow(Mathf.Sin(u * Mathf.PI), 0.5f);
                    float width = half * pressure * (0.85f + 0.3f * Mathf.PerlinNoise(u * 5f + seed, seed * 1.3f));
                    float c = Mathf.Clamp01(width - Vector2.Distance(p, a + along * t) + 0.5f);
                    int index = y * w + x;
                    if (c > cover[index]) cover[index] = c;
                }
                run += length;
            }
        }

        /// <summary>White, the ink in the alpha. grain is the size of the unevenness in pixels; unevenness how much
        /// the ink thins (0.16 for a pen, 0 for a crisp line).</summary>
        public static Color[] Inked(float[] cover, int w, int h, float grain, float unevenness = 0.16f)
        {
            var pixels = new Color[w * h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float density = 1f - unevenness + Mathf.PerlinNoise(x / grain + 70f, y / grain + 70f) * unevenness;
                pixels[y * w + x] = new Color(1f, 1f, 1f, cover[y * w + x] * density);
            }
            return pixels;
        }

        // ------------------------------------------------------------------

        /// <summary>Layered Perlin noise, 0 to 1: for mottled surfaces (paper, rust, smoke).</summary>
        public static float Fbm(float x, float y, int octaves, float seed)
        {
            float sum = 0f, amplitude = 0.5f, total = 0f;
            for (int i = 0; i < octaves; i++)
            {
                sum += Mathf.PerlinNoise(x + seed, y + seed * 1.7f) * amplitude;
                total += amplitude;
                x *= 2.03f;
                y *= 2.03f;
                amplitude *= 0.5f;
            }
            return sum / total;
        }

        public static float Smooth(float from, float to, float value) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, value));

        private static void EnsureFolder(string folder)
        {
            if (AssetDatabase.IsValidFolder(folder)) return;
            string parent = Path.GetDirectoryName(folder)?.Replace('\\', '/');
            if (!string.IsNullOrEmpty(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(folder));
        }
    }
}
