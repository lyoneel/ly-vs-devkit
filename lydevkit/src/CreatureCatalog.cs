using System;
using System.Collections.Generic;

namespace lydevkit
{
    public static class CreatureCatalog
    {
        static readonly Dictionary<string, string> Aliases = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "hen", "chicken-hen" },
            { "rooster", "chicken-rooster" },
            { "chicken", "chicken-rooster" },
            { "sheep", "sheep-bighorn-adult-male" },
            { "ram", "sheep-bighorn-adult-male" },
            { "wolf", "wolf-eurasian-adult-male" },
            { "hare", "hare-european-adult-male" },
            { "drifter", "drifter-normal" },
            { "bowtorn", "bowtorn-surface" }
        };

        public static bool TryResolve(string name, out string code)
        {
            code = null;
            if (string.IsNullOrWhiteSpace(name)) return false;
            if (Aliases.TryGetValue(name, out code)) return true;
            if (name.IndexOf('-') >= 0) {
                code = name;
                return true;
            }
            return false;
        }

        public static int ClampCount(int count)
        {
            if (count < 1) return 1;
            if (count > 16) return 16;
            return count;
        }

        public static bool IsValidCount(int count) => count >= 1 && count <= 16;
    }
}
