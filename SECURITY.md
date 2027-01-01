# Security policy

This repository is a template. Plugins built from it are copies: they do not receive fixes on their own. When an
advisory is published here, compare your plugin with the current `main` and take the fix over.

## Supported versions

| Version | Supported |
|---|---|
| Current `main` | ✅ |
| Older states, and copies made from them | ❌ — compare with `main` |

## Reporting a vulnerability

Please **don't open a public issue**. Report it privately, in one of these ways:

- **E-mail** to [office@eremi.org](mailto:office@eremi.org), or
- the page **[Report a vulnerability](https://www.eremi.at/sicherheit/)** on the Eremi website, or
- **GitHub**: tab *Security* → *Report a vulnerability* in this repository, where it is switched on.

Tell us the product and version, the steps to reproduce it and what an attacker could do with it.

We confirm that we received your report **within 5 working days**. Please **don't publish anything about the
vulnerability before it is fixed**; we agree on the date with you. Then we publish a GitHub Security Advisory (with a
CVE where it applies) — so developers who copied the template learn about it — and credit you, unless you prefer
not to be named. We take no action against anyone who reports in good faith.

## Scope

In scope is what a plugin inherits from this template, for example:

- project settings that put more than the theme into the package,
- guides in `AGENTS.md` or `agents/` that lead a developer or a coding agent to insecure code,
- the workflows in `.github/workflows/` (permissions, untrusted input).

Out of scope: Eremi itself, the Eremi plugin packages and other Eremi plugins (report those through
[the Eremi website](https://www.eremi.at/sicherheit/)), and plugins other developers built from this template (contact
their authors).
