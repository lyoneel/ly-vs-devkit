using System;
using System.Collections.Generic;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;
using Vintagestory.API.Server;

namespace lydevkit
{
    public sealed class KitService
    {
        readonly ICoreServerAPI api;
        readonly DevKitConfig config;
        readonly Action<string> log;

        public KitService(ICoreServerAPI api, DevKitConfig config, Action<string> log)
        {
            this.api = api;
            this.config = config;
            this.log = log;
        }

        public void OnReady(IServerPlayer player)
        {
            ApplyAuto(player);
        }

        public void OnRespawn(IServerPlayer player)
        {
            ApplyAuto(player);
        }

        void ApplyAuto(IServerPlayer player)
        {
            if (config.kit == null || !config.kit.auto) return;
            string result = ApplyNow(player, config.kit, combinedPreset: false);
            if (string.IsNullOrEmpty(result)) {
                result = "lydevkit: kit applied on " + player.PlayerName;
            }
            api.BroadcastMessageToAllGroups(result, EnumChatType.Notification);
        }

        public string ApplyNow(IServerPlayer player, KitState state, bool combinedPreset)
        {
            if (player?.Entity == null) return "lydevkit: player entity is missing";

            if (combinedPreset) {
                if (!DressCatalog.TryGet(state.armor == "none" ? "commoner" : state.armor, out DressLoadout loadout)
                    && !DressCatalog.TryGet("commoner", out loadout)) {
                    return "lydevkit: unknown kit armor " + state.armor;
                }
                if (state.armor == "none") {
                    DressCatalog.TryGet("commoner", out loadout);
                }
                else if (KitCatalog.IsCombinedPreset(state.armor) || DressCatalog.IsMetalShortcut(state.armor) || DressCatalog.IsArmorSet(state.armor)) {
                    DressCatalog.TryGet(state.armor == "none" ? "commoner" : ResolveDressName(state.armor), out loadout);
                }
                string dressError = DressService.Apply(player, loadout);
                if (dressError != null) return dressError;
            }
            else {
                string[] pieces = KitCatalog.ArmorPieces(state.armor);
                string armorError;
                if (pieces.Length == 3) armorError = DressService.ApplyArmor(player, pieces[0], pieces[1], pieces[2]);
                else armorError = DressService.ApplyArmor(player, null, null, null);
                if (armorError != null) return armorError;
            }

            WearBags(player, state.backpack);

            var leftover = new List<string>();
            foreach (KitStack stack in KitCatalog.ToolStacks(state.tools)) {
                GiveOrDrop(player, stack, leftover);
            }
            if (state.extras) {
                foreach (KitStack stack in KitCatalog.ExtraStacks()) {
                    GiveOrDrop(player, stack, leftover);
                }
            }

            if (leftover.Count > 0) {
                return "lydevkit: kit applied, leftover dropped " + string.Join(" ", leftover);
            }
            return null;
        }

        static string ResolveDressName(string armor)
        {
            if (DressCatalog.IsMetalShortcut(armor) || DressCatalog.IsArmorSet(armor)) return armor;
            string set = KitCatalog.ResolveArmorSet(armor);
            return set ?? "commoner";
        }

        void GiveOrDrop(IServerPlayer player, KitStack want, List<string> leftover)
        {
            if (AlreadyHolds(player, want.Code, want.Count)) return;

            ItemStack stack = ResolveStack(player, want.Code, want.Count);
            if (stack == null) {
                leftover.Add(want.Code);
                log?.Invoke("lydevkit: unknown kit item " + want.Code);
                return;
            }

            TryGive(player, stack);
            if (stack.StackSize <= 0) return;

            Vec3d pos = player.Entity.Pos.XYZ;
            player.Entity.World.SpawnItemEntity(stack, pos, null);
            leftover.Add(want.Code);
        }

        void WearBags(IServerPlayer player, string backpack)
        {
            string code = KitCatalog.BackpackCode(backpack);
            if (code == null) return;

            IInventory inv = player.InventoryManager.GetOwnInventory("backpack");
            if (inv == null) return;

            for (int i = 0; i < 4 && i < inv.Count; i++) {
                ItemSlot slot = inv[i];
                if (slot == null) continue;
                string have = slot.Itemstack?.Collectible?.Code?.Path;
                if (string.Equals(have, code, StringComparison.OrdinalIgnoreCase)) continue;
                if (slot.Itemstack != null) {
                    IHeldBag held = slot.Itemstack.Collectible?.GetCollectibleInterface<IHeldBag>();
                    if (held != null && !held.IsEmpty(slot.Itemstack)) continue;
                }

                ItemStack stack = ResolveStack(player, code, 1);
                if (stack == null) {
                    log?.Invoke("lydevkit: unknown kit item " + code);
                    return;
                }
                slot.Itemstack = stack;
                slot.MarkDirty();
            }
        }

        static void TryGive(IServerPlayer player, ItemStack stack)
        {
            player.InventoryManager.TryGiveItemstack(stack, true);
            if (stack.StackSize <= 0) return;
            PutInto(player.Entity.World, player.InventoryManager.GetOwnInventory("hotbar"), stack, 0);
            if (stack.StackSize <= 0) return;
            PutInto(player.Entity.World, player.InventoryManager.GetOwnInventory("backpack"), stack, 4);
        }

        static void PutInto(IWorldAccessor world, IInventory inv, ItemStack stack, int startSlot)
        {
            if (world == null || inv == null || stack == null || stack.StackSize <= 0) return;
            for (int pass = 0; pass < 2 && stack.StackSize > 0; pass++) {
                for (int i = startSlot; i < inv.Count && stack.StackSize > 0; i++) {
                    ItemSlot slot = inv[i];
                    if (slot == null) continue;
                    bool merge = pass == 0;
                    if (merge && (slot.Itemstack == null || slot.Itemstack.StackSize >= slot.Itemstack.Collectible.MaxStackSize)) continue;
                    if (!merge && slot.Itemstack != null) continue;
                    var source = new DummySlot(stack);
                    if (!slot.CanHold(source)) continue;
                    int moved = source.TryPutInto(world, slot, stack.StackSize);
                    if (moved > 0) slot.MarkDirty();
                }
            }
        }

        static bool AlreadyHolds(IServerPlayer player, string code, int count)
        {
            int have = 0;
            foreach (IInventory inv in player.InventoryManager.Inventories.Values) {
                if (inv == null) continue;
                if (string.Equals(inv.ClassName, "creative", StringComparison.OrdinalIgnoreCase)) continue;
                foreach (ItemSlot slot in inv) {
                    if (slot?.Itemstack?.Collectible?.Code == null) continue;
                    if (string.Equals(slot.Itemstack.Collectible.Code.Path, code, StringComparison.OrdinalIgnoreCase)) {
                        have += slot.Itemstack.StackSize;
                    }
                }
            }
            return have >= count;
        }

        static ItemStack ResolveStack(IServerPlayer player, string code, int count)
        {
            var location = new AssetLocation("game", code);
            Item item = player.Entity.World.GetItem(location);
            if (item != null) return new ItemStack(item, count);
            Block block = player.Entity.World.GetBlock(location);
            if (block != null && block.Id != 0) return new ItemStack(block, count);
            return null;
        }
    }
}
