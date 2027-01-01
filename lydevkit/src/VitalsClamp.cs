namespace lydevkit
{
    public static class VitalsClamp
    {
        public static float ClampHealth(float amount, float maxHealth)
        {
            if (amount < 0f) return 0f;
            if (amount > maxHealth) return maxHealth;
            return amount;
        }

        public static float ClampFood(float amount, float maxSaturation)
        {
            if (amount < 0f) return 0f;
            if (amount > maxSaturation) return maxSaturation;
            return amount;
        }

        public static float ClampNutrition(float amount, float maxSaturation)
        {
            return ClampFood(amount, maxSaturation);
        }

        public static float ClampTemp(float celsius)
        {
            if (celsius < 31f) return 31f;
            if (celsius > 45f) return 45f;
            return celsius;
        }

        public static bool TryStability(float percent, out double ownStability)
        {
            ownStability = 0;
            if (percent < 0f || percent > 100f) return false;
            ownStability = percent / 100.0;
            return true;
        }
    }
}
