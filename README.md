# UnslopMyGameUI (UMGUI)

A [Claude Code](https://claude.com/claude-code) skill that takes a game's UI screen and removes the "slop": the
crowded, wordy, chip-and-plate look that makes game UI read as unfinished or machine-made.

Hand it an inventory, a shop, the save slots, the settings page or the HUD, and it will:

- **cut words**: subtitles, headings over lists, state suffixes ("Slot 2 - empty"), explanations nobody reads;
- **lay it out as cards**: pictures in frames, one width for every card, justified grids on a darker shelf, big
  buttons for what matters;
- **put pictures over text**: the item itself, a screenshot of the save, a key drawn as a key;
- **draw marks in the game's own medium**: ink on paper for a medieval game, etched lines on glass for sci-fi,
  never generic chips, pills and glows;
- **show only the actions that work**: hide what does nothing, fade what can't be used here, fit the window to its
  content;
- **keep type honest**: the game's font, sentence case, one weight, bold only where it carries the screen;

and build it as a repeatable, in-place change (an idempotent editor tool in Unity) with tests, before and after
captures, and a short report of what changed and why. Then it iterates on short visual notes like "bolder" or
"like written in ink".

The pattern was worked out screen by screen on a medieval workshop game and has since been used unchanged on other
games with very different looks: the words, layout, picture and type rules transfer to any theme, and the look comes
from each game's own world.

## Install

### As a plugin (recommended)

In Claude Code:

```
/plugin marketplace add dridiyassin/UnslopMyGameUI
/plugin install umgui@unslop-my-game-ui
```

### As a plain skill

Copy the skill folder into your user skills (every project) or into one project's `.claude/skills`:

```bash
git clone https://github.com/dridiyassin/UnslopMyGameUI
cp -r UnslopMyGameUI/plugins/umgui/skills/umgui ~/.claude/skills/umgui
```

```powershell
git clone https://github.com/dridiyassin/UnslopMyGameUI
Copy-Item -Recurse UnslopMyGameUI\plugins\umgui\skills\umgui "$HOME\.claude\skills\umgui"
```

## Use

Ask in plain words, for example:

- "Deslop the inventory screen."
- "The shop panel looks crowded and AI-made, clean it up."
- "Here's the pause menu, see how you'd do it."

Or call it by name: `/umgui` (plain skill) or `/umgui:umgui` (plugin).

It reads the project's own rules first (CLAUDE.md, memories, design doc) and follows them over its defaults.

## Engines

| Stack | Support |
| --- | --- |
| Unity uGUI + TextMeshPro | Full: installer skeleton, card recipe with real numbers, drop-in components, editor scripts, PlayMode test and capture template |
| Unity UI Toolkit, Godot 4, Unreal UMG, web and canvas | The pattern and workflow, with a map of each building block to that stack |

## What's inside

```
plugins/umgui/skills/umgui/
  SKILL.md                        the workflow and the five lenses
  references/
    unity-ugui.md                 installer, cards and shelves, bold presets, marks, tests, Unity gotchas
    other-engines.md              how each piece maps to UI Toolkit, Godot, Unreal and the web
  assets/unity/                   drop-in C# (change the namespace to yours)
    JustifiedGrid.cs              a grid that shares leftover width between equal cells
    LayoutHeightFitter.cs         a window as tall as its content, not its background sprite
    Editor/MarkTextures.cs        procedural marks: pen strokes, rings, washes, crosses, boxes, ticks, loops, lines
    Editor/BoldFontPresets.cs     bold and bold-shadow material presets for a TextMeshPro font
  scripts/
    unity/*.cs                    editor snippets: dump a prefab, find nesting overrides, run an installer twice,
                                  dry-run a restyler, measure a layout
    unity/run_playmode_tests.sh   run PlayMode test classes through the unity CLI
    crop.ps1, crop.py             crop and scale a capture to check details
```

## Principles it holds by default

- No AI-generated art: textures and marks are made in code or come from the team's own art.
- Assets other people edit are changed in place, never rebuilt; old parts are switched off, not deleted.
- Nothing is committed unless you ask.

## License

[MIT](LICENSE)
