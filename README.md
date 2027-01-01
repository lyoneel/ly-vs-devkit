# Ly's DevKit

Ly's DevKit is a server-only Vintage Story debug mod. An operator can dress a
player, apply a kit, change weather, spawn creatures, set health, food, satiety,
nutrition, body temperature, and temporal stability, hold daylight, clear those
spawns, and send `/lyagent` messages to the server console.

> Main repository: https://gitlab.com/lyoneel/ly-vs-devkit
> Any other host that serves this repository is a mirror. Open issues
> and merge requests on GitLab.

Version 0.5.0 is a server-only code mod for Vintage Story 1.22.8. The mod id is
`lydevkit`. Clients do not need the mod. Install it on the dedicated server only.

## Install

Ly's DevKit goes on the dedicated server only. Players do not install it.

1. Open the latest release and download the attached zip. The file name looks like
   `lydevkit_<version>.zip`.
   - GitLab: https://gitlab.com/lyoneel/ly-vs-devkit/-/releases/permalink/latest
   - GitHub: https://github.com/lyoneel/ly-vs-devkit/releases/latest
2. Copy that zip into the server `Mods` folder. Leave the zip packed.
3. Restart the server. The first boot writes
   `<dataPath>/ModConfig/lydevkit.json` with the default global kit.

Until a tagged forge release exists, build the zip from source as shown below.

To build from source:

```bash
git clone https://gitlab.com/lyoneel/ly-vs-devkit.git
cd ly-vs-devkit
export VINTAGE_STORY=/path/to/vintagestory
make test
make build
```

`make build` writes `Releases/lydevkit` and `Releases/lydevkit_0.5.0.zip`.
`make link` and `make test-server` need `MODS_DIR` and `DATA_PATH` for a local
dedicated server.

## Who can run the commands

Every `/lydev` command, including status, needs operator privilege
(`controlserver`). `/lyagent` needs the same privilege. The dedicated-server
console can run the same commands.

When a command accepts a player and none is named, it applies to every online
player. A named player still targets that one player. If nobody is online, the
reply is `lydevkit: no online players`.

When the dedicated-server console runs a `/lydev` change, the mod writes that
result to game chat. Status stays on the console. A player who types the command
already sees the reply, so the mod does not broadcast that reply again.

Player chat is copied to the server console as `lydevkit: chat NAME: message`.
`/lyagent <message>` writes `lydevkit: agent NAME: message`.

## Command list

| Command | What it does |
|---------|----------------|
| `/lydev` or `/lydev status` | Show the loaded version and the current kit |
| `/lydev dress <set> [player]` | Wear a clothing set, an armor set, or a metal shortcut, or `naked` |
| `/lydev kit [preset] [player]` | Store and apply a combined kit, or reapply the stored kit |
| `/lydev kit armor <set\|none> [player]` | Store the armor and apply the kit |
| `/lydev kit tools <metal\|none> [player]` | Store the tools and apply the kit |
| `/lydev kit backpack <tier\|none> [player]` | Store the backpacks and apply the kit. Default is sturdy |
| `/lydev kit extras <on\|off> [player]` | Turn kit extras on or off and apply the kit |
| `/lydev kit auto <on\|off>` | Turn the join and respawn kit on or off |
| `/lydev weather <clear\|rain\|thunder\|storm>` | Change weather on loaded regions |
| `/lydev spawn <creature> [count] [here\|near <blocks>\|at <x> <y> <z>] [player]` | Spawn a creature |
| `/lydev clear` | Remove the creatures this mod spawned |
| `/lydev day` | Set daylight and hold the clock |
| `/lydev heal [amount] [player]` | Refill health, or set a health amount |
| `/lydev food [amount] [player]` | Refill the hunger bar, or set a saturation amount |
| `/lydev satiety [amount] [player]` | Same as food: refill or set the hunger bar |
| `/lydev nutrition [fruit\|vegetable\|protein\|grain\|dairy\|all] [amount] [player]` | Refill or set one nutrient bar, or all five |
| `/lydev temp [celsius] [player]` | Restore 37 C, or set body temperature |
| `/lydev stability [percent] [player]` | Refill the cyan temporal-stability gear, or set a percent |
| `/lyagent <message>` | Write a message to the server console for the agent |

The sections below describe each command and its variations. Clothing sets,
armor sets, kit presets, backpack tiers, and creature names are listed after
the commands.

## `/lydev` and `/lydev status`

```text
/lydev
/lydev status
```

Both forms show the loaded version, whether the weather system is present, and
the stored kit: armor, tools, backpack, extras, and auto.

