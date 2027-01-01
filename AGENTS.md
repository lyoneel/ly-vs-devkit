# ly-vs-devkit

Rules for agents working in this repository. This repository is self-contained:
build, test, live checks, official-template updates, and the `/lydev` and
`/lyagent` command guide are described here. Keep this command guide inside
this repository.

## Session start

1. Pull first: `git pull --ff-only` inside this folder.
2. The mod id, project folder, assembly, Cake ProjectName, Makefile MOD_ID, and
   `lydevkit.sln` are `lydevkit`. The display name is Ly's DevKit.

## Version

When this repository is updated, bump `version` in `lydevkit/modinfo.json` by at
least the minor number and reset the patch number to 0. `0.5.0` becomes `0.6.0`.
A major bump is allowed for a major release. A patch-only bump does not satisfy
this rule. Put the new version first in `docs/release-notes.md`. The release zip
name follows the new version. The status reply in `DevKitCommand.Status` names
the same version.

## Build and verify

1. `make test` first: the game-free harness in `tests/DevKitTest` pins catalogs,
   parsers, and config clamps.
2. `make build` next (`./build.sh`, CakeBuild). `make clean` removes `bin`, `obj`,
   `Releases` and the test output.
3. Live checks follow `docs/testing.md` on a scratch data path. Never test against
   a live production server.
4. Never kill the dedicated server. Stop it with `/stop`.
5. `bin/`, `obj/`, `Releases/` and `ModConfig/` are generated or runtime output and
   are never committed. The runtime config lives in
   `<dataPath>/ModConfig/lydevkit.json`.
6. `make link` and `make test-server` need `MODS_DIR` and `DATA_PATH` for the
   server under test. `VINTAGE_STORY` must point at the game install.
7. CI lives in `ci/build.sh`, with thin wrappers in `.gitlab-ci.yml` and
   `.github/workflows/ci.yml`. Each forge reads its own wrapper.
   `ci/game-version` pins Vintage Story 1.22.8. When `VINTAGE_STORY` is unset, CI
   downloads the official dedicated-server tarball and checks `ci/game-sha256`.
   Pipelines run on merge requests, `master`, `public`, and tags.
   A tag `v` plus the `modinfo.json` version publishes the zip as a forge release.

## Hard rules

1. The whole `/lydev` command, including status, requires `controlserver`.
   `/lyagent` requires the same privilege.
2. Log and chat replies start with `lydevkit: ` and carry no curly braces.
3. Target framework is net10.0. `modinfo.json` keeps `side` as `server` and
   `requiredOnClient` as false, and `ShouldLoad` is true only for the server side.
4. This mod is server-side only. It never patches Harmony.
5. Dress and kit armor write character slots and call `MarkDirty`. Never call
   `TryFlipWith` on a bare `DummySlot`.
6. Weather changes go through `WeatherSystemServer`, not `/weather` or `/executeas`.

## How an agent uses the commands

The player-facing command writeup is `README.md`. This section is the agent
procedure for the same commands.

1. Drive a scratch dedicated server from its stdin fifo. Write one console
   command per line. The scratch path used by `docs/testing.md` is
   `/tmp/vs-lydevkit-live`, fifo `/tmp/vs-lydevkit-live.stdin`, port `42420`.
2. Confirm the mod loaded: the log contains `lydevkit: started`, then
   `/lydev status` replies with the version and the stored kit.
3. When a joined player must see or fight, check `/time`. If the clock is in
   night, send `/time set day` and `/time stop`.
4. Console `/lydev` changes already write the result to game chat. Skip
   `/announce` for those predictable changes. Use `/announce` for a step the
   mod does not announce.
5. Watch `<dataPath>/Logs/server-main.log` for:
   - `lydevkit: chat NAME: message` when a player types in chat
   - `lydevkit: agent NAME: message` when a player or the console runs
     `/lyagent`
6. A missing player name means every online player. Name the player when the
   check is about one person. If nobody is online, player commands reply
   `lydevkit: no online players`.
7. After a rebuild, stop the scratch server with `/stop`, wait until the
   process exits and the port is free, then boot again. Ask the tester to
   rejoin.
8. Never run these commands on a live production server.

## Command guide for agents

Every command below needs `controlserver`. The dedicated-server console can
run the same lines. Catalogs of clothing, armor, backpacks, and creatures are
in `README.md` and `docs/usage.md`.

### Status

```text
/lydev
/lydev status
```

Use this after boot and after a kit field change. The reply names version,
weather presence, armor, tools, backpack, extras, and auto. Status is not
broadcast to game chat.

### Dress

```text
/lydev dress <set>
/lydev dress <set> <player>
```

Dress replaces clothes and armor. Replaced pieces are destroyed. Use `naked`
to strip. Use a clothing set such as `hunter` for clothes with empty armor.
Use `copper` or another metal shortcut, or a full armor set such as
`plate-steel`, for commoner clothes plus that armor.

