# 📦 Eremi.StarterTheme.Plugin.Pack

Holds the plugin's **identity** and builds the **installable package**. No code of its own.

## 🪪 Identity: `plugin.json`

| Field | Meaning |
|---|---|
| `guid` | the plugin's permanent identity — give your copy a fresh one, then never change it |
| `pluginName` | the plugin's display name |
| `pluginId` / `ids` | the plugin id |
| `version` | the plugin's version (`1.2.3`) — read when `EremiPluginVersionMode` is `manual`, see below |
| `folderName` | the install folder, the same as `EremiPluginName` in `Plugin/Directory.Build.props` |

Without `guid` and `pluginId` Eremi neither installs nor loads the plugin. Two plugins that share a `guid` cannot be
installed side by side.

## 📦 The package

```bash
dotnet build Plugin/Eremi.StarterTheme.Plugin.sln -c Release
```

writes `Plugin/Pack/plugin-starter-theme.zip` — the file you install in Eremi — with `GUI/` (the plugin and its `Theme/`
folder) and `plugin.json`, with the version and `minHostSurface` (the Eremi the theme needs) written in. There is no
`API/` folder: a theme has no server part. Your source `plugin.json` is never changed.

To get a copy you can find, named with its version:

```bash
dotnet build Plugin/Eremi.StarterTheme.Plugin.Pack/Eremi.StarterTheme.Plugin.Pack.csproj -c Release -t:PackagePlugin
dotnet build Plugin/Eremi.StarterTheme.Plugin.Pack/Eremi.StarterTheme.Plugin.Pack.csproj -c Release -t:PackagePlugin -p:PluginPackageDir=<folder>
```

The first puts `plugin-starter-theme-<version>.zip` into your Downloads folder (Windows, macOS and Linux), the second into
`<folder>` (a relative folder counts from where you run the command). The last line of the output names the file. In VS
Code the task **package the plugin** does the same and asks for the folder. A normal build never copies anything there.

The release workflow (`.github/workflows/release.yml`, started by hand with a tag such as `v1.0.0`) builds the same
package with the tag's version and attaches it to a GitHub release.

> [!TIP]
> For a store listing, add a `store/` folder next to `plugin.json` (`store.json`, `icon.png`, `screenshots/*.png`,
> `description.md` — all optional); the package picks it up.

## 🔢 The version

Eremi compares the package's version with the installed one to tell an update. One switch in
`Plugin/Directory.Build.props` decides where it comes from:

| `EremiPluginVersionMode` | Version | Example |
|---|---|---|
| `manual` *(default)* | `"version"` in `plugin.json` — you raise it before a release | `1.2.3` |
| `git` | the git tags `v<major>.<minor>.<patch>` | on `v1.2.3`: `1.2.3` · 3 commits later: `1.2.4-dev.3` · after `v2.0.0-beta.1`: `2.0.0-beta.1.dev.1` · no tag yet: `0.1.0-dev.<commits>` |

- **Uncommitted changes** do not change the version; the build only says that they are in the package.
- **No git** (or a zip download of the repository without `.git`): `git` uses `plugin.json`'s version and says so in one
  warning — the build never fails for it. A shallow clone gets a warning too (the version may be too low).
- **Release:** the workflow passes the tag as `-p:EremiPluginReleaseVersion=<version>`. With `manual` the package gets the
  tag's version and the build warns if `plugin.json` says another; with `git` the workflow first puts the tag on the
  commit it builds, so the tags give exactly that version — anything else stops the build.
- **Valid versions** are two to four numbers with an optional pre-release (`1.2.3`, `1.2.3-beta.1`); anything else stops
  the build. Pre-releases sort below their release (`1.2.4-dev.3` < `1.2.4`) — publish plain versions to your users and
  keep the `-dev` ones for testing.
- The logic lives in [`PluginPackage.targets`](PluginPackage.targets).
