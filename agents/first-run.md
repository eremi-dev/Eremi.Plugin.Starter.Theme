# First-run setup (theme)

Use this guide when [`AGENTS.md`](../AGENTS.md) section 1 finds a fresh copy of the theme template and the user chose
**A) Quick start** or **B) Detailed**.

## How to ask

- One round at a time, numbered, then wait. Offer a default in brackets; "don't know" or "skip" takes the default.
- Colours may come as hex values, as names ("our dark green"), as a logo or a website to sample from — ask for whatever the
  user has, then propose concrete hex values and let them confirm.
- After the last round, repeat back the result in a few lines and ask for a yes before writing anything.

## Round 0 — always first, in one message

1. **Language for our conversation:** (a) <the user's language> · (b) English, like the files. [default: a]
2. **How do you want to work?** (a) the AI edits the theme while you look at the result · (b) you edit it and the AI
   checks · (c) mixed [default: a]
3. **Quick start (A), detailed (B) or skip (C)?** [default: A]

If the Eremi documentation tools are not available (AGENTS.md section 1), add a fourth question:

4. **Eremi's documentation for me:** "Eremi can hand its own documentation — every colour and size a theme can set, for
   your installed version — to me. It takes one command; then you start a new chat with me." (a) connect it now ·
   (b) later [default: a]

With (a), name the command for their system and run it once they agree; the next session starts again at round 0.

Use plain words (colours, background, text, corners, spacing); decide JSON details yourself.

Do not ask about testing online: a theme has no server half and needs no test server — it looks the same offline and
online.

## A) Quick start — five questions

1. **Name** of the theme and of the plugin, plus your company or developer name (for the namespace and the theme `id`).
2. **Main colours:** a primary (buttons, focus, links) and, if you have one, a secondary colour. [default: keep the template's]
3. **Light, dark or both?** [default: dark]
4. **Feel:** (a) as is · (b) more compact · (c) more spacious · (d) rounder · (e) sharper corners [default: a]
5. **Version:** "Eremi compares a plugin's version to tell an update. How do you want to keep it?" (a) **yourself in
   `plugin.json`** — you raise the number (e.g. `1.2.0`) before each release; simple · (b) **from git tags** — you tag a
   release (`v1.2.0`) and every build in between numbers itself (`1.2.1-dev.3`); good if you use git anyway. [default: a]
   *Sets `EremiPluginVersionMode` in `Plugin/Directory.Build.props` to `manual` (a) or `git` (b) during the rename.*

## B) Detailed — six rounds

**Round 1 — Brand:** Is the theme for a brand (logo, style guide, website)? Which colours and fonts does it prescribe?
Should Eremi feel like that brand, or only carry its accent?

**Round 2 — Colours:** background (`surface`) and text (`foreground`); primary, secondary, tertiary; do the status colours
(success, warning, danger, information) stay standard or follow the brand?

**Round 3 — Contrast and comfort:** light, dark or both? Normal or high contrast? Will it be used in bright rooms, at night,
on a projector? (Every pair is checked against WCAG 2.2 AA anyway.)

**Round 4 — Density and shape:** compact, normal or spacious? Corner radius: sharp, as is, round? Font: keep Eremi's or a
specific one (needs a licence that allows redistribution)?

**Round 5 — Glyphs:** keep Eremi's icons, or ship some of your own (SVG, same names as the ones they replace)?

**Round 6 — Version:** question 5 of the quick start (in `plugin.json` by hand, or from git tags).

## After the questions

1. Write `PLUGIN-BRIEF.md` in the repository root:
   ```markdown
   # <Theme name> — theme brief
   > Written during first-run setup on <date>. Coding agents read this first; keep it current.
   - Chat language: … · Working mode: AI edits / developer edits, AI checks / mixed
   - Plugin id: `…` · Namespace prefix: `…` · Theme id(s): `…` · Mode(s): dark / light
   - Colours: surface …, foreground …, primary …, secondary …, tertiary …, status …
   - Density / radius / font: …
   - Glyphs: none / list
   - Version: kept in plugin.json (manual) / from git tags (git)
   - Template: `eremi-dev/<template repository>` at commit `<short id>` (`tools/rename.cs` adds it)
   - Sources: brand guide, logo, website (with what was taken from where)
   - Open questions: …
   ```
2. Rename the template with `tools/rename.cs` and the names from the brief (`agents/rename.md`); it also records
   the template in the brief and renames the git remote `origin` to `template`.
3. Fill in `theme.json`: `mode`, `neutrals`, `roles` first; build, look at it in Eremi; only then `overrides`/`metrics`
   where the derived result is not right. For two variants add the second folder (AGENTS.md section 4).
4. Check the contrast of text on surfaces and of `On…` text on the role colours; report anything below AA.
5. **Show it in Eremi:** tell the user to press **F5** (VS Code; the profile *Eremi* in Visual Studio or Rider; or
   `dotnet run --project Plugin/<Prefix>.Plugin.GUI`), tick the plugin in the development plugin checklist and pick the
   theme under *Settings → Appearance*. No Eremi installed yet: <https://www.eremi.at/download/>.

## Existing theme (no brief yet)

AGENTS.md section 1, case 3. Read `theme.json` (ids, mode, colours, metrics, glyphs) and `plugin.json` (identity,
version), ask round 0 and only what the files cannot say (purpose, sources of the colours), then propose the brief in
the layout above with every value marked *(from files)* or *(assumed)*, and write it after the user's yes. Rename
nothing: the `guid` and the theme `id` are what users' theme choice refers to. If parts of this template are missing,
offer [`update-from-template.md`](update-from-template.md) as a separate step.