Example reply:

```text
lydevkit: version 0.5.0, weather present, kit armor copper, tools copper, backpack sturdy, extras on, auto on
```

## `/lydev dress`

```text
/lydev dress <set>
/lydev dress <set> <player>
```

Dress replaces clothes and armor on the body. Pieces it replaces are destroyed.
With no player named, every online player is dressed.

Variations:

- `naked` clears every clothing and armor slot.
- A clothing set wears that set and clears armor.
- An armor set wears commoner clothes and that armor.
- A metal shortcut wears commoner clothes and the matching armor. `copper`
  wears copper lamellar. `iron`, `meteoriciron`, `steel`, `gold`, and `silver`
  wear plate. `wood`, `tinbronze`, `bismuthbronze`, and `blackbronze` wear
  lamellar. `leather` and `linen` wear sewn armor.

Examples:

```text
/lydev dress copper
/lydev dress hunter LyoneeL
/lydev dress naked
/lydev dress plate-steel LyoneeL
```

## `/lydev kit`

The kit is one global setting. Default kit: armor copper, tools copper,
backpack sturdy, extras on, auto on.

When kit auto is on, a player receives the stored kit on first join, later
rejoin, and death respawn. Armor is worn. Empty bag slots, and bag slots whose
bags are empty, receive the stored backpack tier. A bag that already holds
items stays. Tools and extras go to the hotbar first, then to backpack storage.
A leftover drops only when both are full. A successful auto kit writes
`lydevkit: kit applied on <name>` to game chat.

### Reapply or store a combined preset

```text
/lydev kit
/lydev kit <player>
/lydev kit <preset>
/lydev kit <preset> <player>
```

Bare `/lydev kit` reapplies the stored kit. `/lydev kit <player>` reapplies it
to that player. A combined preset sets armor and tools to the same name, turns
extras on, sets backpacks to sturdy, stores that kit, and applies it. Combined
presets are `copper`, `tinbronze`, `bismuthbronze`, `blackbronze`, `iron`,
`meteoriciron`, `steel`, `gold`, and `silver`.

A combined preset also dresses the player in that armor set. A field command
below wears the stored armor and leaves clothes as they are.

Examples:

```text
/lydev kit
/lydev kit LyoneeL
/lydev kit copper
/lydev kit steel LyoneeL
```

### Kit fields

```text
/lydev kit armor <set|none>
/lydev kit armor <set|none> <player>
/lydev kit tools <metal|none>
/lydev kit tools <metal|none> <player>
/lydev kit backpack <tier|none>
/lydev kit backpack <tier|none> <player>
/lydev kit extras <on|off>
/lydev kit extras <on|off> <player>
/lydev kit auto <on|off>
```

`armor`, `tools`, `backpack`, and `extras` store the new value and apply the
kit at once. With no player named, they apply to every online player.
`kit auto` only stores the join and respawn switch. It does not apply the kit.

Armor choices: `none`, a metal shortcut, or a full armor set name.
Tools choices: `none`, or `copper`, `tinbronze`, `bismuthbronze`,
`blackbronze`, `iron`, `meteoriciron`, `steel`, `gold`, `silver`, `wood`,
`leather`, `linen`. A tools metal that has no matching tool set falls back to
copper tools. Gold and silver keep their own tools. Steel, meteoric iron, gold,
and silver kits include a blackguard shield. Other tool metals include a crude
shield.

A tool kit gives a spear, a knife, a falx, a pickaxe, a felling axe, a shovel,
a simple bow, 32 arrows, and a shield.

Backpack tiers: `basket`, `hunter`, `linen`, `normal`, `sturdy`, or `none`.
`none` leaves bag slots unchanged. The default is `sturdy`.

Extras, when on, are 8 `bread-spelt-perfect`, 4 `bandage-clean`, and 8
`torch-basic-lit-up`.

Examples:

```text
/lydev kit armor iron
/lydev kit tools steel LyoneeL
/lydev kit backpack hunter
/lydev kit backpack none LyoneeL
/lydev kit extras off
/lydev kit auto off
```

## `/lydev weather`

```text
/lydev weather clear
/lydev weather rain
/lydev weather thunder
/lydev weather storm
```

Weather needs no player. It changes every loaded weather region. Judge the
result by what a joined player sees. The vanilla `/weather` readout can still
name the previous cloud or wind after the change.

- `clear` aims for a clear sky and no precipitation.
- `rain` aims for overcast rain.
- `thunder` aims for light thunder and rain.
- `storm` aims for heavy thunder and rain.

## `/lydev spawn`

