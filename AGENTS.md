# Agent instructions

These rules apply to every coding agent (Claude Code, Codex, Copilot and others)
working in this repository.

## Branches and releases

| Branch    | Purpose                         | A merge publishes                                  |
|-----------|---------------------------------|----------------------------------------------------|
| `develop` | Integration branch for all work | A **beta** package, e.g. `1.0.21-beta.4` (prerelease) |
| `master`  | Stable, released code           | A **stable** package, e.g. `1.0.21`                |

Both publish to NuGet.org and GitHub Packages and create a GitHub release
(`.github/workflows/onPushMaster.yml`). Versions are computed by
`.github/scripts/version.sh` from the latest stable `vX.Y.Z` tag.

## How to open a pull request

1. Branch from the latest `develop`:
   `git fetch origin develop && git checkout -b <your-branch> origin/develop`
2. Open the pull request with **base branch `develop`**. Never target `master`.
   With the GitHub API: `gh api repos/kristoffer-tungland/dRofusClient/pulls -f base=develop -f head=<your-branch> ...`
3. Wait for the `ci-passed` check. It runs the unit tests and builds and packs every
   package (all Revit versions included). A PR cannot be merged until it passes.
4. Keep the PR focused on one change. Fill in `.github/pull_request_template.md`.

Only the maintainer promotes `develop` to `master`, with a pull request from
`develop` into `master` merged as a **merge commit** (not squash or rebase), so the
two branches keep a shared history. Agents do not open release PRs unless asked.

### Version bumps

The default bump is a patch (`1.0.20` -> `1.0.21`). To bump the minor or major version,
put `(MINOR)` or `(MAJOR)` in a commit message (or the squash-merge message) of the
change that needs it. Only do this when the change calls for it, such as a breaking
public API change for `(MAJOR)`.

## Before you push

- Build: `dotnet build src/dRofusClient.sln`
- Unit tests: `dotnet test src/dRofusClient.Tests` and `dotnet test src/dRofusClient.Windows.Tests` (Windows only)
- `src/dRofusClient.Integration.Tests` needs a live dRofus database; CI does not run it.

## Code conventions

Follow `.github/copilot-instructions.md`: sync wrappers in `dRofusClient.Revit` for
every new public extension method, and XML docs plus `init` accessors for
`readOnly` properties on `dRofus*Dto` types.
