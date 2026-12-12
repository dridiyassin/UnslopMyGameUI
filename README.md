# UnslopMyGameUI (UMGUI)

A [Claude Code](https://claude.com/claude-code) skill that deslops a game's UI screens: Unity uGUI prefabs such as a
shop ledger, save and load slots, settings, pause and main menu, the HUD, tooltips or any new panel.

It applies one pattern: fewer words, pictures and cards in justified grids on darker shelves, marks drawn in the
game's own style (paper and ink was the first game's), bold presets of the project's own font, only the actions
that work, windows that fit. Each change is built by an idempotent in-place installer, with
PlayMode tests and before/after captures.

## Install

### As a plugin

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

Ask in plain words ("deslop the inventory screen", "this panel looks crowded, clean it up"), or call it by name:
`/umgui` as a plain skill, `/umgui:umgui` as a plugin.

## What's inside

```
plugins/umgui/skills/umgui/
  SKILL.md                     the workflow, the pattern and the gotchas
  references/building-blocks.md  installer skeleton, card and shelf recipe, bold presets, drawn marks, tests, captures
  scripts/                     editor snippets and helpers (replace the __PLACEHOLDERS__ before running)
```

Paths and names in the skill use `<Game>` (and `__GAME__` in scripts) for your game's own folder and namespace.

## License

[MIT](LICENSE)
