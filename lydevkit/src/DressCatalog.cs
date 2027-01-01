using System;
using System.Collections.Generic;

namespace lydevkit
{
    public sealed class DressPiece
    {
        public int Slot;
        public string Code;
        public DressPiece(int slot, string code) { Slot = slot; Code = code; }
    }

    public sealed class DressLoadout
    {
        public bool ClearAll;
        public bool ClearArmor;
        public List<DressPiece> Worn = new List<DressPiece>();
    }

    public static class DressCatalog
    {
        static readonly Dictionary<string, string[]> Clothing = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            { "commoner", new[] { "clothes-upperbody-commoner-shirt", "clothes-lowerbody-commoner-trousers", "clothes-foot-commoner-boots", "clothes-hand-commoner-gloves", "clothes-upperbodyover-commoner-coat" } },
            { "tailor", new[] { "clothes-upperbody-tailor-blouse", "clothes-lowerbody-tailor-trousers", "clothes-foot-tailor-shoes", "clothes-hand-tailor-gloves", "clothes-face-tailor-mask", "clothes-waist-tailor-belt", "clothes-arm-tailor-needlepuff", "clothes-upperbodyover-tailor-jacket" } },
            { "hunter", new[] { "clothes-head-hunter-cape", "clothes-shoulder-hunter-poncho", "clothes-upperbody-hunter-shirt", "clothes-lowerbody-hunter-leggings", "clothes-foot-hunter-boots", "clothes-hand-hunter-gloves", "clothes-face-hunter-mask", "clothes-upperbodyover-hunter-coat" } },
            { "miner", new[] { "clothes-shoulder-miner", "clothes-upperbody-miner", "clothes-lowerbody-miner", "clothes-foot-miner", "clothes-hand-miner", "clothes-face-miner", "clothes-waist-miner", "clothes-upperbodyover-miner" } },
            { "surgeon", new[] { "clothes-shoulder-surgeon", "clothes-upperbody-surgeon", "clothes-lowerbody-surgeon", "clothes-foot-surgeon", "clothes-hand-surgeon", "clothes-face-surgeon", "clothes-upperbodyover-surgeon" } },
            { "scribe", new[] { "clothes-shoulder-scribe", "clothes-upperbody-scribe", "clothes-lowerbody-scribe", "clothes-foot-scribe", "clothes-hand-scribe", "clothes-waist-scribe" } },
            { "survivor", new[] { "clothes-shoulder-survivor", "clothes-upperbody-survivor", "clothes-lowerbody-survivor", "clothes-foot-survivor", "clothes-hand-survivor", "clothes-face-survivor" } },
            { "blackguard", new[] { "clothes-upperbody-blackguard-shirt", "clothes-lowerbody-blackguard-leggings", "clothes-foot-blackguard-shoes", "clothes-emblem-blackguard-pin", "clothes-waist-blackguard-belt" } },
            { "forlorn", new[] { "clothes-shoulder-forlorn-sash", "clothes-upperbody-forlorn-tunic", "clothes-lowerbody-forlorn-pants", "clothes-foot-forlorn-shoes", "clothes-hand-forlorn-bracer", "clothes-neck-forlorn-talisman", "clothes-face-forlorn-veil", "clothes-waist-forlorn-belt" } },
            { "merchant", new[] { "clothes-head-merchant-hat", "clothes-upperbody-merchant-shirt", "clothes-lowerbody-merchant-pants", "clothes-foot-merchant-shoes", "clothes-neck-merchant-amulet", "clothes-waist-merchant-belt", "clothes-arm-merchant-bracelet" } },
            { "noble", new[] { "clothes-head-noble-fillet", "clothes-shoulder-noble-fur-collar", "clothes-upperbody-noble-shirt", "clothes-lowerbody-noble-pants", "clothes-foot-noble-shoes", "clothes-hand-noble-riding-gloves", "clothes-neck-noble-necklace", "clothes-waist-noble-sash" } },
            { "prince", new[] { "clothes-upperbody-prince-tunic", "clothes-lowerbody-prince-breeches", "clothes-foot-prince-boots", "clothes-hand-prince-gloves", "clothes-waist-prince-waistband" } },
            { "aristocrat", new[] { "clothes-shoulder-aristocrat-mantle", "clothes-upperbody-aristocrat-shirt", "clothes-lowerbody-aristocrat-leggings", "clothes-foot-aristocrat-shoes", "clothes-waist-aristocrat-belt" } },
            { "jailor", new[] { "clothes-head-jailors-hat", "clothes-upperbody-jailor-tunic", "clothes-lowerbody-jailor-pants", "clothes-foot-jailor-boots", "clothes-waist-jailor-belt" } },
            { "lackey", new[] { "clothes-head-lackey-hat", "clothes-upperbody-lackey-shirt", "clothes-lowerbody-lackey-breeches", "clothes-foot-lackey-shoes", "clothes-hand-lackey-gloves" } },
            { "malefactor", new[] { "clothes-shoulder-malefactor-cloak", "clothes-upperbody-malefactor-shirt", "clothes-lowerbody-malefactor-trousers", "clothes-foot-malefactor-boots", "clothes-hand-malefactor-gloves", "clothes-neck-malefactor-pendant", "clothes-face-malefactor-mask", "clothes-waist-malefactor-sash", "clothes-upperbodyover-malefactor-tunic" } },
            { "clockmaker", new[] { "clothes-shoulder-clockmaker-apron", "clothes-upperbody-clockmaker-shirt", "clothes-lowerbody-clockmaker-pants", "clothes-foot-clockmaker-shoes", "clothes-hand-clockmaker-wristguard", "clothes-waist-clockmaker-belt", "clothes-upperbodyover-clockmaker-tunic" } },
            { "shepherd", new[] { "clothes-head-shepherds-cowl", "clothes-upperbody-shepherd-tunic", "clothes-lowerbody-shepherd-pants", "clothes-foot-shepherd-sandals" } },
            { "squire", new[] { "clothes-head-squire-hood", "clothes-shoulder-squire-tunic", "clothes-upperbody-squire-shirt", "clothes-lowerbody-squire-pants", "clothes-foot-squire-boots", "clothes-emblem-squire-emblem", "clothes-waist-squire-belt", "clothes-arm-squire-bracers" } },
            { "messenger", new[] { "clothes-head-messengers-hat", "clothes-upperbody-messenger-shirt", "clothes-lowerbody-messenger-trousers", "clothes-foot-messenger-shoes", "clothes-emblem-messenger-pin", "clothes-waist-messenger-belt" } },
            { "minstrel", new[] { "clothes-head-minstrel-hat", "clothes-shoulder-minstrel-coat", "clothes-upperbody-minstrel-shirt", "clothes-lowerbody-minstrel-pants", "clothes-foot-minstrel-boots", "clothes-hand-minstrel-gloves" } },
            { "king", new[] { "clothes-upperbody-king", "clothes-lowerbody-king", "clothes-foot-king", "clothes-hand-king", "clothes-neck-king", "clothes-waist-king", "clothes-upperbodyover-king" } },
            { "marketeer", new[] { "clothes-head-marketeer", "clothes-shoulder-marketeer", "clothes-upperbody-marketeer", "clothes-lowerbody-marketeer", "clothes-foot-marketeer", "clothes-neck-marketeer", "clothes-face-marketeer", "clothes-waist-marketeer", "clothes-upperbodyover-marketeer" } },
            { "rottenking", new[] { "clothes-head-rottenking", "clothes-upperbody-rottenking", "clothes-lowerbody-rottenking", "clothes-foot-rottenking", "clothes-hand-rottenking", "clothes-neck-rottenking", "clothes-face-rottenking", "clothes-waist-rottenking", "clothes-upperbodyover-rottenking" } },
            { "alchemist", new[] { "clothes-head-alchemist", "clothes-shoulder-alchemist", "clothes-upperbody-alchemist", "clothes-lowerbody-alchemist", "clothes-foot-alchemist", "clothes-waist-alchemist" } },
            { "forgotten", new[] { "clothes-upperbody-forgotten", "clothes-lowerbody-forgotten", "clothes-foot-forgotten", "clothes-hand-forgotten", "clothes-neck-forgotten", "clothes-face-forgotten", "clothes-upperbodyover-forgotten" } },
            { "arctichunter", new[] { "clothes-upperbody-arctichunter", "clothes-lowerbody-arctichunter", "clothes-foot-arctichunter", "clothes-hand-arctichunter", "clothes-upperbodyover-arctichunter" } },
            { "embroideredfur", new[] { "clothes-upperbody-embroideredfur", "clothes-lowerbody-embroideredfur", "clothes-foot-embroideredfur", "clothes-hand-embroideredfur", "clothes-upperbodyover-embroideredfur" } },
            { "arcticfisher", new[] { "clothes-upperbody-arcticfisher", "clothes-lowerbody-arcticfisher", "clothes-foot-arcticfisher", "clothes-hand-arcticfisher", "clothes-upperbodyover-arcticfisher" } },
            { "emeraldreindeerherder", new[] { "clothes-head-emeraldreindeerherder", "clothes-shoulder-emeraldreindeerherder", "clothes-upperbody-emeraldreindeerherder", "clothes-lowerbody-emeraldreindeerherder", "clothes-foot-emeraldreindeerherder", "clothes-hand-emeraldreindeerherder", "clothes-upperbodyover-emeraldreindeerherder" } },
            { "acrobat", new[] { "clothes-head-acrobat", "clothes-shoulder-acrobat", "clothes-upperbody-acrobat", "clothes-lowerbody-acrobat", "clothes-foot-acrobat", "clothes-face-acrobat", "clothes-arm-acrobat" } },
            { "jester", new[] { "clothes-head-jester", "clothes-upperbody-jester", "clothes-lowerbody-jester", "clothes-foot-jester" } },
            { "beggar", new[] { "clothes-upperbody-beggar", "clothes-lowerbody-beggar", "clothes-foot-beggar", "clothes-hand-beggar", "clothes-waist-beggar" } },
            { "wanderer", new[] { "clothes-shoulder-wanderer", "clothes-upperbody-wanderer", "clothes-lowerbody-wanderer", "clothes-foot-wanderer", "clothes-waist-wanderer" } },
            { "warrior", new[] { "clothes-upperbody-warrior", "clothes-lowerbody-warrior", "clothes-foot-warrior", "clothes-waist-warrior" } },
            { "centurion", new[] { "clothes-upperbody-centurion", "clothes-lowerbody-centurion", "clothes-foot-centurion", "clothes-waist-centurion" } },
            { "popinjay", new[] { "clothes-head-popinjay", "clothes-shoulder-popinjay", "clothes-upperbody-popinjay", "clothes-lowerbody-popinjay", "clothes-foot-popinjay", "clothes-waist-popinjay" } },
            { "farmhand", new[] { "clothes-upperbody-farmhand", "clothes-lowerbody-farmhand", "clothes-foot-farmhand", "clothes-waist-farmhand" } },
            { "nadiya-barber", new[] { "clothes-nadiya-head-barber", "clothes-nadiya-shoulder-barber", "clothes-nadiya-upperbody-barber", "clothes-nadiya-lowerbody-barber", "clothes-nadiya-foot-barber", "clothes-nadiya-hand-barber", "clothes-nadiya-face-barber", "clothes-nadiya-waist-barber" } },
            { "nadiya-blacksmith", new[] { "clothes-nadiya-head-blacksmith", "clothes-nadiya-shoulder-blacksmith", "clothes-nadiya-upperbody-blacksmith", "clothes-nadiya-lowerbody-blacksmith", "clothes-nadiya-foot-blacksmith", "clothes-nadiya-hand-blacksmith", "clothes-nadiya-face-blacksmith" } },
            { "nadiya-guard", new[] { "clothes-nadiya-head-guard", "clothes-nadiya-shoulder-guard", "clothes-nadiya-upperbody-guard", "clothes-nadiya-lowerbody-guard", "clothes-nadiya-foot-guard", "clothes-nadiya-waist-guard" } },
            { "nadiya-hunter", new[] { "clothes-nadiya-head-hunter", "clothes-nadiya-shoulder-hunter", "clothes-nadiya-upperbody-hunter", "clothes-nadiya-lowerbody-hunter", "clothes-nadiya-foot-hunter", "clothes-nadiya-hand-hunter", "clothes-nadiya-face-hunter", "clothes-nadiya-waist-hunter" } },
            { "nadiya-innkeeper", new[] { "clothes-nadiya-head-innkeeper", "clothes-nadiya-shoulder-innkeeper", "clothes-nadiya-upperbody-innkeeper", "clothes-nadiya-lowerbody-innkeeper", "clothes-nadiya-foot-innkeeper", "clothes-nadiya-waist-innkeeper" } },
            { "nadiya-miner", new[] { "clothes-nadiya-head-miner", "clothes-nadiya-upperbody-miner", "clothes-nadiya-lowerbody-miner", "clothes-nadiya-foot-miner", "clothes-nadiya-hand-miner", "clothes-nadiya-face-miner", "clothes-nadiya-waist-miner", "clothes-nadiya-upperbodyover-miner" } },
            { "nadiya-miner-clean", new[] { "clothes-nadiya-upperbody-miner-clean", "clothes-nadiya-lowerbody-miner-clean", "clothes-nadiya-foot-miner-clean", "clothes-nadiya-hand-miner-clean", "clothes-nadiya-upperbodyover-miner-clean" } },
            { "nadiya-tailor", new[] { "clothes-nadiya-head-tailor", "clothes-nadiya-upperbody-tailor", "clothes-nadiya-lowerbody-tailor", "clothes-nadiya-foot-tailor", "clothes-nadiya-waist-tailor", "clothes-nadiya-upperbodyover-tailor" } },
            { "nadiya-beekeeper", new[] { "clothes-nadiya-head-beekeeper", "clothes-nadiya-upperbody-beekeeper", "clothes-nadiya-lowerbody-beekeeper", "clothes-nadiya-foot-beekeeper", "clothes-nadiya-hand-beekeeper", "clothes-nadiya-waist-beekeeper", "clothes-nadiya-upperbodyover-beekeeper" } },
            { "nadiya-fisher", new[] { "clothes-nadiya-head-fisher", "clothes-nadiya-shoulder-fisher", "clothes-nadiya-upperbody-fisher", "clothes-nadiya-lowerbody-fisher", "clothes-nadiya-foot-fisher", "clothes-nadiya-hand-fisher", "clothes-nadiya-waist-fisher" } },
            { "nadiya-musician", new[] { "clothes-nadiya-head-musician", "clothes-nadiya-shoulder-musician", "clothes-nadiya-upperbody-musician", "clothes-nadiya-lowerbody-musician", "clothes-nadiya-foot-musician", "clothes-nadiya-waist-musician", "clothes-nadiya-upperbodyover-musician" } },
            { "nadiya-winter1", new[] { "clothes-nadiya-head-winter1", "clothes-nadiya-shoulder-winter1", "clothes-nadiya-upperbody-winter1", "clothes-nadiya-lowerbody-winter1", "clothes-nadiya-foot-winter1", "clothes-nadiya-hand-winter1", "clothes-nadiya-waist-winter1", "clothes-nadiya-upperbodyover-winter1" } },
            { "nadiya-winter2", new[] { "clothes-nadiya-head-winter2", "clothes-nadiya-upperbody-winter2", "clothes-nadiya-lowerbody-winter2", "clothes-nadiya-foot-winter2", "clothes-nadiya-hand-winter2", "clothes-nadiya-waist-winter2", "clothes-nadiya-upperbodyover-winter2" } },
            { "nadiya-alchemist", new[] { "clothes-nadiya-head-alchemist", "clothes-nadiya-shoulder-alchemist", "clothes-nadiya-upperbody-alchemist", "clothes-nadiya-lowerbody-alchemist", "clothes-nadiya-foot-alchemist", "clothes-nadiya-hand-alchemist", "clothes-nadiya-face-alchemist", "clothes-nadiya-waist-alchemist" } },
            { "nadiya-shepherd", new[] { "clothes-nadiya-head-shepherd", "clothes-nadiya-shoulder-shepherd", "clothes-nadiya-upperbody-shepherd", "clothes-nadiya-lowerbody-shepherd", "clothes-nadiya-foot-shepherd", "clothes-nadiya-hand-shepherd", "clothes-nadiya-waist-shepherd" } },
        };

