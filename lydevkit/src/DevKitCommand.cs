using System;
using System.Collections.Generic;
using System.Globalization;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.Server;
using Vintagestory.GameContent;

namespace lydevkit
{
    public sealed class DevKitCommand
    {
        readonly ICoreServerAPI api;
        readonly DevKitConfig config;
        readonly KitService kits;
        readonly SpawnService spawns;
        readonly Action<string> log;

        public DevKitCommand(ICoreServerAPI api, DevKitConfig config, KitService kits, SpawnService spawns, Action<string> log)
        {
            this.api = api;
            this.config = config;
            this.kits = kits;
            this.spawns = spawns;
            this.log = log;
        }

        public TextCommandResult Handle(TextCommandCallingArgs args)
        {
            string[] raw = ReadArgs(args);
            if (!CommandParse.TryParse(raw, out ParsedCommand parsed, out string error)) {
                return Reply(args, "usage", error);
            }

            string reply;
            switch (parsed.Subcommand) {
            case "status":
                reply = Status();
                break;
            case "dress":
                reply = Dress(parsed);
                break;
            case "kit":
                reply = Kit(parsed);
                break;
            case "weather":
                reply = Weather(parsed);
                break;
            case "spawn":
                reply = Spawn(parsed);
                break;
            case "clear":
                reply = spawns.Clear();
                break;
            case "day":
                reply = Day();
                break;
            case "heal":
                reply = Vitals(parsed, VitalsService.Heal);
                break;
            case "food":
                reply = Vitals(parsed, VitalsService.Food);
                break;
            case "satiety":
                reply = Vitals(parsed, VitalsService.Satiety);
                break;
            case "nutrition":
                reply = Nutrition(parsed);
                break;
            case "temp":
                reply = Vitals(parsed, VitalsService.Temp);
                break;
            case "stability":
                reply = Vitals(parsed, VitalsService.Stability);
                break;
            default:
                reply = CommandParse.Usage;
                break;
            }
            return Reply(args, parsed.Subcommand, reply);
        }

        TextCommandResult Reply(TextCommandCallingArgs args, string subcommand, string reply)
        {
            if (args?.Caller?.Player == null && ChangeNotice.ShouldBroadcast(subcommand, reply)) {
                api.BroadcastMessageToAllGroups(reply, EnumChatType.Notification);
            }
            return TextCommandResult.Success(reply);
        }

        string Status()
        {
            WeatherSystemServer weather = api.ModLoader.GetModSystem<WeatherSystemServer>(true);
            string weatherText = weather == null ? "missing" : "present";
            KitState kit = config.kit ?? new KitState();
            return "lydevkit: version 0.5.0, weather " + weatherText
                + ", kit armor " + kit.armor
                + ", tools " + kit.tools
                + ", backpack " + kit.backpack
                + ", extras " + (kit.extras ? "on" : "off")
                + ", auto " + (kit.auto ? "on" : "off");
        }

        string Dress(ParsedCommand parsed)
        {
            if (!DressCatalog.TryGet(parsed.SetOrPreset, out DressLoadout loadout)) {
                return "lydevkit: unknown dress set " + parsed.SetOrPreset;
            }
            if (!PickPlayers(parsed.PlayerName, out List<IServerPlayer> players, out string error)) return error;
            int ok = 0;
            foreach (IServerPlayer player in players) {
                string applyError = DressService.Apply(player, loadout);
                if (applyError != null) return applyError;
                ok++;
            }
            return "lydevkit: dressed " + parsed.SetOrPreset + " on " + ok + " player(s)";
        }