For a live dress check, name the tester and then read character slots, or ask
the tester what they see.

### Kit

```text
/lydev kit
/lydev kit <player>
/lydev kit <preset>
/lydev kit <preset> <player>
/lydev kit armor <set|none> [player]
/lydev kit tools <metal|none> [player]
/lydev kit backpack <tier|none> [player]
/lydev kit extras <on|off> [player]
/lydev kit auto <on|off>
```

The kit is one global setting. Default: armor copper, tools copper, backpack
sturdy, extras on, auto on.

- Bare `/lydev kit` reapplies the stored kit.
- A combined preset (`copper`, `tinbronze`, `bismuthbronze`, `blackbronze`,
  `iron`, `meteoriciron`, `steel`, `gold`, `silver`) stores armor and tools
  together, turns extras on, sets backpacks to sturdy, dresses the player, and
  applies the kit.
- `armor`, `tools`, `backpack`, and `extras` store the value and apply the kit.
  With no player named, they apply to every online player.
- `kit auto` only stores the join and respawn switch.

When auto is on, the kit applies on first join, later rejoin, and death
respawn. Armor is worn. Empty bag slots, and bag slots whose bags are empty,
receive the stored backpack. A filled bag stays. Tools and extras go to the
hotbar, then backpack storage. A leftover drops only when both are full.

After a kit apply, confirm armor on the body, bags in empty bag slots, and
tools in inventory. A successful auto kit logs and chats
`lydevkit: kit applied on <name>`.

### Weather

```text
/lydev weather clear
/lydev weather rain
/lydev weather thunder
/lydev weather storm
```

Weather needs no player. Send it from the console. Judge the result by what
the joined player sees. The vanilla `/weather` readout can lag behind the
visible sky.

### Spawn and clear

```text
/lydev spawn <creature> [count] [here|near <blocks>|at <x> <y> <z>] [player]
/lydev clear
```

Count is 1 to 16. Near radius is 1 to 32. `here` is the default. `here` and
`near` place beside the named player, or beside every online player when no
name is given. `at` uses HUD numbers, places once, and ignores a player name.

Named creatures: `hen`, `rooster` or `chicken`, `sheep` or `ram`, `wolf`,
`hare`, `drifter`, `bowtorn`. A raw entity code works when the world has it.

`/lydev clear` removes only the creatures this mod spawned.

Set daylight before asking a joined player to fight a spawned hunter.

### Day

```text
/lydev day
```

Day sets 12:00 and asks the clock to hold. On 1.22.8 the clock reached noon
and kept moving until `/time stop`. After `/lydev day`, read `/time`. If the
clock is still moving, send `/time stop`.

### Vitals

```text
/lydev heal [amount] [player]
/lydev food [amount] [player]
/lydev satiety [amount] [player]
/lydev nutrition [fruit|vegetable|protein|grain|dairy|all] [amount] [player]
/lydev temp [celsius] [player]
/lydev stability [percent] [player]
```

Run vitals checks in Survival.

- Bare heal refills health. A number sets current health, clamped to 0 through
  max health.
- Food and satiety are the hunger bar. Bare food or satiety refills. A number
  sets saturation. Nutrient bars stay unchanged. Hunger 100% means the hunger
  bar is full.
- Bare nutrition, or `all`, refills all five nutrient bars. A named nutrient
  refills or sets that bar. Nutrition does not change the hunger bar.
- Bare temp restores 37 C. A number clamps to 31 through 45. Drift continues.
- Bare stability refills the cyan gear to 100. A number must be 0 to 100.
  Drift continues.

A missing amount refills. A missing player name applies to every online player.

### Agent messages

```text
/lyagent <message>
```

Use `/lyagent` when the tester needs to talk to the agent from the game. The
console line is `lydevkit: agent NAME: message`. Ordinary player chat is
`lydevkit: chat NAME: message`. Watch those two prefixes. An empty `/lyagent`
returns `lydevkit: usage: /lyagent <message>`.

The console can also send `/lyagent <message>`. That line is named `console`.

## Live check order

A short scratch pass after a command or kit change:

```text
/lydev status
/lydev dress copper <name>
/lydev kit copper <name>
/lydev kit backpack sturdy
/lydev weather storm
/lydev spawn wolf 1 near 8 <name>
/lydev heal <name>
/lydev food <name>
/lydev satiety <name>
/lydev nutrition fruit 200 <name>
/lydev nutrition all <name>
/lydev temp 32 <name>
/lydev stability 25 <name>
/lydev clear
/lydev day
/lyagent hello from game
```

Record passed live rows in `docs/testing.md`. Player-facing change text goes
in `docs/release-notes.md`.

## Official template and Cake updates

Run this when Anego publishes a newer Vintage Story mod template, when the game moves to a
new .NET target, or when restore reports a NuGet vulnerability in the Cake host.

