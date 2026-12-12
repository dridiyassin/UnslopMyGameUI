---
name: umgui
description: Deslop a game screen (Unity uGUI prefabs such as the Master's Ledger, save and load slots, settings, pause and main menu, the cat panel, the HUD, tooltips or any new panel) the way this project's owner wants it - fewer words, pictures and cards in justified grids on darker shelves, marks drawn in the game's own style, bold presets, only the actions that work, windows that fit - built by an idempotent in-place installer with PlayMode tests and before/after captures. Use it whenever the user asks to deslop, unslop, declutter, clean up, polish, restyle, simplify or redesign any game UI screen, panel, window, menu or prefab, says a screen looks crowded, wordy, sloppy, generic or AI-made, or hands over a screen "to see how you do it", even if the word deslop never comes up. In a game project, prefer it over the generic web unslop and design-taste skills.
---

# Deslopping a game screen

The owner of this project (Unity) calls crowded, wordy, chip-and-plate UI "slop".
Over the HUD (doc sections 66, 75), the polish pass (71), the Master's Ledger (76-77) and the save slots (78) they
asked for the same things every time: fewer words, bigger important buttons, pictures over text, detail on demand,
and a look drawn in the game's own style (paper and ink, on the medieval game the examples below come from). They
expect you to apply that pattern on your own when handed a screen, show
before/after screenshots, then iterate on short visual notes. The save slots (section 78) were done this way as a
test, unprompted, and passed: treat that screen as the worked example
(`Assets/<Game>/SCRIPTS/Editor/UI/SaveSlotsInstaller.cs`, `UI/SaveSlotView.cs`, `Tests/PlayMode/SaveSlotsTests.cs`).

## Ground rules of the project

These come from the owner and hold for every change there:

- No AI-generated art. Textures are made in code (see `LedgerPaperTextures`); atlas sprites are the owner's.
- Prefabs are the owner's and teammates' to edit: change them in place through an installer, never by an
  overwrite-rebuild. Tunables live in serialized fields or ScriptableObjects (GameConfig, UiSkin).
- Never write the em dash character anywhere (code, copy, docs): use " - ", a colon or a comma.
- Do not commit unless asked, and never add a Co-Authored-By or Claude line to a commit.
- The editor may be left in Play mode. Ask before stopping it. Drive Unity with the `unity` CLI (`eval_file` with an
  absolute path, `recompile` + `recompile_status`, `run_tests` + `test_status`). Never run two Unity jobs at once, and
  do not edit `.cs` files while a test run is going (Unity would recompile under it).
- Don't fan out parallel subagents on this project without asking: it has hit the owner's session limit before.

## The workflow

Keep a task list with these steps. Do not show the owner a half-finished screen: verify and look at your own
captures first.

### 1. Study the screen as it is

- Read the panel and view scripts, find who opens the screen (MainMenu, PauseMenu, a station), and which prefabs nest
  it. Check that the nesting prefabs carry no overrides inside it (`scripts/prefab_overrides.cs`); if they do, your
  in-place edits may be masked there.
- Dump the prefab tree (`scripts/dump_prefab_tree.cs`) so you know every child, sprite, colour and font material.
- Find what else touches it: grep the prefab's and its components' names in `Assets/<Game>/SCRIPTS/Editor/UI`
  (`UiSkinApplier`, `UiPolishInstaller` and its `QuietRowPrefabs` / `SlotColors`, `HudDeslopInstaller`,
  `LedgerTilesInstaller`, `UiPrefabBuilder`) and in `Tests/PlayMode`. Those tests will need updating too.
- Take a "before" capture. Write the new test class first with a capture test (template in
  `references/building-blocks.md`), run it, and look at the shot. Show the screen with made-up data that covers
  every state (full, damaged, empty, locked, in play...), never the player's real files.

### 2. Diagnose with the five lenses

Go through the pattern below and write down every piece of slop and what replaces it before touching anything. In
section 78 that list was: a subheading nobody needs; "- empty", "- damaged", "- playing" after names; the word
"money"; a quest line; rows of text instead of pictures; greyed-out buttons that do nothing; a wordy "Delete"; a third
of the window empty parchment. Each became a concrete change. Don't ask the owner to approve the list: they expect
you to decide, build it and show the result.

### 3. Build it

- **Runtime code.** Add new fields as optional and keep the old layout working when they are null (section 78:
  `SaveSlotView.IsCard => picture != null`). Give the panel an entry point that shows any data
  (`SaveSlotsPanel.Show(infos, activeSlot, shots)`) so tests can feed it made-up states. New tunables go on GameConfig
  or the screen's component, with tooltips.
- **One installer per section** in `Assets/<Game>/SCRIPTS/Editor/UI/<What>Installer.cs`, menu
  `Tools/<Game>/UI/<What> (Section N)`, `Install()` + `Convert(root, log)`. It edits the prefab in place with
  `PrefabUtility.LoadPrefabContents`, switches old parts off instead of deleting them, restyles a template once
  (keyed on something the restyle adds, so later hand edits survive), and logs only what it changed so a second run
  says "nothing left to do". Hook it at the end of `UiPrefabBuilder.BuildAll`. Skeleton and recipes:
  `references/building-blocks.md`.
- **Teach, don't fight.** When the skin applier or the section 71 polish would undo your look, give them a keep-rule
  (`UiSkin.keptFontMaterials`, "a plate on the plate sprite keeps its tint", `SlotColors` skipping cards) instead of
  re-applying your values after them every run.
- **Textures** come from a generator in `LedgerPaperTextures` (add a path constant, a `...Pixels` function and a
  `Make` line in `Ensure`); `Remake(path)` regenerates one in place and keeps its GUID.

### 4. Verify

1. `unity command recompile`, then poll `recompile_status` until it reports completed with no errors.
2. Run the installer twice (`scripts/install_twice.cs`): the first run lists the changes, the second must say
   "nothing left to do".
3. Skin dry run on the prefab (`scripts/skin_dry_run.cs`): it must report no differing lines. Then run
   `UiPolishInstaller.Install()`, `HudDeslopInstaller.Install()` and `LedgerTilesInstaller.Install()`: they should have
   nothing to change on your prefab (the polish always reports "column plate" counts on PauseMenu and MainMenuCanvas;
   that is its usual report). `git status` should then show no prefab changed but yours.
4. If a size is in question, measure the layout with the panel switched on (`scripts/measure_layout.cs`).
5. Run your tests and every suite that touches the screen (`scripts/run_playmode_tests.sh`, in the background).
6. Look at the "after" captures yourself, crop to check details (`scripts/crop.ps1`), and fix what looks off:
   unequal card widths, ornaments over content, text clipped or wrapping, an empty strip, a window that grew. Rerun.

Already converted parts will not be restyled again (the restyle-once key). When you change the design after the first
conversion, update the installer for fresh builds and apply the same values once to the existing prefab with a small
`eval_file` script.

### 5. Report and record

- Send the before shot and the after shots with `SendUserFile` (display "render"), the states named in the caption.
- In the closing message, group what changed under the five lenses: what was cut and why, what was added, and what
  is not verified (for example a feature that would only show in a real save). Say nothing is committed.
- Append a doc section to the design doc: `## N. Title`, "Added <date>.", a paragraph on what the owner
  asked or what was wrong, bold-lead bullets for each change with the real numbers, a **Tool** bullet (menu path,
  idempotent, skin dry run clean) and a **Tests** bullet with pass counts.
- Save a project memory for the section and add any new rule you learned to the `ui-deslop-pattern` memory.
- Then iterate. The owner answers with short visual notes ("closer", "bolder and pops", "like written in ink",
  "scratched a little"). Read them as the pattern applied harder, not as literal pixel requests, and keep every
  earlier rule while you apply them.

## The pattern

### Cut words, keep what is needed now

- Drop subtitles, captions over obvious things, explanations of settings, section headings ("Coin bags") and suffixes
  that describe state ("- empty", "- playing"). Tabs, pictures, numbers and the look already say it.
- Detail moves behind a hover card (ledger), Tab (HUD) or the description line, never onto the surface.
- Names on the surface are short; the picture carries the amount ("Mixed bag", not "Mixed Bag of 20"); the hover
  keeps the full name. Merge cards that talk about one thing.
- Money is `UiFormat.Money(amount)` (the coin mark), never the word "money".

### Layout

- Group with tabs instead of headed lists. The important buttons are big (ledger tabs 270 x 64, card actions 46-50
  tall with a bold label).
- Items are cards: a `ui_button_brown` plate with padding inside; the picture in a `ui_slot_dark` frame on the
  `T_SlotWood` dark-wood backdrop; any amount in the picture's corner with no chip; the name close under the picture;
  the action under that on a tall bar. Cards sit in a `JustifiedGrid` (leftover width shared between them, no empty
  strip on the right).
- A content area gets a plate of its own darker than the cards on it (tint 0.56, 0.5, 0.45), its list clipped inside
  the frame.
- Show only the actions that work: hide a button that would do nothing instead of greying it out; fade a card that
  cannot be used here (alpha about 0.55). Mark the current one (a gold frame drawn small, "Playing" on its picture).
- A window is as tall as what it holds (`LayoutHeightFitter`), with no empty background.
- Floating HUD text has no plate; the HUD font's underlay keeps it readable.

### Pictures over text

Prefer a picture to a line of stats: tiles show the item's model (ledger icon renders), save slots show a picture of
the workshop the save took. When there is no picture yet, show a faint mark on the backdrop (in the example, an ink
mark on dark wood), not an empty box.

### Look: the game's own style, not chips

Use the look the project already has and carry these ideas into it. Paper and ink is only the example here: it fit a
medieval game. A game with another style (a dark sci-fi HUD, say) keeps its own style.

- Surfaces feel alive, never flat colour, and they can carry meaning. Example: procedural paper with mottle, stains
  and wear, the ledger's paper dirtier for older ages.
- Marks are drawn in the game's style, not stuck on as chips: a ring for a choice, filled when it is the current one,
  a light fill and a small grow on hover so it reads as clickable, faint and crossed out when locked. Damaged things
  are crossed out in red. Icons are drawn the same way. Example: hand-drawn ink rings, ink washes and pen strokes on
  paper, a waste bin in a few pen lines.
- Anything that doesn't belong to the game's style reads as slop. Example: metal coins, gold chips or flat plates on
  paper.
- Controls follow the same style. Example (sections 79-80, `SettingsPageInstaller`, `CatPageInstaller`): a switch is
  a box drawn in ink with a tick in it, a short list of choices is written out with the chosen word circled, a long
  list keeps its dropdown on a pen line, keys sit in pen boxes, a habit is a picture faded and crossed out when off, a
  name is typed on a pen line where the title was.

### Type

- The project's current font only: the font asset the screen's texts already use (the prefab dump shows it) and TMP
  Settings' default font asset. Don't bring in a new one.
- If that font is the engine's default (TextMeshPro's `LiberationSans SDF`, or the built-in `LegacyRuntime` / `Arial`
  for legacy Text), deslop with it anyway and ask the user whether they want to change it to a font that fits the
  game. Change the font only if they say so.
