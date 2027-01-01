using System;
using System.Collections.Generic;

namespace lydevkit
{
    public sealed class KitStack
    {
        public string Code;
        public int Count;
        public KitStack(string code, int count) { Code = code; Count = count; }
    }

    public static class KitCatalog
    {
        public const string TorchCode = "torch-basic-lit-up";
        public const string DefaultBackpack = "sturdy";

        static readonly Dictionary<string, string> Backpacks = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "basket", "basket-normal-reed" },
            { "hunter", "hunterbackpack" },
            { "linen", "linensack" },
            { "normal", "backpack-normal" },
            { "sturdy", "backpack-sturdy" }
        };

        static readonly string[] Metals = {
            "copper", "tinbronze", "bismuthbronze", "blackbronze", "iron", "meteoriciron", "steel", "gold", "silver", "wood", "leather", "linen"
        };

        static readonly string[] ToolMetals = {
            "copper", "tinbronze", "bismuthbronze", "blackbronze", "iron", "meteoriciron", "steel"
        };

        static readonly string[] Constructions = {
            "lamellar", "brigandine", "chain", "scale", "plate", "sewn", "tailored", "antique", "hide"
        };

        static readonly HashSet<string> Combined = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "copper", "tinbronze", "bismuthbronze", "blackbronze", "iron", "meteoriciron", "steel", "gold", "silver"
        };

        public static bool IsCombinedPreset(string name) => !string.IsNullOrWhiteSpace(name) && Combined.Contains(name);

        public static bool IsArmorChoice(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            if (string.Equals(name, "none", StringComparison.OrdinalIgnoreCase)) return true;
            if (DressCatalog.IsMetalShortcut(name) || DressCatalog.IsArmorSet(name)) return true;
            return false;
        }

        public static bool IsBackpackChoice(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            if (string.Equals(name, "none", StringComparison.OrdinalIgnoreCase)) return true;
            return Backpacks.ContainsKey(name);
        }

        public static string BackpackCode(string name)
        {
            if (string.IsNullOrWhiteSpace(name) || string.Equals(name, "none", StringComparison.OrdinalIgnoreCase)) {
                return null;
            }
            return Backpacks.TryGetValue(name, out string code) ? code : null;
        }

        public static string[] BackpackItemCodes()
        {
            var codes = new string[Backpacks.Count];
            Backpacks.Values.CopyTo(codes, 0);
            return codes;
        }

        public static bool IsToolsChoice(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            if (string.Equals(name, "none", StringComparison.OrdinalIgnoreCase)) return true;
            foreach (string metal in Metals) {
                if (string.Equals(metal, name, StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }

        public static string[] ArmorPieces(string armor)
        {
            if (string.IsNullOrWhiteSpace(armor) || string.Equals(armor, "none", StringComparison.OrdinalIgnoreCase)) {
                return Array.Empty<string>();
            }

            string set = ResolveArmorSet(armor);
            if (set == null) return Array.Empty<string>();
            return new[] { "armor-head-" + set, "armor-body-" + set, "armor-legs-" + set };
        }

        public static string ResolveArmorSet(string armor)
        {
            if (DressCatalog.IsArmorSet(armor)) return armor.ToLowerInvariant();
            if (!DressCatalog.TryGet(armor, out DressLoadout loadout)) return FallbackArmorSet(armor);
            foreach (DressPiece piece in loadout.Worn) {
                if (piece.Slot == 13 && piece.Code.StartsWith("armor-body-")) {
                    return piece.Code.Substring("armor-body-".Length);
                }
            }
            return FallbackArmorSet(armor);
        }

        static string FallbackArmorSet(string metal)
        {
            foreach (string construction in Constructions) {
                foreach (string set in DressCatalog.AllArmorSets()) {
                    if (set.StartsWith(construction + "-", StringComparison.OrdinalIgnoreCase)
                        && set.EndsWith("-" + metal, StringComparison.OrdinalIgnoreCase)) {
                        return set;
                    }
                }
            }
            return null;
        }

        public static List<KitStack> ToolStacks(string metal)
        {
            var stacks = new List<KitStack>();
            if (string.IsNullOrWhiteSpace(metal) || string.Equals(metal, "none", StringComparison.OrdinalIgnoreCase)) {
                return stacks;
            }

            string toolMetal = ResolveToolMetal(metal);
            string spear = SpearCode(metal, toolMetal);
            stacks.Add(new KitStack(spear, 1));
            stacks.Add(new KitStack("knife-generic-" + toolMetal, 1));
            stacks.Add(new KitStack("blade-falx-" + toolMetal, 1));
            stacks.Add(new KitStack("pickaxe-" + toolMetal, 1));
            stacks.Add(new KitStack("axe-felling-" + toolMetal, 1));
            stacks.Add(new KitStack("shovel-" + toolMetal, 1));
            stacks.Add(new KitStack("bow-simple", 1));
            stacks.Add(new KitStack("arrow-" + toolMetal, 32));
            stacks.Add(new KitStack(ShieldCode(metal), 1));
            return stacks;
        }

        static string SpearCode(string requested, string toolMetal)
        {
            if (string.Equals(requested, "gold", StringComparison.OrdinalIgnoreCase)) return "spear-generic-ornategold";
            if (string.Equals(requested, "silver", StringComparison.OrdinalIgnoreCase)) return "spear-generic-ornatesilver";
            return "spear-generic-" + toolMetal;
        }

        static string ShieldCode(string metal)
        {
            if (string.Equals(metal, "meteoriciron", StringComparison.OrdinalIgnoreCase)
                || string.Equals(metal, "steel", StringComparison.OrdinalIgnoreCase)
                || string.Equals(metal, "gold", StringComparison.OrdinalIgnoreCase)
                || string.Equals(metal, "silver", StringComparison.OrdinalIgnoreCase)) {
                return "shield-blackguard";
            }
            return "shield-crude";
        }

        static string ResolveToolMetal(string metal)
        {
            if (string.Equals(metal, "gold", StringComparison.OrdinalIgnoreCase)
                || string.Equals(metal, "silver", StringComparison.OrdinalIgnoreCase)) {
                return metal.ToLowerInvariant();
            }
            foreach (string known in ToolMetals) {
                if (string.Equals(known, metal, StringComparison.OrdinalIgnoreCase)) return known;
            }
            return "copper";
        }

        public static List<KitStack> ExtraStacks()
        {
            return new List<KitStack>
            {
                new KitStack("bread-spelt-perfect", 8),
                new KitStack("bandage-clean", 4),
                new KitStack(TorchCode, 8)
            };
        }
    }
}