        static readonly string[] ArmorSets = new[]
        {
            "lamellar-wood",
            "lamellar-copper",
            "lamellar-tinbronze",
            "lamellar-bismuthbronze",
            "lamellar-blackbronze",
            "sewn-leather",
            "sewn-linen",
            "tailored-blue-linen",
            "tailored-brown-linen",
            "tailored-gray-linen",
            "tailored-black-linen",
            "tailored-green-linen",
            "tailored-orange-linen",
            "tailored-pink-linen",
            "tailored-plain-linen",
            "tailored-purple-linen",
            "tailored-red-linen",
            "tailored-white-linen",
            "tailored-yellow-linen",
            "brigandine-copper",
            "brigandine-tinbronze",
            "brigandine-bismuthbronze",
            "brigandine-blackbronze",
            "brigandine-iron",
            "brigandine-meteoriciron",
            "brigandine-steel",
            "chain-copper",
            "chain-tinbronze",
            "chain-bismuthbronze",
            "chain-blackbronze",
            "chain-iron",
            "chain-meteoriciron",
            "chain-steel",
            "chain-gold",
            "chain-silver",
            "scale-copper",
            "scale-tinbronze",
            "scale-bismuthbronze",
            "scale-blackbronze",
            "scale-iron",
            "scale-meteoriciron",
            "scale-steel",
            "plate-copper",
            "plate-tinbronze",
            "plate-bismuthbronze",
            "plate-blackbronze",
            "plate-iron",
            "plate-meteoriciron",
            "plate-steel",
            "plate-gold",
            "plate-silver",
            "antique-blackguard-pristine",
            "antique-blackguard-damaged",
            "antique-blackguard-broken",
            "antique-forlorn-pristine",
            "antique-forlorn-damaged",
            "antique-forlorn-broken",
            "hide-bear-black",
            "hide-bear-brown",
            "hide-bear-panda",
            "hide-bear-polar",
            "hide-bear-sun",
        };

