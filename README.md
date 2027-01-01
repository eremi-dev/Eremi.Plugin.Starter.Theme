<div align="center">

# 🎨 Eremi Theme Starter

**Give [Eremi](https://eremi.org) your own look — and ship it as a plugin anyone can install.**

[![License: MIT](https://img.shields.io/badge/license-MIT-green.svg)](LICENSE)
[![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/download/dotnet/10.0)
[![One file to edit](https://img.shields.io/badge/edit-theme.json-F59E0B)](Plugin/Eremi.StarterTheme.Plugin.GUI/Theme/theme.json)

</div>

Eremi is an app for teams that grows with plugins. A **theme plugin** changes how it looks — colours, and if you like
sizes, corner radii, fonts and icons — and nothing else. This repository is a complete theme plugin where **the only
file you edit is `theme.json`**: no screens to build, no server part, no programming needed. Change two colours and you
already have a coherent theme; go into detail only where you want to.

> [!TIP]
> Want a plugin with its own pages or data instead? Use **Eremi Plugin Starter** (worked example) or **Eremi Plugin
> Starter Minimal** (empty canvas). The [templates page](https://docs.eremi.org/#/dev/en/v1.0.0/templates) compares all
> three.

## ✨ What you get

| | |
|---|---|
| 🎨 **A complete starting theme** | every value Eremi understands, filled with the shipped *Eremi Dark* look and explained line by line |
| ✌️ **Two colours are enough** | a background and a text colour carry every surface, text level, fill and border |
| 🎯 **One colour per role** | primary, success, warning, danger, … — Eremi works out hover, pressed and disabled states itself |
| 📐 **Fine-tuning when you want it** | single colours, sizes, corner radii, spacing, fonts and your own icons |
| ▶️ **F5 starts Eremi with your theme** | VS Code, Visual Studio, Rider or `dotnet run` — with a version check |
| 🤖 **Ready for coding assistants** | [`AGENTS.md`](AGENTS.md) and guides in [`agents/`](agents/README.md) — talk about colours, the assistant edits the file |
| 📦 **One-command package** | the installable zip, named with its version, straight into your Downloads folder |
| 🚢 **GitHub workflows** | build and format check, and a release by hand that attaches the installable package |

## 🚀 Quick start

1. **Install Eremi** from <https://www.eremi.at/download/> and the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).
2. **Get your own copy** of this repository — on GitHub with **Use this template** (a repository of your own, without
   the template's history), or:

   ```bash
   git clone https://github.com/eremi-dev/Eremi.Plugin.Starter.Theme.git my-theme
   ```

3. **Open the folder** in VS Code (with the C# Dev Kit extension), or open `Plugin/Eremi.StarterTheme.Plugin.sln` in
   Visual Studio or Rider.
4. **Press F5.**
   - VS Code: *Eremi with this plugin*
   - Visual Studio / Rider: start the profile *Eremi* of `Eremi.StarterTheme.Plugin.GUI`
   - Terminal: `dotnet run --project Plugin/Eremi.StarterTheme.Plugin.GUI`

Eremi opens with your theme plugin. When you open a workspace, **tick the plugin** in the list of development plugins,
then choose the theme under **Settings → Appearance**. Use a workspace marked as a **test environment** — the setup guide
offers that when you create one. A **Development** badge in the title bar shows that your build is running.

> [!NOTE]
> A theme has no server part, so there is **no test server to set up**: it looks the same in offline and online
> workspaces.

5. **Give it your names** — your coding assistant does this during its first questions; by hand it is one command:

   ```bash
   dotnet run tools/rename.cs -- --prefix Contoso.NightTheme --id contoso-night-theme --name "Contoso Night" --theme-id contoso-night
   ```

   It also renames the git remote `origin` to `template`, so you never push to the template by accident. Details:
   [`agents/rename.md`](agents/rename.md).

## 🖌️ Make it yours

Open [`Theme/theme.json`](Plugin/Eremi.StarterTheme.Plugin.GUI/Theme/theme.json). Every section is explained right
there (`icons` is the one you add yourself); anything you delete simply stays as Eremi ships it.

| Section | What it changes |
|---|---|
| `id` · `name` | the theme's identity and the name people see — give both your own |
| `mode` | `dark` or `light`: which way hover and pressed states move |
| `neutrals` | **two colours** — `surface` (backgrounds) and `foreground` (text) |
| `roles` | **one colour each** for primary, secondary, tertiary, success, warning, danger, information |
| `overrides` | single colours, only where the derived one is not what you want |
| `metrics` | sizes, corner radii, spacing and fonts |
| `icons` | *optional, add it yourself:* your own SVG icons from [`Theme/glyphs/`](Plugin/Eremi.StarterTheme.Plugin.GUI/Theme/glyphs/README.md) |

Save, press F5 again and look around: lists, forms, dialogs, the dashboard, disabled buttons.

> [!TIP]
> **Prefer sliders to typing?** The *Theming* page of the Eremi Showcase lets you set colours and sizes visually and
> download the result. It is exactly this format — drop the file in as `Theme/theme.json`.

> [!IMPORTANT]
> **Keep text readable.** Body text needs a contrast of at least **4.5 : 1** to its background, large text and icons
> **3 : 1** (WCAG 2.2 AA). Check the text colour on every background and the text on coloured buttons.

## 🤖 Working with a coding assistant

Many theme authors are designers, not programmers — that is fine. [`AGENTS.md`](AGENTS.md) tells any AI coding
assistant that reads it how a theme plugin works. On a fresh copy it **asks a few questions first**: which language you
want to talk in, whether it edits the theme while you look or checks your own edits, and a quick start (name, colours,
light or dark, feel) or a detailed one (brand, contrast, density, shape, icons). It notes the answers in
`PLUGIN-BRIEF.md`, renames the template and fills in `theme.json` for you.

**Connect Eremi's documentation first.** Eremi ships its own documentation for assistants — including every theme
value — matching your installed version. Without it an assistant guesses. For Claude Code it is one command (Eremi →
*Settings → General → Documentation* shows it with your path filled in):

```bash
claude mcp add --scope user eremi-docs -- "<path to Eremi>" --docs-mcp
```

Other assistants (Cursor, VS Code, Claude Desktop): [Docs for your coding assistant](https://docs.eremi.org/#/dev/en/v1.0.0/docs-mcp).
The assistant offers to set it up too, when it notices the documentation is missing.

## 🗂️ What's inside

| Path | What it is |
|---|---|
| [`Plugin/Eremi.StarterTheme.Plugin.GUI`](Plugin/Eremi.StarterTheme.Plugin.GUI/README.md) | 🎨 the plugin: `Theme/theme.json`, `Theme/glyphs/` and one line of C# you never touch |
| [`Plugin/Eremi.StarterTheme.Plugin.Pack`](Plugin/Eremi.StarterTheme.Plugin.Pack/README.md) | 📦 the plugin's identity (`plugin.json`) and the installable package |
| [`agents/`](agents/README.md) | 🤖 guides for coding assistants: first-run questions, renaming, template updates |
| `tools/` | ✏️ `rename.cs`: renames the template to your theme plugin, once |
| `.vscode/` · `.github/` | ▶️ F5 configuration · CI, release and dependency updates |

## 🔨 Build and ship

```bash
dotnet build Plugin/Eremi.StarterTheme.Plugin.sln -c Release   # installable package: Plugin/Pack/plugin-starter-theme.zip
```

### 📦 A package to install

One command builds the zip you install in Eremi and puts it where you find it:

```bash
dotnet build Plugin/Eremi.StarterTheme.Plugin.Pack/Eremi.StarterTheme.Plugin.Pack.csproj -c Release -t:PackagePlugin
```

It lands in your **Downloads** folder as `plugin-starter-theme-<version>.zip`; the last line of the output shows the full path.
Somewhere else? Add `-p:PluginPackageDir=<folder>`. In VS Code: *Terminal → Run Task… → package the plugin* asks for
the folder (leave it empty for Downloads).

### 🔢 The version

Eremi compares versions to tell an update from the installed theme plugin, so every package carries one. You choose where it
comes from — one line in [`Plugin/Directory.Build.props`](Plugin/Directory.Build.props):

| `EremiPluginVersionMode` | The version comes from | You do |
|---|---|---|
| `manual` *(default)* | `"version"` in `Plugin/Eremi.StarterTheme.Plugin.Pack/plugin.json` | raise it before each release |
| `git` | your git tags: on `v1.2.3` → `1.2.3`, three commits later → `1.2.4-dev.3`, no tag yet → `0.1.0-dev.<commits>` | tag a release — nothing to edit |

The version goes into the package only; your `plugin.json` stays as it is. Without git (a zip download of the repository)
`git` falls back to `plugin.json` and says so.

### 🚀 Release on GitHub

Releases start by hand: *Actions → release → Run workflow*, with a tag such as `v1.0.0`. The workflow runs the checks,
builds the package with that version, creates the tag and attaches the zip to a GitHub release. Pushing a tag on its own
starts nothing.

> [!NOTE]
> With `manual`, raise `"version"` in `plugin.json` to the release version first — otherwise the release still uses the
> tag, but warns. With `git`, the tag *is* the version.

> [!WARNING]
> Before you publish, give the theme its own `id` in `theme.json` and the plugin a fresh `guid` in `plugin.json` — and
> never change either afterwards: people's theme choice refers to them. Fonts, icons and images in the theme need a
> licence that allows passing them on.

## ❓ FAQ and troubleshooting

<details>
<summary><b>"Eremi is not installed" (EREMI1001)</b></summary>

The build looks for Eremi in its default place: Windows `%LOCALAPPDATA%\Programs\Eremi` (also found through the
installed-apps list), macOS `/Applications/Eremi.app` or `~/Applications/Eremi`, Linux `~/.local/share/eremi` or `/opt/eremi`. A plain build only
warns; starting stops with this message and the download link.

Installed somewhere else? Set the MSBuild property `EremiAppPath` (for example in `Plugin/Directory.Build.props`) or the
environment variable `EREMI_APP_PATH` to the Eremi folder or program. For VS Code, also change `program` in
`.vscode/launch.json` and `EremiAppPath` in `.vscode/tasks.json` — both must point to the same Eremi.

</details>

<details>
<summary><b>"Your Eremi is older than the packages this plugin builds against" (EREMI1002)</b></summary>

Update Eremi from <https://www.eremi.at/download/>. The other way round is always fine: a newer Eremi runs an older
plugin.

</details>

<details>
<summary><b>"Cannot check the version of the Eremi at …" (EREMI1003)</b></summary>

Your Eremi is an older install that does not tell its version yet. It starts anyway; if the theme does not show up,
update Eremi.

</details>

<details>
<summary><b>Eremi warns before opening my workspace</b></summary>

On purpose: a development build should not touch real data. Eremi asks every time you load a development build into a
workspace that is not a **test environment**, and offers to create a test copy. Mark the workspace you design in as a
test environment, and the warning stays away.

</details>

<details>
<summary><b>The theme builds, but it does not appear under Settings → Appearance</b></summary>

Check that you ticked the plugin when the workspace opened. And keep the `Theme` folder as *Content* in the project file
(as shipped): Eremi reads the theme as a file next to the plugin, so turned into an embedded resource it builds and loads
but never shows up.

</details>

<details>
<summary><b>Why is there no delete button for my theme?</b></summary>

A theme from a plugin belongs to the plugin — uninstalling the plugin removes it. If someone imported a theme with the
same `id` by hand, theirs wins, so an update of your plugin never overwrites their own choice.

</details>

<details>
<summary><b>Can my icons travel with the theme?</b></summary>

Inside the plugin, yes. When a theme is pushed to a workspace, only colours and measurements travel — icon files
stay on the computer that made the theme. Icon paths must stay inside the theme folder.

</details>

<details>
<summary><b>macOS: does the debugger work with the installed Eremi?</b></summary>

Yes, signed or not. A theme has no code to step through, though: use **Run Without Debugging** (`Ctrl+F5`) or `dotnet run`,
and read the log in `~/Library/Application Support/Eremi/Logs` if the theme does not show up.

</details>

<details>
<summary><b>How do I rename the template to my own theme?</b></summary>

Your coding assistant does it during the first-run setup. By hand, one command —
`dotnet run tools/rename.cs -- --prefix <Company>.<Theme> --id <plugin-id> --name "<Name>" --theme-id <theme-id>` —
renames everything and sets a fresh `guid`; [`agents/rename.md`](agents/rename.md) lists what is left.

</details>

## 📄 License

This template is released under the [MIT License](LICENSE): copy it, change it and ship your theme under any licence you
like. The Eremi plugin package it builds against (`Eremi.Plugin.GUI.Pack`) is not covered by it — see the package
licence on nuget.org.

## 🤝 Contributing

Improvements to the template itself are welcome — see [CONTRIBUTING.md](CONTRIBUTING.md). Help with your own theme:
[SUPPORT.md](SUPPORT.md) · Security: [SECURITY.md](SECURITY.md).