Run it when any of these is true:

1. A `make build` restore prints `NU1903` or `NU1904` for a Cake transitive package
   such as `NuGet.Common`, `NuGet.Packaging`, or `NuGet.Protocol`.
2. The installed or published template versions move:
   `VintageStory.Mod.BasicTemplate`, `VintageStory.Mod.Templates`.
3. The game or the wiki says the target framework changed.
4. `dotnet list ZZCakeBuild/CakeBuild.csproj package --outdated` shows a newer
   `Cake.Frosting` than the pin recorded below.

A vulnerability in the Cake host stays in the build tool. It is not copied into the
shipped mod zip. Still refresh it: restore warnings hide real mod warnings, and the
official template is the supported pin.

Read these live. Do not trust a remembered version number.

| Source | What it pins |
|--------|----------------|
| NuGet `VintageStory.Mod.BasicTemplate` | `ZZCakeBuild/` layout used by this repository |
| NuGet `VintageStory.Mod.Templates` | `CakeBuild/` layout of the full `vsmod` template |
| GitHub `anegostudios/VSdotnetModTemplates` | source of those NuGet packages |
| GitHub `anegostudios/vsmodtemplate` | older sample repo; confirm it still matches the NuGet package |
| Wiki [Preparing For Code Mods](https://wiki.vintagestory.at/Modding:Preparing_For_Code_Mods) | .NET SDK and target-framework migration notes |

```bash
curl -fsSL https://api.nuget.org/v3-flatcontainer/vintagestory.mod.basictemplate/index.json
curl -fsSL https://api.nuget.org/v3-flatcontainer/vintagestory.mod.templates/index.json
```

Unpack the newest BasicTemplate package into a scratch directory and read the Cake project:

```bash
# replace VERSION with the newest value from the index
curl -fsSL -o /tmp/vs-basic.nupkg \
  "https://api.nuget.org/v3-flatcontainer/vintagestory.mod.basictemplate/VERSION/vintagestory.mod.basictemplate.VERSION.nupkg"
unzip -p /tmp/vs-basic.nupkg content/VintageStoryBasicMod/ZZCakeBuild/CakeBuild.csproj
unzip -p /tmp/vs-basic.nupkg content/VintageStoryBasicMod/ZZCakeBuild/Program.cs
unzip -p /tmp/vs-basic.nupkg README.md
```

Also read the template `*.csproj`, `Properties/launchSettings.json`, `build.sh`,
`build.ps1`, and `modinfo.json`. Take any README or wiki upgrade instruction into
account before editing this repository.

Adopt from the official template:

1. `ZZCakeBuild/CakeBuild.csproj` target framework.
2. Cake package pins: `Cake.Frosting`, `Cake.Json`, `Newtonsoft.Json`.
3. `AppendTargetFrameworkToOutputPath` on the Cake project when the template sets it.
4. `ZZCakeBuild/Program.cs` task graph, after keeping this repository's `ProjectName`.
5. `build.sh` and `build.ps1`, which must stay the standard one-liners.
6. The mod project's `TargetFramework`, matching the shipped game assemblies.
7. `Properties/launchSettings.json` when the template changes the client or server
   launch line.

Keep this repository's own shape even when a fresh template differs:

1. References stay limited to what the mod code imports.
2. `<Private>false</Private>` stays lower case.
3. `modinfo.json` keeps the local key order and the measured game dependency.
4. Do not turn on `<Nullable>enable</Nullable>` as part of a Cake sweep.
5. Makefile, ignore block, tests, and docs stay as they are unless the template
   change actually requires a plumbing edit.
6. A mod id or solution rename stays its own change.

If a vulnerability is reported and the official template has not moved yet, still
raise Cake only as far as a released Cake version whose `NuGet.*` pins clear the
advisory, then record that pin below. Prefer the official template pin when it
already clears the advisory. Do not bump a single transitive package such as
`NuGet.Common` under an older `Cake.Frosting`. `Cake.NuGet` owns that version.

After the pin change:

1. `git pull --ff-only`
2. `make test`
3. `make build`
4. Confirm restore no longer reports the advisory that started the update.
5. Confirm `Releases/lydevkit/` and `Releases/lydevkit_<version>.zip` exist.
6. Update the pin table below.

Never test against a live production server as part of this update.

Current recorded pins, last measured against the official 1.22 templates:

| Item | Pin |
|------|-----|
| Template packages | `VintageStory.Mod.BasicTemplate` 1.22.1, `VintageStory.Mod.Templates` 1.22.0 |
| Cake host TFM | `net10.0` |
| `Cake.Frosting` | 6.1.0 |
| `Cake.Json` | 7.0.1 |
| `Newtonsoft.Json` | 13.0.4 |
| Cake `NuGet.*` | 7.3.0 through Cake.Frosting 6.1.0 |
