# Building blocks

The pieces every deslop is built from, with the save slots (section 78) as the worked example. Read the real files
named here before copying from this page: they are the source of truth and may have moved on.

Contents:
1. Where the existing pieces live
2. The installer skeleton
3. Restyle once, settle every run, switch off
4. The card and the shelf
5. Words: bold presets and inks
6. A mark drawn in ink
7. A window that fits
8. Runtime code: a view that is a card when it can be
9. The test class: made-up data, checks, a capture
10. Running a capture
11. The doc section

## 1. Where the existing pieces live

All paths under `Assets/<Game>/`.

| Piece | Where |
| --- | --- |
| Worked example installer | `SCRIPTS/Editor/UI/SaveSlotsInstaller.cs` (section 78) |
| Ledger installer (tabs, tiles, ages, ink rings, bold presets) | `SCRIPTS/Editor/UI/LedgerTilesInstaller.cs` (76-77) |
| HUD deslop installer | `SCRIPTS/Editor/UI/HudDeslopInstaller.cs` (75) |
| Section 71 polish (quiet rows, slot colours, column plates) | `SCRIPTS/Editor/UI/UiPolishInstaller.cs` |
| Skin painter (styles by name) | `SCRIPTS/Editor/UI/UiSkinApplier.cs`, asset `UiSkin` (`SCRIPTS/UI/UiSkin.cs`) |
| Build All, where installers are hooked | `SCRIPTS/Editor/UI/UiPrefabBuilder.cs`, `BuildAll` |
| Rect, paint, layout helpers | `SCRIPTS/Editor/UI/UiKit.cs` |
| TMP label helper | `SCRIPTS/Editor/TmpLabels.cs` (`TmpLabels.Ui`) |
| Procedural paper, wood and ink textures | `SCRIPTS/Editor/UI/LedgerPaperTextures.cs`, files in `UI/Paper/` |
| Bold presets | `SCRIPTS/Editor/UI/<Game>FontSetup.cs`, files `FONTS/<Font> SDF - Bold.mat` and `- Bold Shadow.mat` (`<Font>`: the project's current font) |
| Justified card grid | `SCRIPTS/UI/Ledger/JustifiedGrid.cs` |
| Window height from its layout group | `SCRIPTS/UI/LayoutHeightFitter.cs` |
| Money with the coin mark | `UiFormat.Money(amount)` |
| Atlas (the owner's sprites) | `UI/<Game>Atlas.png`: `ui_button_brown` (card plate), `ui_slot_dark` (picture frame), `ui_frame_window` (gold frame), `icon_*` |
| Icon ink material | `UI/Materials/M_IconInk.mat` |
| Worked example view and panel | `SCRIPTS/UI/SaveSlotView.cs`, `SCRIPTS/UI/SaveSlotsPanel.cs` |
| Worked example tests | `SCRIPTS/Tests/PlayMode/SaveSlotsTests.cs`, also `LedgerTilesTests.cs`, `UiPolishTests.cs` |
| Prefabs | `UI/Prefabs/*.prefab` (MainMenuCanvas and PauseMenu nest most screens) |
| Design doc | the design doc at the project root |

## 2. The installer skeleton

One static class per section, in `SCRIPTS/Editor/UI/<What>Installer.cs`, namespace `<Game>.EditorTools`. Its doc
comment says, in the owner's words, what the screen becomes; the doc section repeats it.

```csharp
public static class WhatInstaller
{
    public const string PanelPath = "Assets/<Game>/UI/Prefabs/What.prefab";
    private const string AtlasPath = "Assets/<Game>/UI/<Game>Atlas.png";

    // Every size a named constant: the tests and the doc quote them.
    public const float CardWidth = 296f, CardPadding = 10f /* ... */;

    // Menu priorities: 315 ledger, 316 save slots; 317-319 are free, 320 is taken.
    [MenuItem("Tools/<Game>/UI/What It Does (Section N)", false, 317)]
    public static void InstallMenu() => Debug.Log("[<Game>] What it does:\n  " + Install());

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

    /// <summary>On a root: the prefab's, or one the builder has just made.</summary>
    public static void Convert(GameObject root, List<string> log)
    {
        var panel = root.GetComponentInChildren<WhatPanel>(true);
        if (panel == null) return;
        if (LedgerPaperTextures.Ensure() > 0) log.Add("Textures: <the new mark> made");
        Words(panel, log);
        Shelf(panel, log);
        foreach (var view in panel.items) if (view != null) Card(view, log);
        WindowFits(panel, log);
    }

    private static Sprite Atlas(string name) =>
        AssetDatabase.LoadAllAssetsAtPath(AtlasPath).OfType<Sprite>().FirstOrDefault(s => s.name == name);
}
```

Hook it as the last line of `UiPrefabBuilder.BuildAll` (after `SaveSlotsInstaller.Install();`). The order there
matters: the skin, then the section 71 polish, the HUD, the ledger, the slots, then yours, so yours has the last word
and the earlier ones must already leave your look alone (section 3, "Teach, don't fight", in SKILL.md).

Each log line reads like a sentence for the owner: `"Slots: the subheading switched off (the heading and the cards say
it)"`. The menu prints them; the closing message can quote them.

## 3. Restyle once, settle every run, switch off

Two kinds of step, chosen per part:

- **Settle every run** for values the owner is unlikely to tune by hand (a grid's cell size, a layout element's
  height). Compare first, change and log only when they differ:

  ```csharp
  if (grid.cellSize != cell || grid.padding.left != inset || !Mathf.Approximately(grid.minSpacing, SlotGap))
  { /* set them all */ changed = true; }
  ```

- **Restyle once** for a part the owner may hand-edit later (a card's colours, its texts' sizes). Key it on something
  the restyle adds and return early when it is there:

  ```csharp
  private static void Card(SaveSlotView view, List<string> log)
  {
      if (view.picture != null) return;   // already a card: hand edits since then stay
      ...
  }
  ```

  The consequence: when the design changes after the first conversion, the installer only changes fresh builds.
  Apply the new values once to the existing prefab with a small `eval_file` script (LoadPrefabContents, set, Save),
  and say so in the doc section.

- **Switch off, don't delete.** Old children are `SetActive(false)` by name, so teammates' references and nested
  prefab overrides still resolve:

  ```csharp
  foreach (string part in new[] { "Rule", "ActiveBar", "Info", "Side" })
  {
      Transform old = card.Find(part);
      if (old != null) old.gameObject.SetActive(false);
  }
  ```

  The exception is a component that cannot share the object with its replacement: an old `LayoutGroup` under a new
  `JustifiedGrid`, a `ContentSizeFitter` replaced by `LayoutHeightFitter`. Those are `Object.DestroyImmediate`d.

- New parts are wired into the view's serialized fields (`view.picture = ...`) and the view is
  `EditorUtility.SetDirty`.
- Components are fetched with `TryGetComponent` and added when missing (`GetComponent<T>() ?? Add` is unsafe in editor
  code: Unity's fake null).

## 4. The card and the shelf

Numbers from section 78; the ledger's tiles (section 76) use the same parts at other sizes.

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
grid.constraint = GridLayoutGroup.Constraint.FixedRowCount; grid.constraintCount = 1;   // one row; the ledger's scroll lists use Flexible

// The plate is a child of its own: the section 71 polish turns a plate-sprite Image with a layout group into a quiet row.
RectTransform shelf = UiKit.NewRect("Shelf", list);
shelf.SetSiblingIndex(0);
UiKit.Stretch(shelf);
UiKit.Paint(shelf, new Color(0.56f, 0.5f, 0.45f, 1f), Atlas("ui_button_brown")).pixelsPerUnitMultiplier = 2f;
shelf.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
```

Give the list a `LayoutElement` with its height (cards + insets) and `flexibleHeight` 0, so the window can fit it.

**The card**, top to bottom in a `VerticalLayoutGroup` (spacing 4, padding 10, `UpperCenter`):

| Part | How |
| --- | --- |
| Plate | `Image` `ui_button_brown`, Sliced, `pixelsPerUnitMultiplier` 2, white |
| Fade | a `CanvasGroup` (alpha 0.55 when the card cannot be used here) |
| Picture frame | `Shot`: `ui_slot_dark`, layout height 160 |
| Dark wood | `Backdrop` in the frame, inset 6, `LedgerPaperTextures.SlotWood`, Simple |
| No picture yet | `Blank`: an `icon_*` sprite, 72 x 72, `M_IconInk`, ink at alpha 0.22 |
| The picture | `Photo` `RawImage` (a save's shot) or the item's ledger icon render, inset 6 |
| Crossed out | `Scratch`: `T_InkScratch`, 150 x 150, red ink (0.86, 0.3, 0.22, 0.92), off by default |
| State word | `Playing` on the picture's corner, bold shadow preset, gold ink (0.98, 0.8, 0.42) |
| Name | the bold shadow preset, 22, auto-size 16-22, one line, ellipsis |
| Detail lines | 17-18, soft ink; a stamp line 15 at alpha 0.8 |
| Spacer | layout height 8, flexible 1: pushes the actions to the bottom |
| Actions | `HorizontalLayoutGroup` aligned MiddleRight, height 50: the main button flexible with a bold 24 label, a 50 x 50 danger button with an ink icon (`T_InkBin`) and its label switched off |
| Current one | `ActiveFrame`: `ui_frame_window`, `pixelsPerUnitMultiplier` 5, 7 outside the card, `fillCenter` false, ignores layout, off by default |

A line of text is moved into the card in order with one helper, so every line has the same rules:

```csharp
private static void Line(TMP_Text text, RectTransform card, float height, float size, Color color, Material material)
{
    text.transform.SetParent(card, false);
    text.transform.SetAsLastSibling();
    text.fontSize = size; text.color = color;
    if (material != null) text.fontSharedMaterial = material;
    text.alignment = TextAlignmentOptions.Left;
    text.textWrappingMode = TextWrappingModes.NoWrap;
    text.overflowMode = TextOverflowModes.Ellipsis;
    text.margin = new Vector4(4f, 0f, 4f, 0f);
    text.raycastTarget = false;
    UiKit.SetLayout(text, height);
}
```

New labels: `TmpLabels.Ui(UiKit.NewRect("Stats", card).gameObject, "", 18f, ink, TextAlignmentOptions.Left, false)`,
then copy `font` and `fontSharedMaterial` from a text already on the screen (a label made under an inactive parent
gets no font otherwise).

`UiKit` helpers: `NewRect(name, parent)` (on the UI layer), `Stretch(rect, left, right, top, bottom)`,
`Place(rect, anchor, size, position)` (anchor and pivot at one point), `Paint(rect, color, sprite, raycast)` (Sliced
when there is a sprite: set `type = Simple` for a texture mark), `SetLayout(target, preferredHeight, preferredWidth,
flexibleWidth, minHeight)`, `Vertical(rect, spacing, padding, ...)`, `Horizontal(rect, spacing, padding, align)`.

Names: never "Picture", "Swatch", "Locked", "Mark" or "ActiveBar" for a new Image (the skin repaints those); a button
named "Delete" is painted copper as the danger button, which is what a delete wants.

## 5. Words: bold presets and inks

```csharp
<Game>FontSetup.EnsureBoldMaterials();                  // makes the two presets if missing, returns how many
Material bold = <Game>FontSetup.BoldMaterial;           // dark words on parchment, button labels
Material boldShadow = <Game>FontSetup.BoldShadowMaterial; // light words on a dark card
label.fontSharedMaterial = bold;
```

The skin applier keeps a font material only if it is in `UiSkin.keptFontMaterials`. The ledger installer adds both
presets there (`LedgerTilesInstaller.BoldWords`); a new preset needs the same. Never `FontStyles.Bold`: a polish test
fails on it.

Inks on a dark card: light (0.95, 0.915, 0.85), soft (0.78, 0.74, 0.67), damaged red (0.96, 0.56, 0.46), gold
(0.98, 0.8, 0.42). On a light surface (parchment, in the example) use the skin's own text colours. Sentence case
everywhere, no capitals forced by style.

## 6. A mark drawn in ink

In the example the marks are ink on paper. In another game draw them in its own style, the same way. Marks (rings,
washes, scratches, the waste bin) are textures made in code by `LedgerPaperTextures`. To add one:

1. A path constant: `public const string InkBin = Folder + "/T_InkBin.png";`
2. A line in `Ensure()`: `made += Make(InkBin, 128, 128, BinPixels, true);` (`true`: mipmaps, for a mark drawn much
   smaller than its texture).
3. A pixels function returning white with the ink in alpha, so the Image colour is the ink. The pen pattern: a list
   of segments in 0..1 coordinates with a half width; per pixel the cover of the nearest segment, the pen pressing
   harder in the middle of a stroke, and a little Perlin noise in the density:

   ```csharp
   float u = Mathf.Clamp01(Vector2.Dot(p - from, along) / along.sqrMagnitude);
   float half = line.half * (0.8f + 0.2f * Mathf.Sin(u * Mathf.PI));
   cover = Mathf.Max(cover, Mathf.Clamp01(half - Vector2.Distance(p, from + along * u) + 0.5f));
   ...
   float density = 0.86f + Mathf.PerlinNoise(x / 9f + 60f, y / 9f + 60f) * 0.14f;
   pixels[y * w + x] = new Color(1f, 1f, 1f, cover * density);
   ```

4. Load it as a sprite with `LedgerPaperTextures.Load(LedgerPaperTextures.InkBin)`, paint it `Simple` with
   `preserveAspect`.
5. To change an existing mark, edit its function and run `LedgerPaperTextures.Remake(LedgerPaperTextures.InkBin)`: it
   rewrites the file in place and keeps the GUID, so every reference stays.

Look at the result cropped and scaled up (`scripts/crop.ps1`) before showing it: a mark that reads as a pen line at
30 pixels is the bar.

The marks made so far: `InkRing`, `InkWash`, `InkScratch`, `InkBin` (sections 77-78), `InkBox` (sliced, border 18),
`InkTick`, `InkOval`, `InkUnderline` (section 79). `Make` takes a sprite border as its last argument for a mark drawn
sliced (a box any size). Polylines with a pen pressure taper: `Pen(cover, w, h, path, half, taper, seed)`.

Controls redrawn in ink, with the recipes to copy (sections 79-80):

- **Switch → ink box:** `SettingsPageInstaller.InkBox`. Destroy `UIToggleSwitch`, the toggle's Image becomes
  `InkBox` (sliced, `pixelsPerUnitMultiplier` 1.5), On/Knob off, a `Tick` child is `toggle.graphic` with
  `ToggleTransition.Fade`, colours normal 0.7 / highlighted 1.
- **Short choice list → words:** `SettingsPageInstaller.WriteOut` + runtime `SettingChoiceRow` / `SettingChoiceOption`.
  An Options row with a hidden Option template (InkWash hover as the button's target, an `InkOval` Ring shown on the
  chosen word, the label bold when chosen); the row writes one word per choice when it has `writtenUpTo` or fewer.
- **Long list → dropdown on a pen line:** `SettingsPageInstaller.InkLine` (`InkUnderline`, bold value, no bar).
- **Key → pen box:** `SettingsPageInstaller.InkKey`; put back with an `icon_refresh` in `M_IconInk` on an InkWash.
- **Habit toggle → picture:** `CatPageInstaller.Habit` + runtime `InkToggle` (CanvasGroup fade to 0.45 and an
  `InkScratch` "CrossedOut" over the icon when off).
- **Name field → title on a pen line:** `CatPageInstaller.NameAsTitle` (field moved into the Header, `InkUnderline`,
  bold 38, caret in ink).
- **Reset only when something changed:** `SettingsPanel.TabChanged()` with `SettingsService.IsDefault` and
  `RebindRow.IsDefault`.

## 7. A window that fits

A parchment window with a `ContentSizeFitter` grows to its sprite's height (the Image is a layout element too). Swap
it for `LayoutHeightFitter` (asks the layout group alone; `minHeight` optional):

```csharp
if (window.GetComponent<VerticalLayoutGroup>() == null || window.GetComponent<LayoutHeightFitter>() != null) return;
if (window.TryGetComponent(out ContentSizeFitter fitter) && fitter.verticalFit == ContentSizeFitter.FitMode.PreferredSize)
    Object.DestroyImmediate(fitter);
window.gameObject.AddComponent<LayoutHeightFitter>();
```

`scripts/measure_layout.cs` prints "window preferred" (what a ContentSizeFitter would use) beside "layout group
wants" (what LayoutHeightFitter uses) and every child's heights.

## 8. Runtime code: a view that is a card when it can be

- New serialized fields are optional, and the old layout keeps working without them:
  `public bool IsCard => picture != null;` then `if (IsCard) ShowCard(...); else ShowRow(...);`.
- The panel gets a public entry point that shows any data, so tests can feed it made-up states without touching
  files: `public void Show(SlotInfo[] infos, int activeSlot, Texture2D[] shots = null)`, called by `Refresh` with the
  real data. It also picks the first usable button for gamepad focus (`Panel.firstSelected`, checking `activeSelf`).
- Only the actions that work: `mainButton.gameObject.SetActive(enabled)` on cards (not `interactable = false`);
  `fade.alpha = usable ? 1f : unusedAlpha`.
- A view that is handed a texture owns it and destroys the previous one.
- Tunables go on `GameConfig` (with `[Tooltip]` and `[Range]`) or on the view as serialized fields.
- Other installers that restyle the same view learn to skip cards (`UiPolishInstaller.SlotColors` skips
  `view.IsCard`).

## 9. The test class: made-up data, checks, a capture

`SCRIPTS/Tests/PlayMode/<What>Tests.cs`, namespace `<Game>.Tests`. Write it before the installer, run its capture
for the "before" shot, then add the checks.

```csharp
public class WhatTests
{
    private static IEnumerator OpenMenu()
    {
#if UNITY_EDITOR
        yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
            "Assets/<Game>/LEVELS/MainMenu.unity",
            new UnityEngine.SceneManagement.LoadSceneParameters(UnityEngine.SceneManagement.LoadSceneMode.Single));
#endif
        yield return new WaitForSecondsRealtime(0.6f);
    }

    /// <summary>Every state the screen can show: full, damaged, empty, locked, current...</summary>
    private static SlotInfo[] MadeUp() { /* build the data objects in code, never read the player's files */ }

    // Skipped unless Temp/WhatCaptures holds a file named "capture" ([Explicit] tests are skipped by run_tests --filter).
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

For a screen in the workshop rather than the menu, load `Assets/<Game>/LEVELS/Game.unity` instead and open the
screen through its own component (see `LedgerTilesTests`).

What the checks cover, one test per idea, named as a sentence
(`Cards_ShowThePicture_NameAgeMoneyAndTime_AndOnlyTheActionsThatWork`):

- Layout, with world corners: cards side by side (`yMax` equal), the same width, apart, inside the shelf; the window
  shorter than a bound; the next control close under the cards.
- Words: the exact strings ("Empty slot", "Play the tutorial"); `StringAssert.DoesNotContain("money", ...)`; no
  "Quest" text on a card; money via `UiFormat.Money`.
- Bold: `Assert.AreSame(<preset material>, text.fontSharedMaterial)`, loading the preset by path
  (`FONTS/<Font> SDF - Bold.mat`).
- Only the actions that work: buttons `activeSelf` false where they would do nothing, the fade alpha, the current
  one's frame and mark, `Panel.firstSelected`.
- Each state from the made-up data, in each mode the screen opens in.

Then update the suites the change touches (grep the prefab's and view's names in `Tests/PlayMode`): in section 78,
`UiPolishTests` stopped counting the slots among its quiet rows.

## 10. Running a capture

```bash
mkdir -p "<project>/Temp/WhatCaptures"
printf 'after_' > "<project>/Temp/WhatCaptures/capture"
TEST_NAMESPACE=<Game>.Tests bash ~/.claude/skills/umgui/scripts/run_playmode_tests.sh WhatTests   # in the background
```

The shots land in `Temp/WhatCaptures/after_*.png` at the Game view's size (3840 x 2160 here). Read them yourself,
crop details with `scripts/crop.ps1`, and remove the `capture` file afterwards so the suite skips the capture again.
Send the owner the before and after shots with `SendUserFile` (display "render").

## 11. The doc section

Appended to the design doc, the next number after the last `## N.` heading:

```markdown
## N. <What it became, in plain words>

Added <YYYY-MM-DD>. <What the owner asked for, or what was wrong. Quote the old strings and say what the screen
looked like before: "a heading and a subheading (...), then three rows of text ...".>

* **Fewer words.** <each cut, with the old words quoted>
* **<The main layout change>.** <sizes, sprites, tints, real numbers>
* **Only what can be done.** <what is hidden, faded, marked>
* **<Any new feature behind it>.** <how it works, its GameConfig fields and defaults>
* **The window fits.** <heights before and after>
* **Code.** <new fields and entry points, which other installers learned to skip it>
* **Tool.** Tools > <Game> > UI > **<Menu name> (Section N)** (`<What>Installer`) does it in place on <Prefab>.prefab
  (<who nests it, and whether they keep overrides inside it>), and Build All runs it last. <What is done once and
  what every run.> A second run changes nothing, a skin dry run on the prefab changes nothing, and the section 71
  polish has nothing to change on it.
* **Tests.** `<What>Tests` (new): <what each test checks>. The capture writes <states> when Temp/<What>Captures holds
  a file named "capture". <Suites updated.> Passing: <Suite> n/n, ...
```

No em dashes in it (`grep -n $'\u2014' <design doc>` should find nothing new).
