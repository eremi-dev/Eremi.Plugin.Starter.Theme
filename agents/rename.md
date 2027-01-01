# Rename the template to your theme plugin

Run once, right after the first-run questions, on a clean working tree.

| Name | Template value | Example | Option of `tools/rename.cs` | Rule |
|---|---|---|---|---|
| Namespace / project prefix | `Eremi.StarterTheme` | `Contoso.NightTheme` | `--prefix` | `<Company>.<Plugin>`; never start with `Eremi.`; **keep the endings** `.Plugin.GUI` / `.Plugin.Pack` — Eremi finds the plugin by the file name ending `.Plugin.GUI.dll` |
| Plugin id / folder name | `plugin-starter-theme` | `contoso-night-theme` | `--id` | kebab case, unique, stable forever |
| Theme name | `Theme Starter` | `Contoso Night` | `--name` | shown under *Settings → Appearance* (also the plugin's display name) |
| Theme id | `starter-theme` | `contoso-night` | `--theme-id` | in `theme.json`; the user's theme choice refers to it — never change it after release; default: the plugin id |
| Repository name | `Eremi.Plugin.Starter.Theme` | `Contoso.NightTheme` | `--repo` | default: the prefix |
| Plugin GUID | `5f94aad4-…` in `plugin.json` | a **new** GUID | (always) | identifies the plugin forever |

## 1. Run the rename tool

From the repository root, with the names from the brief:

```bash
dotnet run tools/rename.cs -- --prefix Contoso.NightTheme --id contoso-night-theme --name "Contoso Night" --theme-id contoso-night
```

Add `--dry-run` first to see every replacement and rename without changing anything. The tool replaces the template's
names in every text file (keeping encoding and line endings), renames the project folders, `.csproj` files and the
solution — also when an editor has them open —, deletes the old build output, writes a new `guid` into `plugin.json`,
sets the theme `id` and `name` in `theme.json`, renames the git remote `origin` to `template` when it still points at the
Eremi template ([`update-from-template.md`](update-from-template.md)), records the template in `PLUGIN-BRIEF.md`, runs
`dotnet format` and lists every line that still says "Starter". It refuses to run on uncommitted changes to tracked
files (`--force` overrides) and on a repository that was renamed already.

## 2. What is left to do by hand

1. **Version:** set `"version"` in `plugin.json` to the first version (default `1.0.0`), and `EremiPluginVersionMode` in
   `Plugin/Directory.Build.props` as the brief says (*Version*): `manual` or `git`. With `git`, the version in
   `plugin.json` is only the fallback for builds without git.
2. **README.md:** a short description of the new theme.
3. **Repository files:** `CONTRIBUTING.md`, `SECURITY.md`, `SUPPORT.md`, `CODE_OF_CONDUCT.md`, `.github/CODEOWNERS`,
   `.github/ISSUE_TEMPLATE/` and `.github/PULL_REQUEST_TEMPLATE.md` describe the template repository. Ask the user
   whether to adapt them for the plugin's own repository or delete them. Their links now point to
   `github.com/eremi-dev/<repository name>` (the tool lists them; `--owner <account>` sets the owner right away) — fix
   the owner to the user's account or organisation, and keep links to eremi.org (those are about Eremi itself).
   Keep `.github/workflows/`, then check: the branches in `ci.yml`, `codeql.yml` and `.github/dependabot.yml`
   (`target-branch: dev`) exist in the new repository — use its default branch otherwise, or Dependabot reports a
   configuration error; `allow-licenses` of the dependency review in `ci.yml` matches the licences the plugin may depend
   on; `scorecard.yml` publishes a score only for a public repository — delete it for a private one.
4. **Own repository:** when the user has one, `git remote add origin <url>`; never push to the `template` remote.

## Check

- `git grep -n -i "starter"` shows nothing unintended (lines that name the other templates stay).
- `dotnet build Plugin/<Prefix>.Plugin.sln -c Release` succeeds and
  `dotnet format Plugin/<Prefix>.Plugin.sln --verify-no-changes` passes; the theme appears under the new name in Eremi.
