using System.Globalization;
using Vintagestory.API.Common;
using Vintagestory.API.Server;
using Vintagestory.GameContent;

namespace lydevkit
{
    public static class VitalsService
    {
        public static string Heal(IServerPlayer player, float? amount)
        {
            EntityBehaviorHealth health = player.Entity.GetBehavior<EntityBehaviorHealth>();
            if (health == null) return "lydevkit: no health behavior";
            float value = amount.HasValue ? VitalsClamp.ClampHealth(amount.Value, health.MaxHealth) : health.MaxHealth;
            health.Health = value;
            return "lydevkit: health set to " + value.ToString(CultureInfo.InvariantCulture) + " on " + player.PlayerName;
        }

        public static string Food(IServerPlayer player, float? amount)
        {
            EntityBehaviorHunger hunger = player.Entity.GetBehavior<EntityBehaviorHunger>();
            if (hunger == null) return "lydevkit: no hunger behavior";
            float value = amount.HasValue ? VitalsClamp.ClampFood(amount.Value, hunger.MaxSaturation) : hunger.MaxSaturation;
            hunger.Saturation = value;
            return "lydevkit: food set to " + value.ToString(CultureInfo.InvariantCulture) + " on " + player.PlayerName;
        }

        public static string Satiety(IServerPlayer player, float? amount)
        {
            string food = Food(player, amount);
            if (food.StartsWith("lydevkit: food set to ")) {
                return "lydevkit: satiety set to " + food.Substring("lydevkit: food set to ".Length);
            }
            return food;
        }

        public static string Nutrition(IServerPlayer player, string nutrient, float? amount)
        {
            EntityBehaviorHunger hunger = player.Entity.GetBehavior<EntityBehaviorHunger>();
            if (hunger == null) return "lydevkit: no hunger behavior";
            string name = string.IsNullOrEmpty(nutrient) ? "all" : nutrient.ToLowerInvariant();
            if (name != "all" && !CommandParse.IsNutrient(name)) {
                return "lydevkit: nutrition needs fruit, vegetable, protein, grain, dairy, or all";
            }
            float value = amount.HasValue
                ? VitalsClamp.ClampNutrition(amount.Value, hunger.MaxSaturation)
                : hunger.MaxSaturation;
            if (name == "all" || name == "fruit") hunger.FruitLevel = value;
            if (name == "all" || name == "vegetable") hunger.VegetableLevel = value;
            if (name == "all" || name == "protein") hunger.ProteinLevel = value;
            if (name == "all" || name == "grain") hunger.GrainLevel = value;
            if (name == "all" || name == "dairy") hunger.DairyLevel = value;
            string label = name == "all" ? "nutrition" : name;
            return "lydevkit: " + label + " set to " + value.ToString(CultureInfo.InvariantCulture) + " on " + player.PlayerName;
        }

        public static string Temp(IServerPlayer player, float? amount)
        {
            EntityBehaviorBodyTemperature temp = player.Entity.GetBehavior<EntityBehaviorBodyTemperature>();
            if (temp == null) return "lydevkit: no body temperature behavior";
            float value = amount.HasValue ? VitalsClamp.ClampTemp(amount.Value) : temp.NormalBodyTemperature;
            temp.CurBodyTemperature = value;
            return "lydevkit: temperature set to " + value.ToString(CultureInfo.InvariantCulture) + " on " + player.PlayerName;
        }

        public static string Stability(IServerPlayer player, float? amount)
        {
            EntityBehaviorTemporalStabilityAffected stability = player.Entity.GetBehavior<EntityBehaviorTemporalStabilityAffected>();
            if (stability == null) return "lydevkit: no temporal stability behavior";
            double value = 1;
            if (amount.HasValue) {
                if (!VitalsClamp.TryStability(amount.Value, out value)) {
                    return "lydevkit: stability percent must be 0 to 100";
                }
            }
            stability.OwnStability = value;
            return "lydevkit: stability set to " + (value * 100).ToString(CultureInfo.InvariantCulture) + " on " + player.PlayerName;
        }
    }
}
