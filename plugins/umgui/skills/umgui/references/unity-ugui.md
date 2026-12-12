# Unity uGUI and TextMeshPro: building blocks

The pieces every Unity deslop is built from, with a save and load window as the worked example. Names in angle
brackets (`<Project>`, `<What>`) are yours to fill in. When the project already has its own version of a piece (a
rect helper, a label helper, a texture generator), use the project's and read it first.

Contents:
1. Find the pieces the project already has
2. The installer skeleton
3. Restyle once, settle every run, switch off
4. The card and the shelf
5. Words: bold presets and inks
6. A mark drawn in code
7. A window that fits
8. Runtime code: a view that is a card when it can be
9. The test class: made-up data, checks, a capture
10. Running a capture
11. Recording the change
12. Unity gotchas

## 1. Find the pieces the project already has

Before writing anything, look for (grep class names, `[MenuItem(` paths, and `LoadPrefabContents`):

| Piece | What to look for |
| --- | --- |
| UI prefab builder or "Build All" menu | where your installer gets hooked, and in what order the others run |
| Skin applier or theme pass | what it styles by name or sprite; whether it has a keep-list for materials or sprites |
| Polish pass | what it snaps (paper colours, quiet rows, slot colours), and its tests |
| Rect, paint and layout helpers | `NewRect`, `Stretch`, `Paint`, `SetLayout`-style helpers |
| Label helper | how the project makes a TMP label with its default font and material |
| Texture generator | procedural paper, wood, noise; where generated textures live |
| Font setup | the main TMP font asset and any material presets |
| Sprite atlas | the plate, slot and frame sprites the team made |
| Currency formatting | the function that writes money with the game's mark |
| PlayMode tests | which suites open the screen, and how they load a scene |

If a piece is missing, the drop-ins in `assets/unity/` cover the layout and texture ones. Write small helpers for the
rest inside the installer.

## 2. The installer skeleton

One static class per change, in an Editor folder, named `<What>Installer`. Its doc comment says, in the user's
words, what the screen becomes.

```csharp
public static class WhatInstaller
{
    public const string PanelPath = "Assets/<Project>/UI/Prefabs/What.prefab";
    private const string AtlasPath = "Assets/<Project>/UI/<Atlas>.png";

    // Every size a named constant: the tests and the doc quote them.
    public const float CardWidth = 296f, CardPadding = 10f /* ... */;

    [MenuItem("Tools/<Project>/UI/<What It Does>")]
    public static void InstallMenu() => Debug.Log("[UI] <What it does>:\n  " + Install());

    public static string Install()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return "Leave play mode first.";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(PanelPath) == null) return $"{PanelPath} not found";
        var log = new List<string>();
        GameObject root = PrefabUtility.LoadPrefabContents(PanelPath);
        try
        {
            Convert(root, log);
            if (log.Count > 0) PrefabUtility.SaveAsPrefabAsset(root, PanelPath);   // untouched prefabs stay untouched
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
        AssetDatabase.SaveAssets();
        return log.Count > 0 ? string.Join("\n  ", log) : "nothing left to do";
    }

    /// <summary>On a root: the prefab's, or one a builder has just made.</summary>
    public static void Convert(GameObject root, List<string> log)
    {
        var panel = root.GetComponentInChildren<WhatPanel>(true);
        if (panel == null) return;
        if (MarkTextures.Ensure() > 0) log.Add("Textures: the marks made");
        Words(panel, log);
        Shelf(panel, log);
        foreach (var view in panel.items) if (view != null) Card(view, log);
        WindowFits(panel, log);
    }

    private static Sprite Atlas(string name) =>
        AssetDatabase.LoadAllAssetsAtPath(AtlasPath).OfType<Sprite>().FirstOrDefault(s => s.name == name);
}
```

Hook `WhatInstaller.Install()` as the last line of the project's "build all UI" step, if it has one. The order
matters: skin, polish, then the installers, newest last. Yours has the last word, and the earlier ones must already
leave your look alone (see "Teach, don't fight" in SKILL.md).

Each log line reads like a sentence for the user: `"Slots: the subheading switched off (the title and the cards say
it)"`. The menu prints them; the closing message can quote them.

## 3. Restyle once, settle every run, switch off

Two kinds of step, chosen per part:

- **Settle every run** for values nobody is likely to tune by hand (a grid's cell size, a layout element's height).
  Compare first, change and log only when they differ:

  ```csharp
  if (grid.cellSize != cell || grid.padding.left != inset || !Mathf.Approximately(grid.minSpacing, Gap))
  { /* set them all */ changed = true; }
  ```