- Sentence case, no forced capitals, no em dashes, icons tinted like the text next to them (`M_IconInk` in the
  example).
- One weight by default. Bold only where it carries the screen (names, prices, actions, numerals), and only through
  heavier presets of the project's font, `<Font> SDF - Bold` and `- Bold Shadow` (`<Game>FontSetup.EnsureBoldMaterials`
  in the example: a copy of the font's material with `_FaceDilate` 0.22, the shadow one with an underlay), never TMP's
  Bold style: a polish test forbids it. Light words on dark cards take the drop-shadow preset. On a dark card use a
  light text colour (0.95, 0.915, 0.85) and a soft one (0.78, 0.74, 0.67); on a light surface (parchment, in the
  example) the skin's own text colours.

## Gotchas that cost time before

- The skin applier styles by name: never name a new Image "Picture", "Swatch", "Locked", "Mark" or "ActiveBar"; a
  button named "Delete" is painted as the danger (copper) button; buttons named Load, Save, Settings... get an icon.
- The section 71 polish turns any Image on the plate sprite that has a HorizontalLayoutGroup into a quiet row (no
  plate, a rule under it). Put a shelf's plate on a child of its own.
- A ContentSizeFitter on a parchment window asks the Image too and sizes the window to the sprite (1194 tall). Use
  `LayoutHeightFitter`, which asks the layout group alone.
