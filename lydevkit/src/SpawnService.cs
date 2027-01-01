using System;
using System.Collections.Generic;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;
using Vintagestory.API.Server;

namespace lydevkit
{
    public sealed class SpawnService
    {
        readonly ICoreServerAPI api;
        readonly HashSet<long> spawned = new HashSet<long>();
        readonly Random random = new Random();

        public SpawnService(ICoreServerAPI api)
        {
            this.api = api;
        }

        public string Spawn(ParsedCommand parsed, IReadOnlyList<string> onlineNames, System.Func<string, IServerPlayer> findPlayer)
        {
            if (!CreatureCatalog.IsValidCount(parsed.Count)) {
                return "lydevkit: spawn count must be 1 to 16";
            }
            if (!CreatureCatalog.TryResolve(parsed.Creature, out string code)) {
                return "lydevkit: unknown creature " + parsed.Creature;
            }

            EntityProperties type = api.World.GetEntityType(new AssetLocation("game", code));
            if (type == null) return "lydevkit: unknown creature " + parsed.Creature;

            if (parsed.Place == "at") {
                if (!TryOrigin(out double originX, out double originZ, out string originError)) return originError;
                if (!PlaceResolver.Resolve("at", 0, parsed.HudY, 0, 0, parsed.HudX, parsed.HudY, parsed.HudZ, originX, originZ, random,
                    out double x, out double y, out double z, out string placeError)) {
                    return placeError;
                }
                int placed = 0;
                for (int i = 0; i < parsed.Count; i++) {
                    if (SpawnOne(type, x, y, z)) placed++;
                }
                if (placed == 0) return "lydevkit: spawn failed";
                return "lydevkit: spawned " + placed + " " + code;
            }

            if (!CallerTarget.Pick(parsed.PlayerName, onlineNames, out List<string> names, out string pickError)) {
                return pickError;
            }

            int total = 0;
            foreach (string name in names) {
                IServerPlayer player = findPlayer(name);
                if (player?.Entity == null) continue;
                for (int i = 0; i < parsed.Count; i++) {
                    if (!PlaceResolver.Resolve(parsed.Place, player.Entity.Pos.X, player.Entity.Pos.Y, player.Entity.Pos.Z,
                        parsed.NearBlocks, 0, 0, 0, 0, 0, random,
                        out double x, out double y, out double z, out string placeError)) {
                        return placeError;
                    }
                    if (SpawnOne(type, x, y, z)) total++;
                }
            }

            if (total == 0) return "lydevkit: spawn failed";
            return "lydevkit: spawned " + total + " " + code + " beside " + names.Count + " player(s)";
        }

        public string Clear()
        {
            int removed = 0;
            var ids = new List<long>(spawned);
            foreach (long id in ids) {
                if (api.World.LoadedEntities.TryGetValue(id, out Entity entity) && entity != null) {
                    api.World.DespawnEntity(entity, new EntityDespawnData { Reason = EnumDespawnReason.Removed });
                    removed++;
                }
                spawned.Remove(id);
            }
            return "lydevkit: cleared " + removed;
        }

        bool SpawnOne(EntityProperties type, double x, double y, double z)
        {
            if (!FindFree(ref x, ref y, ref z)) return false;
            Entity entity = api.World.ClassRegistry.CreateEntity(type);
            entity.Pos.SetPos(x, y, z);
            entity.ServerPos.SetPos(x, y, z);
            api.World.SpawnEntity(entity);
            spawned.Add(entity.EntityId);
            return true;
        }

        bool FindFree(ref double x, ref double y, ref double z)
        {
            for (int up = 0; up <= 4; up++) {
                var pos = new BlockPos((int)Math.Floor(x), (int)Math.Floor(y + up), (int)Math.Floor(z));
                Block block = api.World.BlockAccessor.GetBlock(pos);
                if (block == null || block.Id == 0) {
                    y = y + up;
                    return true;
                }
            }
            return false;
        }

        bool TryOrigin(out double originX, out double originZ, out string error)
        {
            originX = 0;
            originZ = 0;
            error = null;
            try {
                var spawn = api.World.DefaultSpawnPosition;
                originX = spawn.X;
                originZ = spawn.Z;
                return true;
            }
            catch (Exception) {
                error = "lydevkit: spawn origin is not ready";
                return false;
            }
        }
    }
}