        static readonly Dictionary<string, string> MetalArmor = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "wood", "lamellar-wood" },
            { "tinbronze", "lamellar-tinbronze" },
            { "bismuthbronze", "lamellar-bismuthbronze" },
            { "blackbronze", "lamellar-blackbronze" },
            { "leather", "sewn-leather" },
            { "linen", "sewn-linen" },
            { "copper", "lamellar-copper" },
            { "iron", "plate-iron" },
            { "meteoriciron", "plate-meteoriciron" },
            { "steel", "plate-steel" },
            { "gold", "plate-gold" },
            { "silver", "plate-silver" },
        };

        public static readonly string[] CommonerClothes = Clothing["commoner"];

        public static bool IsArmorSet(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            foreach (string set in ArmorSets) if (string.Equals(set, name, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        public static bool IsMetalShortcut(string name) => !string.IsNullOrWhiteSpace(name) && MetalArmor.ContainsKey(name);

        public static IEnumerable<string> AllArmorSets() => ArmorSets;
        public static IEnumerable<string> AllClothingSets() => Clothing.Keys;

        public static bool TryGet(string set, out DressLoadout loadout)
        {
            loadout = null;
            if (string.IsNullOrWhiteSpace(set)) return false;
            if (string.Equals(set, "naked", StringComparison.OrdinalIgnoreCase)) {
                loadout = new DressLoadout { ClearAll = true, ClearArmor = true };
                return true;
            }
            if (Clothing.TryGetValue(set, out string[] clothes)) {
                loadout = new DressLoadout { ClearAll = true, ClearArmor = true };
                AddClothes(loadout, clothes);
                return true;
            }
            string armorName = null;
            if (MetalArmor.TryGetValue(set, out string mapped)) armorName = mapped;
            else if (IsArmorSet(set)) armorName = set;
            if (armorName == null) return false;
            loadout = new DressLoadout { ClearAll = true, ClearArmor = true };
            AddClothes(loadout, CommonerClothes);
            loadout.Worn.Add(new DressPiece(12, "armor-head-" + armorName));
            loadout.Worn.Add(new DressPiece(13, "armor-body-" + armorName));
            loadout.Worn.Add(new DressPiece(14, "armor-legs-" + armorName));
            return true;
        }

        public static int SlotOf(string code)
        {
            if (code.StartsWith("armor-head-")) return 12;
            if (code.StartsWith("armor-body-")) return 13;
            if (code.StartsWith("armor-legs-")) return 14;
            string rest = code.StartsWith("clothes-nadiya-") ? code.Substring("clothes-nadiya-".Length) : code.Substring("clothes-".Length);
            if (rest.StartsWith("upperbodyover-")) return 11;
            if (rest.StartsWith("upperbody-")) return 2;
            if (rest.StartsWith("lowerbody-")) return 3;
            if (rest.StartsWith("shoulder-")) return 1;
            if (rest.StartsWith("emblem-")) return 7;
            if (rest.StartsWith("head-")) return 0;
            if (rest.StartsWith("foot-")) return 4;
            if (rest.StartsWith("hand-")) return 5;
            if (rest.StartsWith("neck-")) return 6;
            if (rest.StartsWith("face-")) return 8;
            if (rest.StartsWith("waist-")) return 9;
            if (rest.StartsWith("arm-")) return 10;
            throw new InvalidOperationException(code);
        }

        static void AddClothes(DressLoadout loadout, string[] codes)
        {
            foreach (string code in codes) loadout.Worn.Add(new DressPiece(SlotOf(code), code));
        }
    }
}
