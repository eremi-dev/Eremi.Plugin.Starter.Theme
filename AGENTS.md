# AGENTS.md — Eremi theme plugin

Instructions for coding agents working in this repository. Read this file completely before the first change.
Step-by-step guides live in [`agents/`](agents/README.md).

This repository starts as the **Eremi Theme Starter**: a plugin that does nothing but ship a **theme** — colours, and if
wanted sizes, corner radii, fonts and glyphs — for the Eremi app. No tool, no settings page, no strings, no server half.
For a plugin with its own views or data use the **Eremi Plugin Starter** (worked example) or the **Eremi Plugin Starter
Minimal** (empty, structured) instead.

---

## 1. First: is this a fresh copy of the template?

1. **`PLUGIN-BRIEF.md` exists in the repository root** → the theme has been set up. Read it first and keep it current.
2. **No `PLUGIN-BRIEF.md`, and the template identity is still in place** (`"pluginId": "plugin-starter-theme"` in
   `Plugin/Eremi.StarterTheme.Plugin.Pack/plugin.json`, `"id": "starter-theme"` in `Theme/theme.json`) → offer the
   first-run setup before changing anything:

   > This looks like a fresh copy of the Eremi theme template. I can ask a few questions about the look you want, note
   > the answers in `PLUGIN-BRIEF.md`, rename the template and fill in `theme.json`. Three quick things first:
   > 1. Shall we talk in <your language> or in English (like the files)?
   > 2. Do you want me to edit the theme while you look at the result — or do you edit it and I check?
   > 3. **A) Quick start** (name, colours, light/dark, feel) · **B) Detailed** (brand, colours, contrast, density and
   >    shape, glyphs) · **C) Skip for now**?

   Ask it in the language the user wrote in. Then follow [`agents/first-run.md`](agents/first-run.md).
3. **No `PLUGIN-BRIEF.md`, but the plugin has its own identity** (another `pluginId` and theme `id`) → an existing theme
   plugin that took over this template's guides. Do not run the questions; offer to **write the brief from
   `theme.json` and `plugin.json`** and let the user confirm it ([`agents/first-run.md`](agents/first-run.md), *Existing
   theme*). Never rename an existing theme: users' theme choice refers to its ids.

**In cases 2 and 3, check the Eremi documentation tools as well** (`eremi_docs_*`, section 6). If they are not available,
offer to connect them **in the same first message**, before `theme.json` is edited: without them you guess token names
and values. The installed Eremi is the server; for Claude Code it is one command (the path of the default installation
per system is in `.vscode/launch.json`; Eremi → *Settings → General → Documentation* shows the exact one):

```bash
claude mcp add --scope user eremi-docs -- "<path to Eremi>" --docs-mcp
```

Run it for the user only after they agree, then ask them to start a new session — an assistant loads its tools when it
starts. Other assistants: <https://docs.eremi.org/#/dev/en/v1.0.0/docs-mcp>.

### Working with the user

- Chat language and working mode are recorded in `PLUGIN-BRIEF.md`; everything written to the repository stays English.
- Many theme authors are designers, not programmers. Talk about colours, contrast, spacing and corners, not about JSON;
  edit `theme.json` yourself, then say what changed and how to see it (*Settings → Appearance* in Eremi). Explain a term
  the first time: *surface* = background areas, *foreground* = text, *role colours* = primary/secondary/… accents,
  *metrics* = sizes and corner radii, *glyphs* = icons.
- When the developer edits the theme and you check: verify contrast (WCAG 2.2 AA for text on every surface and `On…`
  text on role colours), unknown keys (the loader reports them), and that only files inside the theme folder are
  referenced. Propose fixes; do not rewrite unasked.

---

## 2. What is different from every other plugin

| | Other plugins | This one |
|---|---|---|
| Projects | DTO · API · GUI · Pack | **GUI · Pack** |
| Theme files | — | **`Content` + `CopyToOutputDirectory`** (loose files), never `AvaloniaResource` |
| Registration | `PluginCatalog.Register(options)` | **`options.AddTheme<Plugin>()`** — the whole `Plugin.cs` |
| Strings | `Strings.csv` | none — the theme's name lives in `theme.json` |

**A theme is read as a file, not as an embedded resource.** The loader resolves glyph paths against the theme's
**folder**, and that folder is also the boundary: a theme may only point at files inside it. The packaging step copies the
whole output folder, so `Theme/**` marked `CopyToOutputDirectory` sits next to the DLL after installation.

