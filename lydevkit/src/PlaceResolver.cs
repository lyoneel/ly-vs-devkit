using System;

namespace lydevkit
{
    public static class PlaceResolver
    {
        public static bool Resolve(
            string place,
            double targetX,
            double targetY,
            double targetZ,
            int nearBlocks,
            double hudX,
            double hudY,
            double hudZ,
            double originX,
            double originZ,
            Random random,
            out double x,
            out double y,
            out double z,
            out string error)
        {
            x = targetX;
            y = targetY;
            z = targetZ;
            error = null;

            string word = (place ?? "here").ToLowerInvariant();
            if (word == "here" || word == "") {
                return true;
            }

            if (word == "near") {
                if (nearBlocks < 1 || nearBlocks > 32) {
                    error = "lydevkit: near radius must be 1 to 32";
                    return false;
                }
                if (random == null) random = new Random();
                double angle = random.NextDouble() * Math.PI * 2.0;
                double dist = random.NextDouble() * nearBlocks;
                x = targetX + Math.Cos(angle) * dist;
                z = targetZ + Math.Sin(angle) * dist;
                y = targetY;
                return true;
            }

            if (word == "at") {
                x = hudX + originX;
                y = hudY;
                z = hudZ + originZ;
                return true;
            }

            error = "lydevkit: unknown place " + place;
            return false;
        }
    }
}
