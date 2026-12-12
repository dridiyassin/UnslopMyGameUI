---
name: umgui
description: UnslopMyGameUI (UMGUI). Deslop a game's UI screen - HUD, inventory, shop, crafting or upgrade panel, save and load slots, settings, pause and main menu, dialog, tooltip or any new panel - in Unity (uGUI or UI Toolkit), Godot, Unreal or a web or canvas game. Fewer words, pictures and cards in justified grids on darker shelves, marks drawn in the game's own medium instead of generic chips and plates, bold only where it carries the screen, only the actions that work, windows that fit, built as a repeatable in-place change with tests and before/after captures. Use it whenever the user asks to deslop, unslop, declutter, clean up, polish, restyle, simplify or redesign a game's UI screen, panel, window, menu, HUD or prefab, says one looks crowded, wordy, sloppy, generic or AI-made, or hands over a screen "to see how you do it", even if the word deslop never comes up. For game UI, prefer it over web-focused unslop and design-taste skills.
---

# UnslopMyGameUI (UMGUI)

Game UI turns into "slop" in a way players recognise at a glance: every element sits on its own plate or chip, lists
carry headings and subheadings, names end in state words ("Slot 2 - empty", "- locked"), stats are written out where
a picture would do, buttons that do nothing are greyed out instead of gone, windows have strips of empty background,
everything is bold or in tracked capitals, and the look is a generic dark-glass or flat panel that could belong to
any game. It reads as unfinished, or as made by a machine.

This skill removes it with one pattern. The pattern was worked out screen by screen on a medieval workshop game (its
HUD, its shop ledger, its save slots, its settings) and then carried over unchanged to other games with very
different looks. The user expects you to apply it on your own when handed a screen: decide, build, show before and
after captures, then iterate on short visual notes. Don't ask them to approve a list of changes first.

## 0. Learn the project first

- **Its rules beat this skill.** Read CLAUDE.md, AGENTS.md, saved memories and the design doc before touching
  anything. Rules that often exist: no AI-generated art; assets edited in place, never rebuilt; copy rules (spelling,
  banned characters such as the em dash, sentence case); commit policy; whether the editor may be stopped or driven.
- **How its UI is built.** Prefabs or scenes edited by hand, prefabs built by editor scripts, UI laid out at runtime
  in code, UXML and USS, Godot scenes and themes, UMG widgets, HTML and CSS. Make the change the way the project
  makes UI. When the UI is authored assets that people edit (prefabs, scenes, widgets), change them in place through
  an idempotent editor tool (step 3). When it is built in code, change the code.
- **Its restylers.** Skin appliers, theme passes, polish scripts, global style sheets, a "build all UI" menu:
  anything that runs over the screen after you and could undo your look. Grep the screen's object and component
  names in editor and tool code, and in the tests, now.
- **Its medium.** Ask what the UI would be made of if it existed in the game's world (lens 4 below). If the game
  already has a strong, deliberate theme (a dark sci-fi HUD, say), keep it: the word, layout, picture and type rules
  transfer unchanged to any theme. The medium is the game's own, never this skill's.
- **Its tests.** The test framework, how to run it from the shell, and how a screenshot can be captured.

When the project says nothing, these defaults hold:

- No AI-generated art. Textures and marks are made in code (`assets/unity/Editor/MarkTextures.cs` is one
  generator) or come from the team's own art.
- Never overwrite-rebuild an asset other people edit. Switch old parts off instead of deleting them.
- Tunables live in serialized fields or data assets (ScriptableObjects, Resources, theme files), with tooltips.
- Don't commit unless asked. Don't stop Play mode, close a scene or restart the editor without asking.
- Don't fan out parallel subagents for this without asking: screen work is sequential and burns the session limit.

## The workflow

Keep a task list with these steps. Do not show the user a half-finished screen: verify and look at your own
captures first.

### 1. Study the screen as it is

- Read the screen's panel and view scripts, find what opens it (main menu, pause menu, a station in the world), and
  which assets nest it. Check that the nesting assets keep no overrides inside it (Unity:
  `scripts/unity/prefab_overrides.cs`); if they do, your in-place edits may be masked there.