> ⚠️ Switch `Theme/**` to `AvaloniaResource` and the plugin breaks **silently**: it builds, it loads, and the theme never
> appears in the list.

No business logic, no data, no code beyond `Plugin.cs`: building a theme means editing `Theme/theme.json`.

---

## 3. Files

| File | Role |
|---|---|
| `Plugin/Eremi.StarterTheme.Plugin.GUI/Plugin.cs` | One line: `options.AddTheme<Plugin>()`. Leave it as it is (unless you ship a second theme, below). |
| `Plugin/Eremi.StarterTheme.Plugin.GUI/Theme/theme.json` | **The theme.** Fully commented; the comments are the reference for every section. |
| `Plugin/Eremi.StarterTheme.Plugin.GUI/Theme/glyphs/` | Optional custom SVG glyphs. |
| `Plugin/Eremi.StarterTheme.Plugin.Pack/plugin.json` | Identity: own `guid`, `folderName`, `pluginId` (without them Eremi neither installs nor loads the plugin), and `version` when the version is kept by hand. |
| `Plugin/Eremi.StarterTheme.Plugin.Pack/PluginPackage.targets` | The version written into the package, and the local package command. Leave it as it is. |
| `Plugin/Directory.Build.props` | `EremiPluginName` — must equal `folderName`; `EremiPacksVersion` — the one version of `Eremi.Plugin.GUI.Pack` (section 7); `EremiPluginVersionMode` — where the version comes from (below). |
| `tools/rename.cs` | Renames the template to your theme plugin, once ([`agents/rename.md`](agents/rename.md)). |

---

## 4. Editing the theme

`theme.json` has two levels — use the simple one first:

- **Simple:** `mode` (`dark` / `light`), `neutrals` (`surface`, `foreground`) and `roles` (`primary`, `secondary`,
  `tertiary`, `success`, `warning`, `danger`, `information`). Eremi derives the whole landscape from them — hover and
  pressed states, focus rings, selection, inputs, navigation, links, text on coloured surfaces.
- **Detailed:** `overrides` for single colour tokens (`Eremi…`) and `metrics` for sizes, radii, spacing and fonts. Only
  set what the derived value gets wrong; every override is one more value to keep consistent. Unknown keys are reported
  when Eremi loads the theme.
- **Contrast:** body text on `surface` needs at least 4.5 : 1, large text and icons 3 : 1 (WCAG 2.2 AA). Check
  `foreground`, the `On…` colours and `EremiTextSecondary`/`Muted` against their backgrounds.
- **Two variants (light and dark):** one theme, two files with the **same `id`** — one with `"mode": "light"`, one
  with `"mode": "dark"`. Add a second folder (e.g. `ThemeLight/theme.json`), mark it `Content` + `CopyToOutputDirectory`
  like `Theme/`, and register it with a second call `options.AddTheme<Plugin>("ThemeLight")`. Eremi lists the theme
  once, and its light/dark switch picks the file. A theme with a single variant fixes the app to that variant while it
  is active (the switch shows *Auto*).
- Look up token names before guessing them (section 6). The online Eremi gallery has a theme editor that exports exactly
  this format — a file designed there can replace `theme.json` directly.

How the theme behaves in Eremi: it appears in **Settings → Appearance** next to imported themes; it has no remove button
(uninstall the plugin instead); a theme the user imported with the **same `id`** wins over the plugin's; if the plugin is
removed while its theme is active, Eremi falls back to its default palette.

---

## 5. Build and try

```bash
dotnet build Plugin/Eremi.StarterTheme.Plugin.sln            # Debug
dotnet build Plugin/Eremi.StarterTheme.Plugin.sln -c Release # writes the installable package to Plugin/Pack/
dotnet test Plugin/Eremi.StarterTheme.Plugin.sln                        # the tests, once the plugin has a test project (CI runs them too)
dotnet format Plugin/Eremi.StarterTheme.Plugin.sln --verify-no-changes  # the same check as CI
dotnet format Plugin/Eremi.StarterTheme.Plugin.sln                       # fixes what the check finds
```

A package to install by hand, named `<plugin>-<version>.zip` (VS Code task *package the plugin* does the same and asks for
the folder); the last output line names the zip — tell the user that path:

```bash
dotnet build Plugin/Eremi.StarterTheme.Plugin.Pack/Eremi.StarterTheme.Plugin.Pack.csproj -c Release -t:PackagePlugin                       # → Downloads
dotnet build Plugin/Eremi.StarterTheme.Plugin.Pack/Eremi.StarterTheme.Plugin.Pack.csproj -c Release -t:PackagePlugin -p:PluginPackageDir=<folder>
```

**Version** (what Eremi compares to tell an update): `EremiPluginVersionMode` in `Plugin/Directory.Build.props` —
`manual` = `"version"` in `plugin.json`, raised by hand; `git` = from tags `v<major>.<minor>.<patch>` (on the tag `1.2.3`,
after it `1.2.4-dev.<commits>`, no tag `0.1.0-dev.<commits>`; no git → `plugin.json` with a warning). The build writes it
into the package's `plugin.json` only; never stamp it by hand or in a script.

The package holds `GUI/` (the DLL plus `Theme/`) and `plugin.json` — no `API/`.

Try it in the installed Eremi straight from the build output: **F5** in VS Code, the profile *Eremi* in Visual Studio or
Rider, or `dotnet run --project Plugin/Eremi.StarterTheme.Plugin.GUI`. This builds the plugin, checks that Eremi is
installed and not older than the Eremi package the plugin builds against (otherwise it stops with a sentence and the
download link <https://www.eremi.at/download/>), and starts Eremi with `--eremi-dev-plugins-root "<repo>/Plugin"` — the
only switch for development plugins. Tick the plugin in the development plugin checklist when a workspace opens (Eremi
warns before it loads a development build into a workspace that is not marked as a test environment, and offers a test
copy), pick the theme under *Settings → Appearance* and walk through a few screens: lists, forms, dialogs, the dashboard,
disabled controls. Eremi installed somewhere else: README, *Try it in Eremi*.

A theme has no server half, so it needs **no test server**: it looks the same in offline and online workspaces. If the
user asks how to test online, say so — the local test server of the other plugin templates only matters for plugins with
a server half.

---

## 6. Eremi documentation

An installed Eremi ships its documentation as a local, read-only MCP server (`Eremi --docs-mcp`, tools `eremi_docs_*`),
matching the installed version — including the theme format and every token. **Use it before guessing** a token name or a
value: `eremi_docs_search` → `eremi_docs_read`. If the tools are not available, offer to connect them **once, at the
start** (section 1): Eremi → *Settings → General → Documentation* shows the command for the installation,
<https://docs.eremi.org/#/dev/en/v1.0.0/docs-mcp> explains it for every assistant. If the user declines, use the online
developer documentation — never search Eremi's assemblies for token names instead.

---

## 7. Rules

- Everything in this repository is English (identifiers, comments, docs).
- **Standalone:** the repository builds on its own after cloning, against `Eremi.Plugin.GUI.Pack` only — never a
  reference to Eremi source or another plugin.
- One `README.md` per project (`.csproj`), in English.
- The Eremi plugin package (`Eremi.Plugin.GUI.Pack`) comes from nuget.org like every other package — no extra feed, account or secret.
  It is referenced at exactly one version, `EremiPacksVersion` in `Plugin/Directory.Build.props`
  (`Version="[$(EremiPacksVersion)]"`, never a floating range). That version decides the oldest Eremi the theme runs in,
  so raising it is the user's decision: ask, and only when their Eremi is new enough for it (F5 stops with
  EREMI1002 otherwise). The packages count their own versions, not Eremi's.
  `.github/workflows/ci.yml` builds and checks the format on every pull request; `release.yml` — started by hand only
  (*Actions → release → Run workflow* with a tag such as `v1.0.0`; pushing a tag starts nothing) — builds the package with
  the tag's version and attaches it to a GitHub release.
- Keep `Plugin.cs` free of logic; a theme is data.
- Never put fonts, glyphs or images into the theme without a licence that allows redistribution; note the licence in
  `Theme/glyphs/README.md` or next to the file.
- The `guid` in `plugin.json` and the `id` in `theme.json` never change once released — users' theme choice refers to them.
- When the structure or a rule changes, update this file, the affected `README.md` and `PLUGIN-BRIEF.md` in the same change.

## 8. Task guides

| Task | Guide |
|---|---|
| First-run setup, `PLUGIN-BRIEF.md` | [`agents/first-run.md`](agents/first-run.md) |
| Rename the template to your theme plugin (`tools/rename.cs`) | [`agents/rename.md`](agents/rename.md) |
| Take over a newer version of the template | [`agents/update-from-template.md`](agents/update-from-template.md) |