- **Restyle once** for a part someone may hand-edit later (a card's colours, its texts' sizes). Key it on something
  the restyle adds and return early when it is there:

  ```csharp
  private static void Card(SlotView view, List<string> log)
  {
      if (view.picture != null) return;   // already a card: hand edits since then stay
      ...
  }
  ```

  The consequence: when the design changes after the first conversion, the installer only changes fresh builds.
  Apply the new values once to the existing prefab with a small script (LoadPrefabContents, set, Save), and say so
  where the change is recorded.

- **Switch off, don't delete.** Old children are `SetActive(false)` by name, so references and nested prefab
  overrides still resolve:

  ```csharp
  foreach (string part in new[] { "Subtitle", "Info", "Side" })
  {
      Transform old = card.Find(part);
      if (old != null) old.gameObject.SetActive(false);
  }
  ```

  The exception is a component that cannot share the object with its replacement: an old `LayoutGroup` under a new
  `JustifiedGrid`, a `ContentSizeFitter` replaced by `LayoutHeightFitter`. Those are `Object.DestroyImmediate`d.

- New parts are wired into the view's serialized fields (`view.picture = ...`) and the view is
  `EditorUtility.SetDirty`.
- Components are fetched with `TryGetComponent` and added when missing.

## 4. The card and the shelf

Numbers from the save and load window at 1080p reference resolution; an inventory or shop tile uses the same parts
at other sizes.

**The shelf** (the list the cards sit in):

```csharp
JustifiedGrid grid = list.GetComponent<JustifiedGrid>();
if (grid == null)
{
    foreach (LayoutGroup old in list.GetComponents<LayoutGroup>()) Object.DestroyImmediate(old);
    grid = list.gameObject.AddComponent<JustifiedGrid>();
}
grid.cellSize = new Vector2(CardWidth, CardHeight);   // one width for every card
grid.minSpacing = 20f; grid.maxSpacing = 80f;          // the room left over shared between cards
grid.padding = new RectOffset(18, 18, 18, 18);         // the shelf shows around them
grid.constraint = GridLayoutGroup.Constraint.FixedRowCount; grid.constraintCount = 1;   // one row; scrolling lists use Flexible

// The plate is a child of its own: a polish pass may turn a plate Image with a layout group into a quiet row.
var shelf = new GameObject("Shelf", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
shelf.layer = list.gameObject.layer;
var shelfRect = (RectTransform)shelf.transform;
shelfRect.SetParent(list, false);
shelfRect.SetSiblingIndex(0);
shelfRect.anchorMin = Vector2.zero; shelfRect.anchorMax = Vector2.one;
shelfRect.offsetMin = shelfRect.offsetMax = Vector2.zero;
var plate = shelf.GetComponent<Image>();
plate.sprite = Atlas("<card plate>"); plate.type = Image.Type.Sliced; plate.pixelsPerUnitMultiplier = 2f;
plate.color = new Color(0.56f, 0.5f, 0.45f, 1f);       // darker than the cards on it
plate.raycastTarget = false;
shelf.GetComponent<LayoutElement>().ignoreLayout = true;
```

Give the list a `LayoutElement` with its height (cards plus insets) and `flexibleHeight` 0, so the window can fit it.

**The card**, top to bottom in a `VerticalLayoutGroup` (spacing 4, padding 10, `UpperCenter`):

