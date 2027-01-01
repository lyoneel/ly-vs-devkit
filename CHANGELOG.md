# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog 2.0.0](https://keepachangelog.com/en/2.0.0/),
and this project adheres to [Semantic Versioning 2.0.0](https://semver.org/spec/v2.0.0.html).
The version lives in `lydevkit/modinfo.json`.

## [Unreleased]

## [0.5.0] - 2027-01-01

First public release. Everything this mod does is in this version. Earlier private
builds are not published.

Ly's DevKit is a server-only Vintage Story 1.22.8 debug mod. An operator can
dress a player, apply a kit, change weather, spawn creatures, set health, food,
satiety, nutrition, body temperature, and temporal stability, hold daylight,
clear those spawns, and send `/lyagent` messages to the server console. Clients
do not need the mod. Every `/lydev` command, including status, needs
`controlserver`.

### Added

- `/lydev` command surface: status, dress, kit, weather, spawn, clear, day,
  heal, food, satiety, nutrition, temp, and stability.
- `/lyagent` messages from a player or the dedicated-server console to the
  server log.
- Player chat copied to the server console as `lydevkit: chat NAME: message`.
- Global kit applied on first join, later rejoin, and death respawn when kit
  auto is on.
- Game-free harness in `tests/DevKitTest`. `make test` pins catalogs, parsers,
  config clamps, HUD conversion, and vitals clamps.
- Operator guide in `docs/usage.md`, player notes in `docs/release-notes.md`,
  scratch-boot recipes in `docs/testing.md`, a contributor guide in
  `CONTRIBUTING.md`, and `CODE_OF_CONDUCT.md`.
- CI on GitLab and GitHub that tests the current tree and builds the mod zip.
  Shared scripts live in `ci/`. Each forge has its own thin wrapper. The job
  downloads the official Vintage Story 1.22.8 dedicated-server tarball.

### Notes

- This mod never patches Harmony.
- Console `/lydev` changes write the result to game chat. Status stays on the
  console.
- A leftover kit item drops only when the hotbar and backpack storage are both
  full.

### Release statistics

| Measure | Value |
|---------|-------|
| C# source files | 19 |
| Harness checks | 91 |
| Game | Vintage Story 1.22.8, `net10.0` |
| Direct game references | `VintagestoryAPI`, `VintagestoryLib`, `VSEssentials`, `VSSurvivalMod`, `Newtonsoft.Json` |
| Side | Server only |
| License | MIT |
