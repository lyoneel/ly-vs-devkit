using System.Collections.Generic;

namespace lydevkit
{
    public static class CallerTarget
    {
        public static bool Pick(string namedPlayer, IReadOnlyList<string> onlineNames, out List<string> names, out string error)
        {
            names = new List<string>();
            error = null;

            if (onlineNames == null || onlineNames.Count == 0) {
                error = "lydevkit: no online players";
                return false;
            }

            if (string.IsNullOrWhiteSpace(namedPlayer)) {
                foreach (string name in onlineNames) names.Add(name);
                return true;
            }

            foreach (string name in onlineNames) {
                if (string.Equals(name, namedPlayer, System.StringComparison.OrdinalIgnoreCase)) {
                    names.Add(name);
                    return true;
                }
            }

            error = "lydevkit: no online player named " + namedPlayer;
            return false;
        }
    }
}
