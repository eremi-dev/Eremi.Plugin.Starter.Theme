# 🎨 Eremi.StarterTheme.Plugin.GUI

The whole theme plugin. It adds **one theme** to Eremi and nothing else — no pages, no settings, no texts.

## 📁 What's inside

| File | What it is |
|---|---|
| `Theme/theme.json` | ✏️ **the theme — the file you edit**, explained section by section |
| `Theme/glyphs/` | your own SVG icons, if the theme uses any ([how](Theme/glyphs/README.md)) |
| `Plugin.cs` | one line, `options.AddTheme<Plugin>()` — you will not need to change it |
| `Properties/launchSettings.json` | the start profile *Eremi* for Visual Studio and Rider |

## 👀 Where the theme shows up

Under **Settings → Appearance** in Eremi, in the same list as themes imported by hand. Two differences:

- it has **no delete button** — it belongs to the plugin, and uninstalling the plugin removes it;
- if someone imported a theme with the **same `id`**, theirs wins, so an update of your plugin never overwrites a
  choice they made themselves.

## 💡 Why the theme is a loose file

Every other Eremi plugin builds its pictures and texts into the DLL. A theme must not: Eremi reads it as a file and
looks up its icons **relative to that file's folder** — which is also the boundary, so a theme can only use files
inside it. That is why the project marks `Theme/**` as `Content` copied next to the DLL, and the package carries the
folder as it is.

> [!WARNING]
> Switch `Theme/**` to `AvaloniaResource` and the plugin breaks silently: it builds, it loads, and the theme never
> appears.

## ▶️ Run it

Press F5 (profile *Eremi*), or run `dotnet run --project Plugin/Eremi.StarterTheme.Plugin.GUI` from the repository
root — see the [repository README](../../README.md).