```text
/lydev spawn <creature>
/lydev spawn <creature> <count>
/lydev spawn <creature> here
/lydev spawn <creature> <count> here
/lydev spawn <creature> near <blocks>
/lydev spawn <creature> <count> near <blocks>
/lydev spawn <creature> at <x> <y> <z>
/lydev spawn <creature> <count> at <x> <y> <z>
```

Any of those forms can end with a player name, except `at`. `here` is the
default place. Count is 1 to 16. The default count is 1. Near radius is 1 to 32
blocks.

`here` and `near` place creatures beside the named player, or beside every
online player when no name is given. `at` uses the three HUD numbers, places
once, and does not repeat per player.

Named creatures: `hen`, `rooster` or `chicken`, `sheep` or `ram`, `wolf`,
`hare`, `drifter`, `bowtorn`. A raw entity code is also accepted when the world
has that creature.

Examples:

```text
/lydev spawn rooster 3 here
/lydev spawn wolf 1 near 8 LyoneeL
/lydev spawn hen 1 here
/lydev spawn drifter 2 at 12 32 8
```

## `/lydev clear`

```text
/lydev clear
```

Clear removes the creatures this mod spawned. Wild animals stay. The reply is
`lydevkit: cleared N`.

## `/lydev day`

```text
/lydev day
```

Day sets the clock to 12:00 and asks the clock to hold. On Vintage Story
1.22.8 the clock reached noon and kept moving until vanilla `/time stop`. If
the clock keeps moving, hold daylight with `/time stop`.

## `/lydev heal`

```text
/lydev heal
/lydev heal <player>
/lydev heal <amount>
/lydev heal <amount> <player>
```

Bare heal refills health to the player's maximum. A number sets current health,
clamped to 0 through max health.

Examples:

```text
/lydev heal
/lydev heal 8 LyoneeL
/lydev heal LyoneeL
```

## `/lydev food` and `/lydev satiety`

```text
/lydev food
/lydev food <player>
/lydev food <amount>
/lydev food <amount> <player>
/lydev satiety
/lydev satiety <player>
/lydev satiety <amount>
/lydev satiety <amount> <player>
```

Food and satiety are the hunger bar. Bare food or satiety refills saturation.
A number sets saturation, clamped to 0 through max saturation. Nutrient bars
stay unchanged. When someone says hunger is 100%, they mean the hunger bar is
full.

Examples:

```text
/lydev food
/lydev satiety 400 LyoneeL
/lydev satiety LyoneeL
```

## `/lydev nutrition`

```text
/lydev nutrition
/lydev nutrition <player>
/lydev nutrition all
/lydev nutrition all <amount>
/lydev nutrition all <amount> <player>
/lydev nutrition <fruit|vegetable|protein|grain|dairy>
/lydev nutrition <fruit|vegetable|protein|grain|dairy> <amount>
/lydev nutrition <fruit|vegetable|protein|grain|dairy> <amount> <player>
/lydev nutrition <fruit|vegetable|protein|grain|dairy> <player>
```

Bare nutrition, or `all`, refills all five nutrient bars. A named nutrient
refills that bar, or a number sets that bar. Amounts clamp to 0 through max
saturation. Nutrition does not change the hunger bar.

Examples:

```text
/lydev nutrition
/lydev nutrition fruit 200 LyoneeL
/lydev nutrition all
/lydev nutrition protein 400
```

## `/lydev temp`

```text
/lydev temp
/lydev temp <player>
/lydev temp <celsius>
/lydev temp <celsius> <player>
```

Bare temp restores 37 C. A number sets body temperature, clamped to 31 through
45. Vanilla drift continues after the set.

Examples:

```text
/lydev temp
/lydev temp 32 LyoneeL
```

## `/lydev stability`

```text
/lydev stability
/lydev stability <player>
/lydev stability <percent>
/lydev stability <percent> <player>
```

Bare stability refills the cyan temporal-stability gear to 100. A number sets
a percent from 0 to 100. A value outside that range is refused. Vanilla drift
continues after the set.

Examples:

```text
/lydev stability
/lydev stability 25 LyoneeL
```

## `/lyagent`

```text
/lyagent <message>
```

`/lyagent` writes the message to the server console so an agent watching the
console can read it. The rest of the line is the message. An empty message
returns the usage line. The console caller is named `console`.

Example:

```text
/lyagent hunger is low, please refill food
```

The console then shows:

```text
lydevkit: agent LyoneeL: hunger is low, please refill food
```

## Clothing sets

`naked` clears every clothing and armor slot.