| Part | How |
| --- | --- |
| Plate | `Image` with the team's card plate sprite, Sliced, `pixelsPerUnitMultiplier` 2, white |
| Fade | a `CanvasGroup` (alpha 0.55 when the card cannot be used here) |
| Picture frame | a darker slot sprite, layout height 160 |
| Backdrop | in the frame, inset 6, a generated texture (`MarkTextures.Backdrop`: dark wood, smoked glass...), Simple |
| No picture yet | an icon at 72 x 72, ink at alpha 0.22 |
| The picture | a `RawImage` (a save's screenshot) or the item's icon render, inset 6 |
| Crossed out | `MarkTextures.Cross`, 150 x 150, red ink (0.86, 0.3, 0.22, 0.92), off by default |
| State word | "Playing" on the picture's corner, bold shadow preset, gold ink (0.98, 0.8, 0.42) |
| Name | bold shadow preset, 22, auto-size 16 to 22, one line, ellipsis |
| Detail lines | 17 to 18, soft ink; a stamp line 15 at alpha 0.8 |
| Spacer | layout height 8, flexible 1: pushes the actions to the bottom |
| Actions | `HorizontalLayoutGroup` aligned MiddleRight, height 50: the main button flexible with a bold 24 label, a 50 x 50 danger button with a drawn icon and its label switched off |
| Current one | a gold frame sprite, `pixelsPerUnitMultiplier` 5, 7 outside the card, `fillCenter` false, ignores layout, off by default |

A line of text is moved into the card in order with one helper, so every line follows the same rules:

```csharp
private static void Line(TMP_Text text, RectTransform card, float height, float size, Color color, Material material)
{
    text.transform.SetParent(card, false);
    text.transform.SetAsLastSibling();
    text.fontSize = size; text.color = color;
    if (material != null) text.fontSharedMaterial = material;
    text.alignment = TextAlignmentOptions.Left;
    text.textWrappingMode = TextWrappingModes.NoWrap;   // older TMP: text.enableWordWrapping = false
    text.overflowMode = TextOverflowModes.Ellipsis;
    text.margin = new Vector4(4f, 0f, 4f, 0f);
    text.raycastTarget = false;
    if (!text.TryGetComponent(out LayoutElement layout)) layout = text.gameObject.AddComponent<LayoutElement>();
    layout.preferredHeight = height;
}
```

New labels: copy `font` and `fontSharedMaterial` from a text already on the screen. A label made under an inactive
parent gets no font otherwise.

## 5. Words: bold presets and inks

```csharp
// assets/unity/Editor/BoldFontPresets.cs
BoldFontPresets.Ensure("Assets/<Project>/Fonts/<Font> SDF.asset");   // makes the two presets if missing
Material bold = BoldFontPresets.Bold("Assets/<Project>/Fonts/<Font> SDF.asset");         // dark words on light surfaces, button labels
Material boldShadow = BoldFontPresets.BoldShadow("Assets/<Project>/Fonts/<Font> SDF.asset"); // light words on dark cards
label.fontSharedMaterial = bold;
```

If the project's skin applier resets font materials, add both presets to its keep-list. Never `FontStyles.Bold`: the
synthetic bold looks generated, and spaces wider.

Inks on a dark card: light (0.95, 0.915, 0.85), soft (0.78, 0.74, 0.67), damaged red (0.96, 0.56, 0.46), gold
(0.98, 0.8, 0.42). On light surfaces use the theme's own inks, written as `Color32` with its exact bytes. Sentence
case everywhere, no capitals forced by style.

## 6. A mark drawn in code

Marks (rings, washes, crosses, a bin, boxes, ticks, loops, lines) are textures made in code by
`assets/unity/Editor/MarkTextures.cs`. Each is white with the ink in its alpha, so the Image colour is the ink, and
one texture serves every colour.

To add one:

1. A path constant: `public const string Bin = Folder + "/T_MarkBin.png";`
2. A line in `Ensure()`: `made += Make(Bin, 128, 128, BinPixels, true);` (`true`: mipmaps, for a mark drawn much
   smaller than its texture). A last `Vector4` argument makes it a sliced sprite with that border (a box any size).
3. A pixels function: fill a `float[] cover` with `Pen(cover, w, h, path, half, taper, seed)` strokes (a polyline in
   pixels; `half` is half the stroke width; `taper` how thin the ends get, 0 to 1), then
   `return Inked(cover, w, h, grain, unevenness);`.
4. Load it with `MarkTextures.Load(MarkTextures.Bin)` and paint it `Image.Type.Simple` with `preserveAspect`.
5. To change an existing mark, edit its function and run `MarkTextures.Remake(MarkTextures.Bin)`: it rewrites the
   file in place and keeps the GUID, so every reference stays.

For a crisp medium (etched glass, a vector HUD) pass `taper` 1 and `unevenness` 0. For a hand medium (ink, chalk,
pencil) keep the defaults.

Look at the result cropped and scaled up (`scripts/crop.ps1`) before showing it: a mark that still reads as a pen
line at 30 pixels is the bar.

Controls redrawn in the medium, as recipes:

- **Switch to drawn box:** destroy the project's custom switch component if the skin keys off it; the toggle's Image
  becomes `MarkTextures.Box` (sliced, `pixelsPerUnitMultiplier` 1.5), the old track and knob off, a `Tick` child is
  `toggle.graphic` with `ToggleTransition.Fade`, colours normal 0.7 and highlighted 1.
- **Short choice list to written words:** one button per choice in a row, a hidden template cloned at runtime; a
  `MarkTextures.Wash` hover as the button's target graphic, a `MarkTextures.Loop` shown round the chosen word, the
  label bold when chosen. Keep the dropdown for more than about four choices.
- **Long list to dropdown on a drawn line:** the dropdown's plate off, `MarkTextures.Line` under the value, the value
  bold.
- **Key binding to drawn box:** the key's text in a `MarkTextures.Box`; reset is an icon on a wash, shown only when
  the binding differs from its default.
- **Feature toggle to picture:** a `CanvasGroup` fading to 0.45 and a `MarkTextures.Cross` over the icon when off.
- **Name field to title on a drawn line:** the input field moved into the header, `MarkTextures.Line` under it, bold
  38, caret in ink.
- **Reset only when something changed:** a reset button shows only when the page differs from its defaults.

## 7. A window that fits

A window with a background image and a `ContentSizeFitter` grows to its sprite's height (the Image is a layout
element too). Swap it for `LayoutHeightFitter` (`assets/unity/LayoutHeightFitter.cs`), which asks the layout group
alone (`minHeight` optional):

