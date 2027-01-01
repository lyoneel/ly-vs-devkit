# Contributing to Ly's DevKit

This project is open source under the MIT license. Contributions are welcome. The maintainer can reject a contribution, and has no obligation to accept it.

This document explains how to set up the development environment, follow the project
conventions, and submit changes.

> Main repository: https://gitlab.com/lyoneel/ly-vs-devkit
> Any other host that serves this repository is a mirror. Open issues
> and merge requests on GitLab.

## Development environment setup

This repository already follows the official Vintage Story code-mod layout. You do not
need to generate a new project from the templates. You do need the same toolchain the
official docs describe.

Read these official pages first:

1. [Preparing For Code Mods](https://wiki.vintagestory.at/Modding:Preparing_For_Code_Mods)
   for the .NET 10 SDK, the `VINTAGE_STORY` environment variable, and the template install.
2. [Setting up your Development Environment](https://wiki.vintagestory.at/Modding:Setting_up_your_Development_Environment)
   for the Linux setup path.
3. [Creating A Code Mod](https://wiki.vintagestory.at/Modding:Creating_A_Code_Mod)
   for the official template workflow after the toolchain is in place.

The official templates are:

```bash
dotnet new install VintageStory.Mod.BasicTemplate
dotnet new install VintageStory.Mod.Templates
```

This repository uses the BasicTemplate Cake layout in `ZZCakeBuild/`. Template and Cake
pin updates live in `AGENTS.md`. Follow that procedure when Anego publishes a newer
template, when the game moves to a new .NET target, or when restore reports a Cake
vulnerability.

Then set up this checkout:

1. Install the .NET 10 SDK. Check with `dotnet --version`.
2. Install Vintage Story 1.22.8. Point `VINTAGE_STORY` at that install.
3. Clone the repository:

```bash
git clone https://gitlab.com/lyoneel/ly-vs-devkit.git
cd ly-vs-devkit
export VINTAGE_STORY=/path/to/vintagestory
```

4. Confirm the toolchain works:

```bash
make test
make build
```

`make test` needs `VINTAGE_STORY` for the game assembly references. It does not start
the game. `make build` writes `Releases/lydevkit` and `Releases/lydevkit_0.5.0.zip`.
`make help` lists every target. `make link` and `make test-server` also need `MODS_DIR`
and `DATA_PATH` for a local dedicated server. `make clean` removes `bin`, `obj`, and
`Releases`. Those generated folders stay out of git.

GitLab and GitHub CI run `./ci/build.sh`. That script downloads the official Vintage
Story 1.22.8 dedicated-server tarball when `VINTAGE_STORY` is unset, then runs
`make test` and `make build`. A local checkout can still point `VINTAGE_STORY` at an
existing install.

## Project layout

| Path | Content |
|------|---------|
| `lydevkit/src/` | Mod sources. Command parse, catalogs, and services |
| `lydevkit/modinfo.json` | Mod id, version, and server-only flags |
| `tests/DevKitTest/` | Game-free harness |
| `ZZCakeBuild/` | Official BasicTemplate Cake host |
| `ci/` | Shared CI scripts used by GitLab and GitHub |
| `Makefile` | `build`, `test`, `link`, `unlink`, `test-server`, `clean` |
| `docs/usage.md` | Operator commands and catalogs |
| `docs/testing.md` | Harness notes and scratch dedicated-server boots |
| `docs/release-notes.md` | Player-facing release text |
| `AGENTS.md` | Architecture rules, hard rules, command guide, and template updates |
| `CHANGELOG.md` | Public version history |
| `LICENSE` | MIT |

## Code style

- Match the existing C# in `lydevkit/src/`. Keep the current brace and naming style.
- Keep catalogs and parsers free of live-server side effects so `make test` can pin them.
- Log and chat replies start with `lydevkit: ` and carry no curly braces.
- Keep `modinfo.json` server-only: `side` is `server` and `requiredOnClient` is false.
- Do not patch Harmony.
- Every `/lydev` command, including status, requires `controlserver`. `/lyagent` requires
  the same privilege.
- Dress and kit armor write character slots and call `MarkDirty`. Never call
  `TryFlipWith` on a bare `DummySlot`.
- Weather changes go through `WeatherSystemServer`.

## Testing

```bash
export VINTAGE_STORY=/path/to/vintagestory
make test
make build
```

`make test` is the required check. A parser, catalog, or clamp change that breaks a
checked behaviour must fail this run.

Behaviour that needs a running server is covered by the boots in `docs/testing.md`. Those
boots use a scratch dedicated server. Pass that server as `MODS_DIR` and `DATA_PATH`. Never
test against a live production server.

A change that touches a command, a catalog, or a clamp needs a harness check. A change
that touches boot, dress, kit apply, weather, spawn, or vitals needs a boot note in the
merge request. The runtime config lives in `<dataPath>/ModConfig/lydevkit.json`, outside
this repository, and is never committed.

## Git workflow

1. The published default branch is `master`. Create a topic branch from it:

```bash
git checkout -b feat/my-change
```

2. Use conventional commit messages in the form `type: message`. Known types: `feat`,
   `fix`, `docs`, `test`, `refactor`, `chore`, `build`.
3. Keep each commit focused. One logical change per commit.
4. Rebase your branch on `master` before you open a merge request.
5. Never rewrite a published branch.

## Merge request process

1. Push your branch and open a merge request on GitLab against `master`.
2. Describe the change, why it is needed, and how you tested it. Include the `make test`
   result. If you ran a boot from `docs/testing.md`, name that boot.
3. Update documentation in the same change:
   - `README.md` for user-facing behaviour
   - `docs/usage.md` for operator commands
   - `docs/release-notes.md` for player-facing release text
   - `CHANGELOG.md` under `[Unreleased]` when the change is user visible
   - `AGENTS.md` when an architecture or hard rule changes
4. A maintainer reviews the merge request. Opening it does not guarantee a merge.

## Code review

Reviewers check for:

- Correctness of command parse, catalogs, kit apply, and vitals clamps.
- A harness check for every rule the change adds or moves.
- No Harmony patch, no live-server test, and no client-required flag.
- Documentation that still matches the code.
- No secrets, local machine paths, or live-server addresses in the diff.

Address review comments with new commits. Squash only if the maintainer who merges asks
for it.

## Onboarding

Read in this order:

1. `README.md` for what the mod does.
2. `docs/usage.md` for the operator surface.
3. `lydevkit/src/CommandParse.cs` for the command grammar.
4. `tests/DevKitTest/Program.cs` for the harness.
5. `AGENTS.md` for the hard rules, the command guide, and the template update procedure.

Good first changes:

1. Add a harness check for a boundary the current suite names but does not yet pin.
2. Clarify an operator sentence in `docs/usage.md` that the current command list leaves
   thin.
3. Fix a player-facing sentence in `docs/release-notes.md` that no longer matches
   `/lydev status`.

Ask questions in the merge request or in an issue on GitLab. A question in the open is
welcome, including a question about a first change.

## License

The project uses the MIT license. All contributions are submitted under the MIT license.
See [LICENSE](LICENSE) for the full text.