- A HorizontalLayoutGroup gives cards different widths when their text differs; use `JustifiedGrid` with a fixed cell.
- ScrollRect "Auto Hide And Expand Viewport" resets the viewport rect at runtime and throws away an inset; use
  "Auto Hide".
- In editor code `GetComponent<T>() ?? Add...` is unsafe (Unity returns a fake null); use `TryGetComponent`.
- `LoadPrefabContents` loads an inactive root as inactive: switch it on before measuring layout, or every size is 0.
- Perl replacements: `$"` inside the replacement is a Perl variable (it ate a C# `$"..."` string); `s|..|..|` with
  `\|\|` in the pattern matches at position 0 and inserts at the top of the file. Use another delimiter, or Edit.
- `run_tests --filter` skips `[Explicit]` tests: guard a capture test with a flag file instead (`Temp/<What>Captures/
  capture`, its text the file name prefix).
- `eval_file` needs an absolute path. "Main thread operation timed out" means Unity is busy compiling: wait and retry.
- Rendering a picture from the player's camera directly disturbs its anti-aliasing history: render a hidden copy.
- Ink sprites live under `Assets/<Game>/UI/Paper/` (made by `LedgerPaperTextures`): `UiSkinApplier.IsInkMark` then
  keeps the skin from painting them as plates and lets the polish keep their hover grow. Destroy `UIToggleSwitch` on
  a toggle you redraw, or the skin paints a switch track on it again.
- Write paper inks with the skin's exact values (`new Color32(0x3A, 0x26, 0x14, 0xFF)`, soft `0x5A4128`): rounded
  floats like 0.227 get snapped by the polish's `ToPaper`, and the polish then reports changes on your prefab.
- `install_twice.cs` takes the class in `__INSTALLER__` (`<Game>.EditorTools.XInstaller`), not the call.
- `test_status` returns the last finished run until the new one completes: trust a result only when it names your
  class (`run_playmode_tests.sh` waits for that).

## Files in this skill

- `references/building-blocks.md`: the installer skeleton, the card and shelf recipe, the capture test template,
  made-up data, and where each existing piece lives. Read it before writing the installer.
- `scripts/`: copy a script to the session's scratchpad, replace its `__PLACEHOLDERS__`, run it with
  `unity command eval_file --file <absolute path>`, then read the text file it writes.
  - `dump_prefab_tree.cs` (`__PREFAB__`, `__OUT__`): every child with its anchors, sprites, colours and fonts.
  - `prefab_overrides.cs` (`__GAME__`, `__PREFAB__`, `__OUT__`): which UI prefabs nest it, and their overrides inside it.
  - `install_twice.cs` (`__INSTALLER__`, `__OUT__`): runs an installer twice and records both reports.
  - `skin_dry_run.cs` (`__GAME__`, `__PREFAB__`, `__OUT__`): runs the skin painter on a loaded copy and lists what it would change.
  - `measure_layout.cs` (`__PREFAB__`, `__WINDOW__`, `__OUT__`): preferred and actual heights of a window's children.
  - `TEST_NAMESPACE=<Game>.Tests run_playmode_tests.sh <TestClass>...`: runs PlayMode test classes one after another and prints pass counts and
    failures (run it in the background).
  - `crop.ps1`: crops a 4K capture to look at details (`powershell -NoProfile -ExecutionPolicy Bypass -File`).