- Dump the screen's tree (Unity: `scripts/unity/dump_prefab_tree.cs`) so you know every child, sprite, colour, font
  and layout value.
- Find what else touches it (the restylers above) and which tests reference it. Those tests will need updating too.
- Take a "before" capture. Write the screen's new test class first, with a capture test fed made-up data that covers
  every state the screen can show (full, empty, damaged, locked, current, affordable, not affordable...). Never show
  or touch the player's real saves or settings.

### 2. Diagnose with the five lenses

Go through the pattern below and write down every piece of slop and what replaces it, before changing anything.
Each line must become a concrete change. The worked example, a save and load window:

| Slop | What replaced it |
| --- | --- |
| A subheading under the window title | Cut: the title and the cards already say it |
| "Slot 2 - empty", "- damaged", "- playing" after names | The picture says it: a faint mark in an empty frame, a red pen cross, "Playing" on the picture's corner |
| The word "money" before an amount | The game's currency mark |
| A current-quest line on every slot | Cut: nobody picks a save by its quest |
| Rows of text (name, date, playtime) | Cards with a picture of the game world, taken when it saved |
| A greyed-out Load on an empty slot | Hidden |
| A wordy "Delete" button | A small danger button with a bin drawn in the game's medium |
| A third of the window empty background | The window is as tall as its cards |

### 3. Build it

- **Runtime code.** Add new fields as optional and keep the old layout working when they are empty
  (`public bool IsCard => picture != null;`). Give the panel an entry point that shows any data
  (`panel.Show(infos, activeSlot, shots)`) so tests can feed it made-up states. New tunables get tooltips.
- **One tool per change.** For authored UI, an editor tool (Unity: an "installer", skeleton in
  `references/unity-ugui.md`) that:
  - edits the asset in place (never deletes and rebuilds it),
  - switches old parts off instead of deleting them, so other people's references still resolve,
  - restyles a part once, keyed on something the restyle adds, so later hand edits survive,
  - settles every run only the values nobody tunes by hand (a grid's cell size),
  - logs only what it changed, as sentences, so a second run says "nothing left to do",
  - is hooked into the project's "build all UI" step after the restylers, so it has the last word.
  For UI built in code, the code is the tool: same rules in spirit.
- **Teach, don't fight.** When a restyler would undo your look, give it a keep-rule (a list of kept font materials,
  "an image on this sprite keeps its tint", "skip views that are cards") instead of re-applying your values after it
  every run.
- **Textures** come from a generator in code that can remake a file in place and keep its asset ID, so every
  reference survives a redraw.

### 4. Verify

1. Compile with no errors (Unity: recompile and wait for it to finish).
2. Run the tool twice (Unity: `scripts/unity/install_twice.cs`): the first run lists the changes, the second must say
   "nothing left to do".
3. Run every restyler that touches the screen on a loaded copy (Unity: `scripts/unity/restyle_dry_run.cs`): nothing
   may differ. Then run them for real: version control must show no asset changed but yours.
4. When a size is in question, measure the layout with the screen switched on (Unity:
   `scripts/unity/measure_layout.cs`).
5. Run your tests and every suite that touches the screen (Unity: `scripts/unity/run_playmode_tests.sh`, in the
   background).
6. Look at the "after" captures yourself, crop to check details (`scripts/crop.ps1` or `scripts/crop.py`), and fix
   what looks off: unequal card widths, ornaments over content, text clipped or wrapping, an empty strip, a window
   that grew, a small object that reads as an empty slot. Rerun.

Parts already converted are not restyled again (the restyle-once key). When the design changes after the first
conversion, update the tool for fresh builds and apply the new values once to the existing asset with a small
script.

### 5. Report and iterate

- Send the before shot and the after shots (Claude Code: `SendUserFile`, display "render"), with the states named in
  the caption.
- In the closing message, group what changed under the five lenses: what was cut and why, what was added, and what
  is not verified (a feature that would only show in a real save, say). Say whether anything is committed.
- Record it where the project records changes (a design doc section, a changelog) with the real numbers, the tool's
  menu path, and the test pass counts. Save a memory of any new rule the user taught you.
