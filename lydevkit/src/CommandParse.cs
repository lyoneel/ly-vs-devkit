using System;
using System.Globalization;

namespace lydevkit
{
    public sealed class ParsedCommand
    {
        public string Subcommand;
        public string SetOrPreset;
        public string KitField;
        public string KitValue;
        public float? Amount;
        public string Place = "here";
        public int Count = 1;
        public int NearBlocks;
        public double HudX;
        public double HudY;
        public double HudZ;
        public string PlayerName;
        public string Creature;
        public string Nutrient;
    }

    public static class CommandParse
    {
        public const string Usage =
            "lydevkit: usage: /lydev status | dress | kit | weather | spawn | clear | day | heal | food | satiety | nutrition | temp | stability";

        public static bool TryParse(string[] args, out ParsedCommand parsed, out string error)
        {
            parsed = new ParsedCommand();
            error = null;
            if (args == null || args.Length == 0 || string.IsNullOrWhiteSpace(args[0])) {
                parsed.Subcommand = "status";
                return true;
            }

            string word = args[0].ToLowerInvariant();
            parsed.Subcommand = word;

            switch (word) {
            case "status":
                return true;
            case "day":
            case "clear":
                return true;
            case "dress":
                return ParseDress(args, parsed, out error);
            case "kit":
                return ParseKit(args, parsed, out error);
            case "weather":
                return ParseWeather(args, parsed, out error);
            case "spawn":
                return ParseSpawn(args, parsed, out error);
            case "heal":
            case "food":
            case "satiety":
            case "temp":
            case "stability":
                return ParseVitals(args, parsed, out error);
            case "nutrition":
                return ParseNutrition(args, parsed, out error);
            default:
                error = Usage;
                return false;
            }
        }

        static bool ParseDress(string[] args, ParsedCommand parsed, out string error)
        {
            error = null;
            if (args.Length < 2) {
                error = "lydevkit: dress needs a set name";
                return false;
            }
            parsed.SetOrPreset = args[1];
            if (!DressCatalog.TryGet(args[1], out _)) {
                error = "lydevkit: unknown dress set " + args[1];
                return false;
            }
            if (args.Length >= 3) parsed.PlayerName = args[2];
            if (args.Length > 3) {
                error = Usage;
                return false;
            }
            return true;
        }

        static bool ParseKit(string[] args, ParsedCommand parsed, out string error)
        {
            error = null;
            if (args.Length == 1) return true;

            string second = args[1].ToLowerInvariant();
            if (second == "armor" || second == "tools" || second == "backpack" || second == "extras" || second == "auto") {
                if (args.Length < 3) {
                    error = "lydevkit: kit " + second + " needs a value";
                    return false;
                }
                parsed.KitField = second;
                parsed.KitValue = args[2].ToLowerInvariant();
                if (second == "armor" && !KitCatalog.IsArmorChoice(parsed.KitValue)) {
                    error = "lydevkit: unknown kit armor " + args[2];
                    return false;
                }
                if (second == "tools" && !KitCatalog.IsToolsChoice(parsed.KitValue)) {
                    error = "lydevkit: unknown kit tools " + args[2];
                    return false;
                }
                if (second == "backpack" && !KitCatalog.IsBackpackChoice(parsed.KitValue)) {
                    error = "lydevkit: unknown kit backpack " + args[2];
                    return false;
                }
                if ((second == "extras" || second == "auto") && parsed.KitValue != "on" && parsed.KitValue != "off") {
                    error = "lydevkit: kit " + second + " needs on or off";
                    return false;
                }
                if (second != "auto" && args.Length >= 4) parsed.PlayerName = args[3];
                if (args.Length > (second == "auto" ? 3 : 4)) {
                    error = Usage;
                    return false;
                }
                return true;
            }

            if (KitCatalog.IsCombinedPreset(args[1])) {
                parsed.SetOrPreset = args[1].ToLowerInvariant();
                if (args.Length >= 3) parsed.PlayerName = args[2];
                if (args.Length > 3) {
                    error = Usage;
                    return false;
                }
                return true;
            }

            parsed.PlayerName = args[1];
            if (args.Length > 2) {
                error = Usage;
                return false;
            }
            return true;
        }

