using System;
using System.Collections.Generic;
using Vintagestory.API.Common;
using Vintagestory.API.Server;

namespace lydevkit
{
    public static class CatalogProbe
    {
        public static void Run(ICoreServerAPI api, Action<string> log)
        {
            var codes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string set in DressCatalog.AllClothingSets()) {
                if (!DressCatalog.TryGet(set, out DressLoadout loadout)) continue;
                foreach (DressPiece piece in loadout.Worn) codes.Add(piece.Code);
            }
            foreach (string set in DressCatalog.AllArmorSets()) {
                codes.Add("armor-head-" + set);
                codes.Add("armor-body-" + set);
                codes.Add("armor-legs-" + set);
            }
            foreach (string clothes in DressCatalog.CommonerClothes) codes.Add(clothes);

            string[] metals = { "copper", "tinbronze", "bismuthbronze", "blackbronze", "iron", "meteoriciron", "steel", "gold", "silver" };
            foreach (string metal in metals) {
                foreach (KitStack stack in KitCatalog.ToolStacks(metal)) codes.Add(stack.Code);
            }
            foreach (KitStack stack in KitCatalog.ExtraStacks()) codes.Add(stack.Code);
            foreach (string code in KitCatalog.BackpackItemCodes()) codes.Add(code);

            int missing = 0;
            foreach (string code in codes) {
                var location = new AssetLocation("game", code);
                Item item = api.World.GetItem(location);
                Block block = api.World.GetBlock(location);
                bool itemOk = item != null && item.Id != 0;
                bool blockOk = block != null && block.Id != 0;
                if (!itemOk && !blockOk) {
                    missing++;
                    log("lydevkit: catalog missing " + code);
                }
            }

            Item torchItem = api.World.GetItem(new AssetLocation("game", KitCatalog.TorchCode));
            Block torchBlock = api.World.GetBlock(new AssetLocation("game", KitCatalog.TorchCode));
            log("lydevkit: torch " + KitCatalog.TorchCode
                + " item " + (torchItem != null && torchItem.Id != 0)
                + " block " + (torchBlock != null && torchBlock.Id != 0));

            var hares = new List<string>();
            foreach (var type in api.World.EntityTypes) {
                string path = type?.Code?.Path;
                if (path != null && path.StartsWith("hare", StringComparison.OrdinalIgnoreCase)) hares.Add(path);
            }
            hares.Sort(StringComparer.OrdinalIgnoreCase);
            log("lydevkit: hare types " + string.Join(" ", hares));
            log("lydevkit: catalog checked " + codes.Count + " codes, missing " + missing);
        }

        public static void LogInventory(IServerPlayer player, string hook, Action<string> log)
        {
            if (player?.Entity == null) {
                log("lydevkit: " + hook + " entity missing");
                return;
            }

            IInventory character = player.InventoryManager.GetOwnInventory("character");
            var worn = new List<string>();
            if (character != null) {
                for (int i = 0; i < character.Count; i++) {
                    ItemStack stack = character[i]?.Itemstack;
                    worn.Add(i + ":" + (stack?.Collectible?.Code?.Path ?? "-"));
                }
            }

            int filled = 0;
            foreach (IInventory inv in player.InventoryManager.Inventories.Values) {
                if (inv == null) continue;
                if (string.Equals(inv.ClassName, "creative", StringComparison.OrdinalIgnoreCase)) continue;
                foreach (ItemSlot slot in inv) {
                    if (slot?.Itemstack != null) filled++;
                }
            }

            bool created = player.GetModData("createCharacter", false);
            log("lydevkit: " + hook + " " + player.PlayerName
                + " createCharacter " + created
                + " filled " + filled
                + " character " + string.Join(" ", worn)
                + " hotbar " + SlotList(player.InventoryManager.GetOwnInventory("hotbar"), 0)
                + " backpack " + SlotList(player.InventoryManager.GetOwnInventory("backpack"), 0));
        }

        static string SlotList(IInventory inv, int start)
        {
            if (inv == null) return "-";
            var parts = new List<string>();
            for (int i = start; i < inv.Count; i++) {
                ItemStack stack = inv[i]?.Itemstack;
                parts.Add(i + ":" + (stack?.Collectible?.Code?.Path ?? "-") + (stack == null ? "" : "x" + stack.StackSize));
            }
            return parts.Count == 0 ? "empty" : string.Join(" ", parts);
        }
    }
}
