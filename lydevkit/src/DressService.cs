using System;
using Vintagestory.API.Common;
using Vintagestory.API.Server;

namespace lydevkit
{
    public static class DressService
    {
        public static string Apply(IServerPlayer player, DressLoadout loadout)
        {
            IInventory inventory = player.InventoryManager.GetOwnInventory("character");
            if (inventory == null) return "lydevkit: character inventory is missing";

            string[] codes = new string[15];
            if (loadout != null && loadout.Worn != null) {
                foreach (DressPiece piece in loadout.Worn) {
                    if (piece.Slot >= 0 && piece.Slot < 15) codes[piece.Slot] = piece.Code;
                }
            }

            for (int slot = 0; slot < 15; slot++) {
                string error = WriteSlot(player, inventory, slot, codes[slot]);
                if (error != null) return error;
            }
            return null;
        }

        public static string ApplyArmor(IServerPlayer player, string headCode, string bodyCode, string legsCode)
        {
            IInventory inventory = player.InventoryManager.GetOwnInventory("character");
            if (inventory == null) return "lydevkit: character inventory is missing";

            string error = WriteSlot(player, inventory, 12, headCode);
            if (error != null) return error;
            error = WriteSlot(player, inventory, 13, bodyCode);
            if (error != null) return error;
            return WriteSlot(player, inventory, 14, legsCode);
        }

        static string WriteSlot(IServerPlayer player, IInventory inventory, int slot, string code)
        {
            ItemSlot itemSlot = inventory[slot];
            itemSlot.Itemstack = null;
            if (!string.IsNullOrEmpty(code)) {
                ItemStack stack = ResolveStack(player, code);
                if (stack == null) return "lydevkit: unknown item " + code;
                itemSlot.Itemstack = stack;
            }
            itemSlot.MarkDirty();
            return null;
        }

        static ItemStack ResolveStack(IServerPlayer player, string code)
        {
            var location = new AssetLocation("game", code);
            Item item = player.Entity.World.GetItem(location);
            if (item != null) return new ItemStack(item, 1);
            Block block = player.Entity.World.GetBlock(location);
            if (block != null && block.Id != 0) return new ItemStack(block, 1);
            return null;
        }
    }
}
