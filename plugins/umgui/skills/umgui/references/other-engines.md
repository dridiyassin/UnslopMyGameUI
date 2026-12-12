# Other engines: how the pieces map

The pattern (the five lenses in SKILL.md) is engine-free. The building blocks were proven in Unity uGUI with
TextMeshPro; this page maps each one to other UI stacks so you know what to look for. Read the project's own UI code
first and follow its conventions over this table.

| Piece | Unity uGUI | Unity UI Toolkit | Godot 4 | Unreal UMG | Web, canvas |
| --- | --- | --- | --- | --- | --- |
| Where the screen lives | prefab | UXML + USS | `.tscn` scene + `Theme` | Widget Blueprint | HTML + CSS, or draw code |
| In-place tool | Editor installer (`LoadPrefabContents`) | edit UXML/USS, or an Editor script over the VisualTreeAsset | `@tool` `EditorScript` with `_run()` over the packed scene | Editor Utility Blueprint or Python (`unreal` module) | the code is the tool |
| Restylers to teach | skin applier, polish pass | theme style sheets (TSS), runtime class toggles | project `Theme`, theme overrides | style assets, base widget classes | global CSS, design tokens |
| Card plate | Sliced `Image` | `-unity-slice-*` on a background image | `NinePatchRect`, `StyleBoxTexture` | `Border` brush with Box draw | `border-image` or 9-slice draw |
| Justified grid | `JustifiedGrid` (drop-in) | `flex-wrap: wrap` and fixed-width items, spacing computed in code (see below) | `HFlowContainer`, or a `GridContainer` with separation computed from width | `WrapBox` or `UniformGridPanel`, padding from width | `grid-template-columns: repeat(auto-fill, <w>)` with `justify-content: space-between` |
| Window fits its content | `LayoutHeightFitter` (drop-in) | flex does it; don't set a fixed height | containers shrink to fit; `size_flags` not Expand | `SizeBox` off, `Auto` slot sizes | `height: auto`, no `min-height` from the background |
| Hide what does nothing | `SetActive(false)` | `style.display = None` | `visible = false` | `SetVisibility(Collapsed)` | `hidden` / `display: none` |
| Fade what can't be used here | `CanvasGroup.alpha` | `style.opacity` | `modulate.a` | `SetRenderOpacity` | `opacity` |
| Bold preset | TMP material, `_FaceDilate` about 0.22 | font asset with a heavier SDF material, or a real bold face | `FontVariation` with `variation_embolden` | the font family's Bold typeface | the font's real bold weight, never `font-synthesis` |
| Readable floating text | TMP underlay | `-unity-text-outline`, text shadow | `LabelSettings` outline and shadow | font Outline Settings, Shadow Offset | `text-shadow` |
| Marks drawn in code | `MarkTextures` (drop-in) | same textures, or `Painter2D` vector strokes | an `@tool` script writing `Image.save_png()`, or `draw_polyline` in `_draw()` | a Python script writing PNGs, or a material | canvas or SVG paths with a little jitter |
| Capture | `ScreenCapture.CaptureScreenshotAsTexture` in a PlayMode test | same | `get_viewport().get_texture().get_image().save_png(path)` | `HighResShot` or automation screenshot tests | Playwright or Puppeteer screenshot |
| Tests | Unity Test Framework, PlayMode | same | GUT or gdUnit4 | Automation tests | the project's test runner |

## Notes per stack

**Unity UI Toolkit.** A row with `flex-wrap: wrap` and `justify-content: space-between` justifies full rows but
spreads a short last row across the width. Either pad the last row with invisible fillers of the card's width, or
compute the gap in code on `GeometryChangedEvent` (columns = floor((width + min) / (card + min)), gap = (width -
columns * card) / (columns - 1)) and set each card's right margin. Style through USS classes the project already
uses; add a class per state (`.card--current`, `.card--unusable`) instead of inline styles.

**Godot.** Godot's containers already size to content, so "a window that fits" usually means removing a
`custom_minimum_size` or an Expand flag. A project `Theme` is the restyler to teach: add theme type variations
(`CardPlate`, `Shelf`) instead of per-node overrides that the theme fights. An `@tool` `EditorScript` can load the
`.tscn` with `load()`, change nodes, and save it with `PackedScene.pack()` + `ResourceSaver.save()`; switch old nodes
off with `visible = false` rather than freeing them.

**Unreal UMG.** Widget Blueprints are binary assets, so prefer changing them through the C++ or Blueprint base class
the widget derives from (visibility, opacity, texts) and restyle with style assets. When a widget tree itself must
change, an Editor Utility script edits it in place; keep old widgets Collapsed rather than removed so bindings
survive.

**Web or canvas.** The tool is the component code and its stylesheet. Keep the change behind the same component
names so tests and other screens still find them. Drawn marks are inline SVG with slightly irregular paths, or canvas
strokes with a pressure taper (see `Pen` in `assets/unity/Editor/MarkTextures.cs` for the maths).