        static bool ParseWeather(string[] args, ParsedCommand parsed, out string error)
        {
            error = null;
            if (args.Length < 2) {
                error = "lydevkit: weather needs clear, rain, thunder, or storm";
                return false;
            }
            string preset = args[1].ToLowerInvariant();
            if (preset != "clear" && preset != "rain" && preset != "thunder" && preset != "storm") {
                error = "lydevkit: unknown weather preset " + args[1];
                return false;
            }
            parsed.SetOrPreset = preset;
            return true;
        }

        static bool ParseSpawn(string[] args, ParsedCommand parsed, out string error)
        {
            error = null;
            if (args.Length < 2) {
                error = "lydevkit: spawn needs a creature";
                return false;
            }
            parsed.Creature = args[1];
            int i = 2;
            if (i < args.Length && int.TryParse(args[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out int count)) {
                if (!CreatureCatalog.IsValidCount(count)) {
                    error = "lydevkit: spawn count must be 1 to 16";
                    return false;
                }
                parsed.Count = count;
                i++;
            }
            if (i < args.Length) {
                string place = args[i].ToLowerInvariant();
                if (place == "here") {
                    parsed.Place = "here";
                    i++;
                }
                else if (place == "near") {
                    if (i + 1 >= args.Length || !int.TryParse(args[i + 1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int blocks)) {
                        error = "lydevkit: near needs a radius";
                        return false;
                    }
                    if (blocks < 1 || blocks > 32) {
                        error = "lydevkit: near radius must be 1 to 32";
                        return false;
                    }
                    parsed.Place = "near";
                    parsed.NearBlocks = blocks;
                    i += 2;
                }
                else if (place == "at") {
                    if (i + 3 >= args.Length
                        || !TryDouble(args[i + 1], out parsed.HudX)
                        || !TryDouble(args[i + 2], out parsed.HudY)
                        || !TryDouble(args[i + 3], out parsed.HudZ)) {
                        error = "lydevkit: at needs three HUD numbers";
                        return false;
                    }
                    parsed.Place = "at";
                    i += 4;
                }
            }
            if (i < args.Length) {
                parsed.PlayerName = args[i];
                i++;
            }
            if (i < args.Length) {
                error = Usage;
                return false;
            }
            return true;
        }

        static bool ParseNutrition(string[] args, ParsedCommand parsed, out string error)
        {
            error = null;
            parsed.Nutrient = "all";
            if (args.Length == 1) return true;

            int i = 1;
            string second = args[1].ToLowerInvariant();
            if (IsNutrient(second) || second == "all") {
                parsed.Nutrient = second;
                i = 2;
            }
            if (i < args.Length && TryFloat(args[i], out float amount)) {
                parsed.Amount = amount;
                i++;
            }
            if (i < args.Length) {
                parsed.PlayerName = args[i];
                i++;
            }
            if (i < args.Length) {
                error = Usage;
                return false;
            }
            if (args.Length >= 2 && parsed.Nutrient == "all" && parsed.Amount == null
                && parsed.PlayerName == null && second != "all") {
                error = "lydevkit: nutrition needs fruit, vegetable, protein, grain, dairy, or all";
                return false;
            }
            return true;
        }

        public static bool IsNutrient(string name)
        {
            return name == "fruit" || name == "vegetable" || name == "protein"
                || name == "grain" || name == "dairy";
        }

        static bool ParseVitals(string[] args, ParsedCommand parsed, out string error)
        {
            error = null;
            if (args.Length == 1) return true;
            if (TryFloat(args[1], out float amount)) {
                parsed.Amount = amount;
                if (args.Length >= 3) parsed.PlayerName = args[2];
                if (args.Length > 3) {
                    error = Usage;
                    return false;
                }
                return true;
            }
            parsed.PlayerName = args[1];
            if (args.Length > 2) {
                error = Usage;
                return false;
            }
            return true;
        }

        static bool TryFloat(string text, out float value) =>
            float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);

        static bool TryDouble(string text, out double value) =>
            double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
    }
}
