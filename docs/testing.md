# Testing Ly's DevKit

Never run these checks on a live production server. Stop the dedicated server
with `/stop`. Never kill the process.

## Game-free harness

```bash
export VINTAGE_STORY=/path/to/vintagestory
make test
```

The harness pins catalogs, parsers, config clamps, HUD conversion, and vitals
clamps. It needs no game process and no network.

## Scratch boot

Use scratch path `/tmp/vs-lydevkit-live`, fifo
`/tmp/vs-lydevkit-live.stdin`, and port `42420`. If that port is already
listening, send `/stop` to that server's fifo and wait until the process exits,
or choose another free port and record it.

```bash
export VINTAGE_STORY=/path/to/vintagestory
SCRATCH=/tmp/vs-lydevkit-live
"$VINTAGE_STORY/VintagestoryServer" --dataPath "$SCRATCH" --genconfig
```

Then edit `$SCRATCH/serverconfig.json` and set `ServerName` to
`lydevkit live probe`, `Port` to `42420` or the free port, `AdvertiseServer`
to `false`, `Upnp` to `false`, `OnlyWhitelisted` to `false`, `WhitelistMode` to
`0`, `Password` to `null`, `MapSizeX` to `256`, `MapSizeY` to `64`, `MapSizeZ`
to `256`, and `PassTimeWhenEmpty` to `false`.

From the mod repository, with `VINTAGE_STORY` set:

```bash
make build
mkdir -p /tmp/vs-lydevkit-live/Mods
ln -sfn "$(pwd)/Releases/lydevkit" /tmp/vs-lydevkit-live/Mods/lydevkit
```

Boot with a fifo. Keep a writer open.

```bash
mkfifo /tmp/vs-lydevkit-live.stdin
sleep infinity > /tmp/vs-lydevkit-live.stdin &
echo $! > /tmp/vs-lydevkit-live.fifo-pid
"$VINTAGE_STORY/VintagestoryServer" --dataPath /tmp/vs-lydevkit-live \
  < /tmp/vs-lydevkit-live.stdin \
  > /tmp/vs-lydevkit-live.stdout.log 2>&1 &
echo $! > /tmp/vs-lydevkit-live.pid
```

Wait until the log prints `Dedicated Server now running` before writing any
console command. A command sent during worldgen can abort spawn setup and
block joins. Then write a console command by appending one line to the fifo.
A client joins `localhost:42420`, or the recorded free port. When a joined
player must see or interact, check `/time`. If the clock is in night, send
`/time set day` and `/time stop`. Announce each console action with
`/announce <message>` before sending it.

Vitals live checks use survival mode.

Pass a local dedicated server as `MODS_DIR` and `DATA_PATH` when using
`make link` or `make test-server`.

## Live rows

| Check | Command | Expected |
|-------|---------|----------|
| Load | boot | log contains `lydevkit: started` |
| Status | `/lydev status` | reply starts with `lydevkit:` |
| Day | `/lydev day` then `/time` | 12:00 and the clock stays there |
| Dress wear | `/lydev dress copper <name>` | character slots hold copper lamellar |
| Dress clothes | `/lydev dress hunter <name>` | hunter clothes and empty armor slots |
| Kit | `/lydev kit copper <name>` | armor worn, four sturdy backpacks worn, tools in inventory |
| Kit overflow | fill the hotbar, leave backpack space, then `/lydev kit copper <name>` | leftover kit items land in backpack storage |
| Kit backpack | `/lydev kit backpack hunter` with no player name | empty bag slots wear hunter backpacks on every online player |
| Kit backpack named | `/lydev kit backpack sturdy <name>` | that player wears sturdy backpacks |
| Join kit | leave and rejoin | kit returns |
| Respawn kit | die and respawn | armor worn and tools present |
| Heal | damage, then `/lydev heal <name>` | health full |
| Heal amount | `/lydev heal 8 <name>` | health 8 |
| Heal all | `/lydev heal` | joined tester healed |
| Food | `/lydev food 400 <name>` then `/lydev food <name>` | saturation dropped, then full |
| Satiety | `/lydev satiety 400 <name>` then `/lydev satiety <name>` | hunger bar dropped, then full |
| Satiety all | `/lydev satiety 800` with no player name | joined tester hunger dropped |
| Nutrition one | `/lydev nutrition fruit 200 <name>` | fruit bar set, other nutrients unchanged |
| Nutrition all | `/lydev nutrition all <name>` | all five nutrient bars full |
| Nutrition no name | `/lydev nutrition fruit 200` with no player name | joined tester fruit bar set |
| Temp | `/lydev temp 32 <name>` | body temperature 32 |
| Stability | `/lydev stability 25 <name>` then `/lydev stability <name>` | cyan gear dropped, then full |
| Weather | console `/lydev weather storm` with no player caller | joined player sees rain |
| Spawn here | `/lydev spawn rooster 3 here <name>` | roosters beside the player |
| Spawn near | `/lydev spawn wolf 1 near 8 <name>` | wolf near the player |
| Spawn no name | `/lydev spawn hen 1 here` | hen beside the joined tester |
| Clear | `/lydev clear` | those spawned creatures are gone |
| Agent | joined player `/lyagent hello from game` | console log has `lydevkit: agent <name>: hello from game` |
| Chat relay | joined player types a chat line | console log has `lydevkit: chat <name>: <line>` |
| Console change chat | console `/lydev satiety 800` with a joined player | game chat shows `lydevkit: satiety set to 800 on <name>` |

## Live results from 2027-01-01

Scratch path `/tmp/vs-lydevkit-live`, port 42420, Survival.

| Check | Result |
|-------|--------|
| Load | `lydevkit: started` at 08:23:50 |
| Status | `lydevkit: version 0.1.0, weather present, kit armor copper, tools copper, extras on, auto on` |
| Day | reached 12:00; clock kept moving until `/time stop` |
| Dress wear | tester confirmed copper dress |
| Dress clothes | tester confirmed hunter clothes and no armor |
| Kit | tester confirmed copper armor and tools after the creative-inventory skip |
| Join kit | stripped rejoin restored copper armor and tools; clothes stayed empty until dress |
| Respawn kit | tester confirmed armor and tools after death |
| Heal, food, temp, stability | tester confirmed each set and refill |
| Weather | tester confirmed clear sky, then rain after storm |
| Spawn and clear | tester saw roosters, wolf, and hen; then confirmed they were gone |
| 0.2.0 load | server restarted; `/lydebug status` reported version 0.2.0 at 08:36:33 |
| Satiety | tester confirmed hunger 400 after `/lydebug satiety 400`, then 100% satisfied after bare `/lydebug satiety` |
| Nutrition one | tester confirmed fruit dropped after `/lydebug nutrition fruit 200`, other nutrients unchanged |
| Nutrition all | tester confirmed all five nutrient bars full after `/lydebug nutrition all` |
| Kit backpack overflow | rejoin wore four `backpack-sturdy` and placed `arrow-copper` x32 in backpack storage; log said `kit applied`. Tester confirmed no drops and all four backpack slots filled with top-tier backpacks |
| 0.4.0 load | server restarted; `/lydev status` reported version 0.4.0 at 09:00:22. `/lyagent hello from console` logged `lydevkit: agent console: hello from console`. `/lydebug` and `/agent` no longer ran as DevKit commands |

Stop with:

```bash
echo '/stop' > /tmp/vs-lydevkit-live.stdin
```

Wait until the process exits and the chosen port is free.