- `commoner`
- `tailor`
- `hunter`
- `miner`
- `surgeon`
- `scribe`
- `survivor`
- `blackguard`
- `forlorn`
- `merchant`
- `noble`
- `prince`
- `aristocrat`
- `jailor`
- `lackey`
- `malefactor`
- `clockmaker`
- `shepherd`
- `squire`
- `messenger`
- `minstrel`
- `king`
- `marketeer`
- `rottenking`
- `alchemist`
- `forgotten`
- `arctichunter`
- `embroideredfur`
- `arcticfisher`
- `emeraldreindeerherder`
- `acrobat`
- `jester`
- `beggar`
- `wanderer`
- `warrior`
- `centurion`
- `popinjay`
- `farmhand`
- `nadiya-barber`
- `nadiya-blacksmith`
- `nadiya-guard`
- `nadiya-hunter`
- `nadiya-innkeeper`
- `nadiya-miner`
- `nadiya-miner-clean`
- `nadiya-tailor`
- `nadiya-beekeeper`
- `nadiya-fisher`
- `nadiya-musician`
- `nadiya-winter1`
- `nadiya-winter2`
- `nadiya-alchemist`
- `nadiya-shepherd`

## Armor sets

An armor set wears commoner clothes and that armor.

- `lamellar-wood`
- `lamellar-copper`
- `lamellar-tinbronze`
- `lamellar-bismuthbronze`
- `lamellar-blackbronze`
- `sewn-leather`
- `sewn-linen`
- `tailored-blue-linen`
- `tailored-brown-linen`
- `tailored-gray-linen`
- `tailored-black-linen`
- `tailored-green-linen`
- `tailored-orange-linen`
- `tailored-pink-linen`
- `tailored-plain-linen`
- `tailored-purple-linen`
- `tailored-red-linen`
- `tailored-white-linen`
- `tailored-yellow-linen`
- `brigandine-copper`
- `brigandine-tinbronze`
- `brigandine-bismuthbronze`
- `brigandine-blackbronze`
- `brigandine-iron`
- `brigandine-meteoriciron`
- `brigandine-steel`
- `chain-copper`
- `chain-tinbronze`
- `chain-bismuthbronze`
- `chain-blackbronze`
- `chain-iron`
- `chain-meteoriciron`
- `chain-steel`
- `chain-gold`
- `chain-silver`
- `scale-copper`
- `scale-tinbronze`
- `scale-bismuthbronze`
- `scale-blackbronze`
- `scale-iron`
- `scale-meteoriciron`
- `scale-steel`
- `plate-copper`
- `plate-tinbronze`
- `plate-bismuthbronze`
- `plate-blackbronze`
- `plate-iron`
- `plate-meteoriciron`
- `plate-steel`
- `plate-gold`
- `plate-silver`
- `antique-blackguard-pristine`
- `antique-blackguard-damaged`
- `antique-blackguard-broken`
- `antique-forlorn-pristine`
- `antique-forlorn-damaged`
- `antique-forlorn-broken`
- `hide-bear-black`
- `hide-bear-brown`
- `hide-bear-panda`
- `hide-bear-polar`
- `hide-bear-sun`

Metal shortcuts: `copper`, `tinbronze`, `bismuthbronze`, `blackbronze`, `iron`,
`meteoriciron`, `steel`, `gold`, `silver`, `wood`, `leather`, `linen`.

## Backpack tiers

- `none` leaves bag slots unchanged
- `basket` wears `basket-normal-reed`, 3 slots each
- `hunter` wears `hunterbackpack`, 4 slots each
- `linen` wears `linensack`, 5 slots each
- `normal` wears `backpack-normal`, 6 slots each
- `sturdy` wears `backpack-sturdy`, 8 slots each

## Creatures

- `hen`
- `rooster` or `chicken`
- `sheep` or `ram`
- `wolf`
- `hare`
- `drifter`
- `bowtorn`

`docs/usage.md` repeats the catalogs. `docs/release-notes.md` is the
player-facing change list.

## Documentation

| File | Audience |
|---|---|
| `docs/usage.md` | Operator: commands and catalogs |
| `docs/release-notes.md` | Player: what changed |
| `docs/testing.md` | Developer: game-free harness and scratch boots |
| `CHANGELOG.md` | Public version history |
| `CONTRIBUTING.md` | Contributor setup, tests, and merge requests |
| `CODE_OF_CONDUCT.md` | States that this repository has no code of conduct |
| `AGENTS.md` | Developer: architecture rules, hard rules, and official template updates |
| `LICENSE` | MIT |

## License

MIT. See [LICENSE](LICENSE).