        string Kit(ParsedCommand parsed)
        {
            if (parsed.KitField != null) {
                if (parsed.KitField == "armor") config.kit.armor = parsed.KitValue;
                else if (parsed.KitField == "tools") config.kit.tools = parsed.KitValue;
                else if (parsed.KitField == "backpack") config.kit.backpack = parsed.KitValue;
                else if (parsed.KitField == "extras") config.kit.extras = parsed.KitValue == "on";
                else if (parsed.KitField == "auto") config.kit.auto = parsed.KitValue == "on";
                config.Save(api.DataBasePath, log);
                if (parsed.KitField == "auto") {
                    return "lydevkit: kit auto set to " + parsed.KitValue;
                }
                if (!PickPlayers(parsed.PlayerName, out List<IServerPlayer> fieldPlayers, out string fieldError)) return fieldError;
                int fieldOk = 0;
                string fieldLast = null;
                foreach (IServerPlayer player in fieldPlayers) {
                    fieldLast = kits.ApplyNow(player, config.kit, combinedPreset: false);
                    if (fieldLast != null && fieldLast.StartsWith("lydevkit: unknown")) return fieldLast;
                    fieldOk++;
                }
                string fieldExtra = fieldLast != null && fieldLast.Contains("leftover") ? ", " + fieldLast.Substring("lydevkit: ".Length) : "";
                return "lydevkit: kit " + parsed.KitField + " set to " + parsed.KitValue + " and applied on " + fieldOk + " player(s)" + fieldExtra;
            }

            bool combined = false;
            if (!string.IsNullOrEmpty(parsed.SetOrPreset)) {
                config.kit.armor = parsed.SetOrPreset;
                config.kit.tools = parsed.SetOrPreset;
                config.kit.backpack = KitCatalog.DefaultBackpack;
                config.kit.extras = true;
                config.Save(api.DataBasePath, log);
                combined = true;
            }

            if (!PickPlayers(parsed.PlayerName, out List<IServerPlayer> players, out string error)) return error;
            int ok = 0;
            string last = null;
            foreach (IServerPlayer player in players) {
                last = kits.ApplyNow(player, config.kit, combined);
                if (last != null && last.StartsWith("lydevkit: unknown")) return last;
                ok++;
            }
            string extra = last != null && last.Contains("leftover") ? ", " + last.Substring("lydevkit: ".Length) : "";
            return "lydevkit: kit applied on " + ok + " player(s)" + extra;
        }

        string Weather(ParsedCommand parsed)
        {
            string error = WeatherService.Apply(api, parsed.SetOrPreset);
            if (error != null) return error;
            return "lydevkit: weather set to " + parsed.SetOrPreset;
        }

        string Spawn(ParsedCommand parsed)
        {
            return spawns.Spawn(parsed, OnlineNames(), FindPlayer);
        }

        string Day()
        {
            IGameCalendar calendar = api.World.Calendar;
            float hours = (12f - calendar.HourOfDay + calendar.HoursPerDay) % calendar.HoursPerDay;
            if (hours != 0f) calendar.Add(hours);
            calendar.SetTimeSpeedModifier("lydevkit-day", 0f);
            return "lydevkit: day set and clock held";
        }

        string Nutrition(ParsedCommand parsed)
        {
            if (!PickPlayers(parsed.PlayerName, out List<IServerPlayer> players, out string error)) return error;
            var lines = new List<string>();
            foreach (IServerPlayer player in players) {
                lines.Add(VitalsService.Nutrition(player, parsed.Nutrient, parsed.Amount));
            }
            if (lines.Count == 1) return lines[0];
            return "lydevkit: nutrition applied on " + players.Count + " player(s)";
        }

        string Vitals(ParsedCommand parsed, System.Func<IServerPlayer, float?, string> apply)
        {
            if (parsed.Subcommand == "stability" && parsed.Amount.HasValue
                && !VitalsClamp.TryStability(parsed.Amount.Value, out _)) {
                return "lydevkit: stability percent must be 0 to 100";
            }
            if (!PickPlayers(parsed.PlayerName, out List<IServerPlayer> players, out string error)) return error;
            var lines = new List<string>();
            foreach (IServerPlayer player in players) {
                lines.Add(apply(player, parsed.Amount));
            }
            if (lines.Count == 1) return lines[0];
            return "lydevkit: " + parsed.Subcommand + " applied on " + players.Count + " player(s)";
        }

        bool PickPlayers(string named, out List<IServerPlayer> players, out string error)
        {
            players = new List<IServerPlayer>();
            if (!CallerTarget.Pick(named, OnlineNames(), out List<string> names, out error)) return false;
            foreach (string name in names) {
                IServerPlayer player = FindPlayer(name);
                if (player != null) players.Add(player);
            }
            if (players.Count == 0) {
                error = "lydevkit: no online players";
                return false;
            }
            return true;
        }

        List<string> OnlineNames()
        {
            var names = new List<string>();
            foreach (IPlayer player in api.World.AllOnlinePlayers) {
                if (player != null && !string.IsNullOrEmpty(player.PlayerName)) names.Add(player.PlayerName);
            }
            return names;
        }

        IServerPlayer FindPlayer(string name)
        {
            foreach (IPlayer player in api.World.AllOnlinePlayers) {
                if (player is IServerPlayer serverPlayer
                    && string.Equals(serverPlayer.PlayerName, name, StringComparison.OrdinalIgnoreCase)) {
                    return serverPlayer;
                }
            }
            return null;
        }

        static string[] ReadArgs(TextCommandCallingArgs args)
        {
            if (args?.RawArgs == null || args.RawArgs.Length == 0) return Array.Empty<string>();
            var list = new List<string>();
            for (int i = 0; i < args.RawArgs.Length; i++) {
                if (!string.IsNullOrWhiteSpace(args.RawArgs[i])) list.Add(args.RawArgs[i]);
            }
            return list.ToArray();
        }
    }
}