```csharp
if (window.GetComponent<VerticalLayoutGroup>() == null || window.GetComponent<LayoutHeightFitter>() != null) return;
if (window.TryGetComponent(out ContentSizeFitter fitter) && fitter.verticalFit == ContentSizeFitter.FitMode.PreferredSize)
    Object.DestroyImmediate(fitter);
window.gameObject.AddComponent<LayoutHeightFitter>();
```

`scripts/unity/measure_layout.cs` prints "window preferred" (what a ContentSizeFitter would use) beside "layout group
wants" (what LayoutHeightFitter uses) and every child's heights.

## 8. Runtime code: a view that is a card when it can be

- New serialized fields are optional, and the old layout keeps working without them:
  `public bool IsCard => picture != null;` then `if (IsCard) ShowCard(...); else ShowRow(...);`.
- The panel gets a public entry point that shows any data, so tests can feed it made-up states without touching
  files: `public void Show(SlotInfo[] infos, int activeSlot, Texture2D[] shots = null)`, called by `Refresh` with the
  real data. It also picks the first usable button for gamepad focus (checking `activeSelf`).
- Only the actions that work: `mainButton.gameObject.SetActive(usable)` on cards (not `interactable = false`);
  `fade.alpha = usable ? 1f : unusedAlpha`.
- A view that is handed a texture owns it and destroys the previous one.
- Tunables go on the project's config asset (with `[Tooltip]` and `[Range]`) or on the view as serialized fields.
- Other installers or polish passes that restyle the same view learn to skip cards (`if (view.IsCard) continue;`).

## 9. The test class: made-up data, checks, a capture

`<What>Tests.cs` in the project's PlayMode test assembly. Write it before the installer, run its capture for the
"before" shot, then add the checks.

```csharp
public class WhatTests
{
    private static IEnumerator OpenMenu()
    {
#if UNITY_EDITOR
        yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
            "Assets/<Project>/Scenes/MainMenu.unity",
            new UnityEngine.SceneManagement.LoadSceneParameters(UnityEngine.SceneManagement.LoadSceneMode.Single));
#endif
        yield return new WaitForSecondsRealtime(0.6f);
    }

    /// <summary>Every state the screen can show: full, damaged, empty, locked, current...</summary>
    private static SlotInfo[] MadeUp() { /* build the data objects in code, never read the player's files */ }

    // Skipped unless Temp/WhatCaptures holds a file named "capture" ([Explicit] tests are skipped by filtered runs).
    private static string CaptureFolder()
    {
        string folder = Path.Combine(Path.GetDirectoryName(Application.dataPath), "Temp", "WhatCaptures");
        if (!File.Exists(Path.Combine(folder, "capture"))) Assert.Ignore("screenshots only when asked for");
        return folder;
    }

    [UnityTest]
    public IEnumerator CaptureWhat()
    {
        string folder = CaptureFolder();
        Application.runInBackground = true;
        yield return OpenMenu();
        string prefix = File.ReadAllText(Path.Combine(folder, "capture")).Trim();   // "before_" or "after_"
        // hide what covers the screen, open it with made-up data in each state, then for each:
        yield return new WaitForSecondsRealtime(0.8f);
        yield return Capture(folder, $"{prefix}1_state");
    }

    private static IEnumerator Capture(string folder, string name)
    {
        yield return new WaitForEndOfFrame();
        Texture2D shot = ScreenCapture.CaptureScreenshotAsTexture();
        File.WriteAllBytes(Path.Combine(folder, name + ".png"), shot.EncodeToPNG());
        Object.Destroy(shot);
    }

    private static Rect Corners(RectTransform rect)
    {
        var corners = new Vector3[4];
        rect.GetWorldCorners(corners);
        return Rect.MinMaxRect(corners[0].x, corners[0].y, corners[2].x, corners[2].y);
    }
}
```

