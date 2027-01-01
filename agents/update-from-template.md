# Take over a newer version of the template

The Eremi templates keep improving: agent guides, the F5 start, the test server scripts, CI, packaging, code-style rules.
A plugin made from a template does not get these changes on its own. This guide brings them over, without touching the
plugin's own code, identity or data.

Use it when the user asks for it, when a guide here refers to something the repository does not have, or when the user
starts working with an older plugin again. Work on a branch, one change the user can review.

## 1. Find the template and where the plugin started

| Template | Repository | Prefix in the template |
|---|---|---|
| Eremi Plugin Starter | `https://github.com/eremi-dev/Eremi.Plugin.Starter` | `Eremi.Starter` |
| Eremi Plugin Starter Minimal | `https://github.com/eremi-dev/Eremi.Plugin.Starter.Minimal` | `Eremi.StarterMinimal` |
| Eremi Theme Starter | `https://github.com/eremi-dev/Eremi.Plugin.Starter.Theme` | `Eremi.StarterTheme` |

- `PLUGIN-BRIEF.md` → *Template* names the template and the commit the plugin was made from (`tools/rename.cs` writes
  it). No such line: the git remote `template` (also set by `tools/rename.cs`), or ask the user which template they
  started from. A plugin that never was a copy of a template has no start commit: compare whole files (step 3) and
  record the template commit you compared against (step 5), so the next update has one.
- Fetch the template's released state:

  ```bash
  git remote add template <repository url>     # only if the remote does not exist yet
  git fetch template main
  ```

## 2. See what changed since then

```bash
git diff --stat <start commit> template/main       # the list of changed files
git diff <start commit> template/main -- <path>     # one file
```

The start commit is in the template's history, which `git fetch template main` just brought in. If the plugin was made
with GitHub's *Use this template* button, its own history does not contain the template's commits, but the fetch does,
so the same commands work.

## 3. Sort every changed file into one of three groups

| Group | Files | What to do |
|---|---|---|
| **Take over as is** | `agents/*.md` (except `rename.md`, see below), `dev-server/`, `.gitattributes`, `Plugin/*.Plugin.Pack/PluginPackage.targets` | Copy the template's version. Then put back the plugin's names where the file names the template (the prefix in paths), and point the *Worked example* lines (`agents/add-operation.md`, `agents/database.md`) at the plugin's own code — or delete such a line when the plugin has nothing like it. |
| **Merge by hand** | `AGENTS.md`, `README.md` files, `.editorconfig`, `.vscode/tasks.json`, `.vscode/launch.json`, `.github/workflows/*.yml`, `.github/dependabot.yml`, `Plugin/Directory.Build.props`, the `.csproj` files, `NuGet.config` | Show the template's change to the user next to the plugin's version and carry over only the change (a new rule, a new task, a new workflow step, a new property). Keep everything the plugin added on purpose: its own tasks and workflow steps (tests, for example), launch entries, `.editorconfig` sections, properties. In the workflows, `SOLUTION:` names the plugin's solution; in `dependabot.yml`, `target-branch` is a branch the plugin's repository has. |
| **Only in a fresh copy** | `tools/rename.cs`, `agents/rename.md` | They turn a fresh copy of the template into a new plugin. Update them only where the plugin still has them; never add them to a plugin that does not — an existing plugin's identity never changes. `agents/README.md` and `first-run.md` name `rename.md` without linking it, so nothing points nowhere. |
| **Leave alone** | everything the plugin owns: `plugin.json`, the contract, operations, views, `Localization/Strings.csv`, migrations, `docs/`, `store/`, `PLUGIN-BRIEF.md`, and the template's demo code | Never copy. The template's demo code is an example, not part of the plugin. |

Paths: the template uses its own prefix (table in step 1), the plugin its own (`Plugin/<Prefix>.Plugin.*`). Map one to
the other; never create folders with the template's prefix.

## 4. Check the result

- `dotnet format Plugin/<Prefix>.Plugin.sln`, then `dotnet build Plugin/<Prefix>.Plugin.sln` without warnings; tests if
  the plugin has any. New code-style rules can turn into errors: fix the code, do not switch the rule off unasked.
- `git grep -n "Eremi.Starter"` finds nothing outside this guide and `tools/rename.cs`.
- The plugin starts with F5 and works as before (AGENTS.md section 5).
- Raising `EremiPacksVersion` is **not** part of a template update: it decides the oldest Eremi the plugin runs in. Ask
  the user separately.

## 5. Record it

Update the *Template* line in `PLUGIN-BRIEF.md` to the template commit you took over (`git rev-parse --short
template/main`), and say in the commit message which template version it was. Next time, step 2 starts from there.