- Then iterate. The user answers with short visual notes ("closer", "bolder, make it pop", "like written in ink",
  "scratched a little"). Read them as the pattern applied harder, not as literal pixel requests, and keep every
  earlier rule while you apply them.

## The pattern: five lenses

### 1. Cut words, keep what is needed now

- Drop subtitles, captions over obvious things, explanations of settings, section headings ("Coin bags") and
  suffixes that describe state ("- empty", "- playing"). Tabs, pictures, numbers and the look already say it.
- Detail moves behind a hover card, a held key (Tab for details on a HUD) or one description line, never onto the
  surface.
- Names on the surface are short; the picture carries the amount ("Mixed bag", not "Mixed Bag of 20"); the hover
  keeps the full name. Merge cards that talk about one thing.
- Money is the game's currency mark next to the number, never the word "money" or "cost:".
- A HUD shows only what the player needs this second. Everything else waits for a key.

### 2. Layout

- Group with tabs instead of headed lists. The important buttons are big (tabs around 270 x 64 at 1080p, card
  actions 46 to 50 tall with a bold label).
- Items are cards: a plate with padding inside; the picture in a darker frame on a backdrop of its own; any amount in
  the picture's corner with no chip (hidden when it is one); the name close under the picture; the action under that
  on a tall bar.
- Cards sit in a justified grid: one fixed width for every card, the leftover width shared between them, no empty
  strip on the right (Unity: `assets/unity/JustifiedGrid.cs`).
- A content area gets a shelf of its own, darker than the cards on it (a tint around 0.56, 0.5, 0.45 on a warm
  plate), its list clipped inside the frame.
- Show only the actions that work: hide a button that would do nothing instead of greying it out; fade a card that
  cannot be used here (alpha about 0.55). Mark the current one (a frame drawn small, a word on its picture).
- A window is as tall as what it holds, with no empty background (Unity: `assets/unity/LayoutHeightFitter.cs`).
- Floating HUD text has no plate; an outline or soft shadow in the font keeps it readable.

### 3. Pictures over text

Prefer a picture to a line of stats: shop and inventory cards show the item itself (a render of its model or its
icon), save slots show a picture of the game world taken when it saved, a key binding shows the key drawn as a key.
When there is no picture yet, show a faint mark in the medium on the backdrop, not an empty box. Size a picture from
the sprite's tight bounds, not its texture: icon renders often have wide transparent margins, and a small object
then reads as an empty slot.

### 4. Look: the game's medium, not chips

First pick the medium: what the UI would be made of in the game's world. Some starting points:

| Game | Surfaces | Marks |
| --- | --- | --- |
| Medieval, fantasy, crafting | Aged paper, vellum, dark wood | Ink rings, ink washes, pen crosses, wax seals |
| Sci-fi, space | Smoked glass, brushed metal | Etched hairlines, corner brackets, scanline washes |
| Underwater, industrial | Brass, wet steel, sonar glass | Gauge needles, phosphor rings, grease-pencil marks |
| Cozy farm, life sim | Wood, linen, kraft paper | Stitches, chalk, stamped labels |
| Noir, detective | Manila folders, typed sheets | Typewriter text, red pencil circles, rubber stamps |
| Horror | Stained cloth, rusted metal | Scratches, smears, torn tape |

Then:

- Surfaces feel alive: procedural mottle, grain, stains and wear, never flat colour. They can carry meaning (paper
  dirtier for older eras, metal more worn for older gear).
- Marks are drawn in the medium: a hand-drawn ring for a choice, filled with a wash when it is the current one, a
  light wash and a small grow on hover so it reads as clickable, faint and crossed out when locked. Damaged things are
  crossed out in red. Icons are drawn with the same pen.
- Controls are in the medium too: a switch becomes a drawn box with a tick in it; a short list of choices is written
  out with the chosen word circled; a long list keeps its dropdown on a drawn line; keys sit in drawn boxes; a
  feature toggle is a picture, faded and crossed out when off; a name field is the title on a drawn line.
- Generic chips, pills, glossy plates, glows, gradients and metal coins on paper read as slop.

### 5. Type