For a screen in the game world rather than the menu, load the gameplay scene instead and open the screen through
its own component.

What the checks cover, one test per idea, named as a sentence
(`Cards_ShowThePicture_NameAndTime_AndOnlyTheActionsThatWork`):

- Layout, with world corners: cards side by side (`yMax` equal), the same width, apart, inside the shelf; the window
  shorter than a bound; the next control close under the cards.
- Words: the exact strings ("Empty slot"); `StringAssert.DoesNotContain("money", ...)`; no state suffix after a name;
  money written with the project's currency function.
- Bold: `Assert.AreSame(<preset material>, text.fontSharedMaterial)`, loading the preset by path, and no
  `FontStyles.Bold` anywhere on the screen.
- Only the actions that work: buttons `activeSelf` false where they would do nothing, the fade alpha, the current
  one's frame and mark, the first selected button.
- Each state from the made-up data, in each mode the screen opens in (save and load, say).

Then update the suites the change touches (grep the prefab's and the view's names in the tests).

## 10. Running a capture

```bash
mkdir -p "<project>/Temp/WhatCaptures"
printf 'after_' > "<project>/Temp/WhatCaptures/capture"
UMGUI_TEST_NAMESPACE=<Project>.Tests bash <skill>/scripts/unity/run_playmode_tests.sh WhatTests   # in the background
```

The shots land in `Temp/WhatCaptures/after_*.png` at the Game view's size. Read them yourself, crop details with
`scripts/crop.ps1` or `scripts/crop.py`, and remove the `capture` file afterwards so the suite skips the capture
again. Send the user the before and after shots.

Without the `unity` CLI, ask the user to run the test class from the Test Runner window, then read the files.

## 11. Recording the change

Where the project keeps a design doc or changelog, add an entry in its style. A good one has:

```markdown
## <What the screen became, in plain words>

Added <YYYY-MM-DD>. <What the user asked for, or what was wrong. Quote the old strings and say what the screen
looked like before: "a heading and a subheading (...), then three rows of text ...".>

* **Fewer words.** <each cut, with the old words quoted>
* **<The main layout change>.** <sizes, sprites, tints, real numbers>
* **Only what can be done.** <what is hidden, faded, marked>
* **The window fits.** <heights before and after>
* **Code.** <new fields and entry points, which other passes learned to skip it>
* **Tool.** <menu path> (`<What>Installer`) does it in place on <Prefab>.prefab (<who nests it>), and the build-all
  step runs it last. A second run changes nothing, a restyle dry run changes nothing.
* **Tests.** `<What>Tests` (new): <what each test checks>. <Suites updated.> Passing: <Suite> n/n, ...
```

## 12. Unity gotchas

- In editor code `GetComponent<T>() ?? AddComponent<T>()` is unsafe: Unity can return a "fake null" object that `??`
  treats as real. Use `TryGetComponent`.
- `PrefabUtility.LoadPrefabContents` loads an inactive root as inactive: switch it on before measuring layout, or
  every size is 0.
- ScrollRect "Auto Hide And Expand Viewport" resets the viewport rect at runtime and throws away any inset you gave
  it. Use "Auto Hide".
- A `ContentSizeFitter` on a window asks its background Image too: use `LayoutHeightFitter`.
- A `HorizontalLayoutGroup` with "control child size" gives cards different widths when their text differs: use
  `JustifiedGrid` with a fixed cell.
- A skin that keys on a custom toggle-switch component will paint a switch track back onto a toggle you redrew:
  destroy that component on the converted toggle.
- `unity command eval_file` needs an absolute path. "Main thread operation timed out" means Unity is busy compiling:
  wait and retry.
- `unity command test_status` returns the last finished run until the new one completes: trust a result only when
  it names your class (`run_playmode_tests.sh` waits for that).
- `run_tests --filter` skips `[Explicit]` tests: guard a capture test with a flag file instead.
- `install_twice.cs` takes the class in `__INSTALLER__` (`<Project>.EditorTools.WhatInstaller`), not the call.
- Shell edits of C#: in a Perl replacement, `$"` is a Perl variable (it eats a C# `$"..."` string); `s|..|..|` with
  `\|\|` in the pattern matches at position 0. Use another delimiter, or a proper edit tool.
- With "Enter Play Mode Options" and domain reload off, test runs leave static state behind for the user's next Play.
  Reset what your tests set.
