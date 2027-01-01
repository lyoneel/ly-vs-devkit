# Ly's DevKit usage

Ly's DevKit is a server-only debug mod. Every `/lydev` command, including
status, needs operator privilege. The dedicated-server console can run the same
commands. When a command accepts a player and none is named, it applies to every
online player. When the dedicated-server console runs a `/lydev` change,
the mod writes that result to game chat.

`README.md` describes each command and its variations in detail. This file
repeats the command list and the catalogs.

## Commands

- `/lydev` or `/lydev status` shows the loaded version, whether weather is
  available, and the current kit.
- `/lydev dress <set> [player]` wears a clothing set, an armor set, a metal
  shortcut, or `naked`. Dress replaces clothes and armor on the body. Pieces it
  replaces are destroyed.
- `/lydev kit [preset] [player]` stores a combined kit and applies it, or
  reapplies the stored kit.
- `/lydev kit armor <set|none> [player]` stores the armor and applies the
  kit. With no player named, it applies to every online player.
- `/lydev kit tools <metal|none> [player]` stores the tools and applies the
  kit. With no player named, it applies to every online player.
- `/lydev kit backpack <tier|none> [player]` stores the backpacks and
  applies the kit. Tiers are `basket`, `hunter`, `linen`, `normal`, and
  `sturdy`. The default is `sturdy`. With no player named, it applies to
  every online player.
- `/lydev kit extras <on|off> [player]` turns kit extras on or off and
  applies the kit. With no player named, it applies to every online player.
- `/lydev kit auto <on|off>` turns the join and respawn kit on or off.
- `/lydev weather <clear|rain|thunder|storm>` changes weather on loaded regions.
- `/lydev spawn <creature> [count] [here|near <blocks>|at <x> <y> <z>] [player]`
  spawns a creature. `at` uses the three HUD numbers. Count is 1 to 16.
- `/lydev clear` removes the creatures this mod spawned.
- `/lydev day` sets daylight and holds the clock.
- `/lydev heal [amount] [player]` refills health, or sets a health amount.
- `/lydev food [amount] [player]` refills the hunger bar, or sets a saturation
  amount. Food is the hunger bar.
- `/lydev satiety [amount] [player]` does the same as food. Satiety is the
  hunger bar. With no player named, it applies to every online player.
- `/lydev nutrition [fruit|vegetable|protein|grain|dairy|all] [amount] [player]`
  refills one nutrient bar, or all five when the name is missing or `all`.
  A number sets that nutrient amount. With no player named, it applies to
  every online player.
- `/lydev temp [celsius] [player]` restores 37 C, or sets body temperature.
  Temperature is body temperature in Celsius.
- `/lydev stability [percent] [player]` refills the cyan temporal-stability
  gear, or sets a percent from 0 to 100. Stability is the cyan gear percent.
- `/lyagent <message>` writes that message to the server console so an agent
  watching the console can read it. Player chat is also written to the
  console. `/lyagent` needs operator privilege.

When kit auto is on, a player receives the stored kit on first join, later
rejoin, and death respawn. Armor is worn. Empty bag slots, and bag slots
whose bags are empty, receive the stored backpack tier. Tools and extras go
to the hotbar first, then to backpack storage. A leftover drops only when
both are full.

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

## Kit presets

A combined preset sets armor and tools to the same name, turns extras on,
and sets backpacks to `sturdy`. Default extras are 8 `bread-spelt-perfect`,
4 `bandage-clean`, and 8 `torch-basic-lit-up`.

## Backpack tiers

A kit wears the chosen bag in each empty bag slot, and in each bag slot
whose current bag is empty. A bag that already holds items stays. The
default kit wears four `backpack-sturdy`.

- `none` leaves bag slots unchanged
- `basket` wears `basket-normal-reed`, 3 slots each
- `hunter` wears `hunterbackpack`, 4 slots each
- `linen` wears `linensack`, 5 slots each
- `normal` wears `backpack-normal`, 6 slots each
- `sturdy` wears `backpack-sturdy`, 8 slots each

- `copper`
- `tinbronze`
- `bismuthbronze`
- `blackbronze`
- `iron`
- `meteoriciron`
- `steel`
- `gold`
- `silver`

## Creatures

- `hen`
- `rooster` or `chicken`
- `sheep` or `ram`
- `wolf`
- `hare`
- `drifter`
- `bowtorn`

A raw entity code is also accepted when the world has that creature.