- The game's display font, sentence case, no forced capitals or letter spacing.
- One weight by default. Bold only where it carries the screen (names, prices, actions, numerals), and only through a
  heavier preset of the font (Unity TextMeshPro: a material with `_FaceDilate` about 0.22, plus a drop-shadow variant
  for light words on dark cards; `assets/unity/Editor/BoldFontPresets.cs`), never a synthetic bold style.
- Inks: on a dark card a light ink (0.95, 0.915, 0.85) and a soft ink (0.78, 0.74, 0.67); a damaged red (0.96, 0.56,
  0.46); a gold for "current" (0.98, 0.8, 0.42). On light surfaces use the theme's own ink, with its exact values
  (`Color32`), or a polish pass that snaps colours will report changes on your screen.
- Icons are tinted with the same ink as the words next to them.

## Gotchas that cost time before

- Restylers often style by name. Never give a new element a name the skin keys on (grep it first); expect a button
  named "Delete" to be painted as the danger button, which is what a delete wants.
- A polish pass may turn any plate with a row layout into a "quiet row" (no plate). Put a shelf's plate on a child of
  its own.
- A size fitter on a window with a background image asks the image too, and the window grows to the sprite's height.
  Fit the window to its layout group alone.
- A row layout gives cards different widths when their text differs. Use a fixed-cell justified grid.
- Rendering a picture from the player's camera disturbs its temporal anti-aliasing history: render a hidden copy.
- Capture tests should be skipped unless a flag file exists, rather than marked explicit: test filters often skip
  explicit tests.
- Never edit code while a test run is going (the editor recompiles under it), and never run two editor jobs at once.
- Engine specifics (Unity's fake null, ScrollRect viewport resets, inactive prefab roots, shell quoting) are in
  `references/unity-ugui.md`.

## Files in this skill

- `references/unity-ugui.md`: Unity uGUI and TextMeshPro, where the pattern was built. The installer skeleton, the
  card and shelf recipe with real numbers, bold presets, marks drawn in code, a window that fits, the runtime view,
  the test class with made-up data and a capture, and Unity gotchas. Read it before writing a Unity installer.
- `references/other-engines.md`: how each piece maps to Unity UI Toolkit, Godot, Unreal UMG and web or canvas UI.
- `assets/unity/`: drop-in code. Change the namespace to the project's.
  - `JustifiedGrid.cs`: a GridLayoutGroup that shares leftover width between its cells.
  - `LayoutHeightFitter.cs`: makes a window as tall as its layout group wants, ignoring its background image.
  - `Editor/MarkTextures.cs`: procedural marks (pen strokes, rings, washes, crosses, boxes, ticks, loops, lines) and
    a backdrop, written as sprites, remade in place keeping their GUIDs.
  - `Editor/BoldFontPresets.cs`: makes the bold and bold-shadow material presets of a TextMeshPro font.
- `scripts/unity/`: copy a script to a scratch folder, replace its `__PLACEHOLDERS__`, run it in the editor (the
  `unity` CLI's `unity command eval_file --file <absolute path>`, a Unity MCP run-command tool, or paste it into an
  editor menu item and ask the user to click it), then read the text file it writes.
  - `dump_prefab_tree.cs` (`__PREFAB__`, `__OUT__`): every child with its anchors, sprites, colours and fonts.
  - `prefab_overrides.cs` (`__PREFAB__`, `__FOLDER__`, `__OUT__`): which prefabs nest it, and their overrides inside it.
  - `install_twice.cs` (`__INSTALLER__`, `__OUT__`): runs an installer twice and records both reports.
  - `restyle_dry_run.cs` (`__PREFAB__`, `__RESTYLE__`, `__OUT__`): runs a restyler on a loaded copy and lists what it
    would change.
  - `measure_layout.cs` (`__PREFAB__`, `__WINDOW__`, `__OUT__`): preferred and actual heights of a window's children.
  - `run_playmode_tests.sh <TestClass>...`: runs PlayMode test classes one after another through the `unity` CLI and
    prints pass counts and failures (set `UMGUI_TEST_NAMESPACE`; run it in the background).
- `scripts/crop.ps1` (Windows) and `scripts/crop.py` (Pillow): crop and scale a region of a capture to look at
  details.
