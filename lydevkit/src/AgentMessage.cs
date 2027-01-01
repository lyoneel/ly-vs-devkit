using System.Collections.Generic;

namespace lydevkit
{
    public static class AgentMessage
    {
        public const string Usage = "lydevkit: usage: /lyagent <message>";

        public static bool TryJoin(string[] args, out string text, out string error)
        {
            text = null;
            error = null;
            if (args == null || args.Length == 0) {
                error = Usage;
                return false;
            }

            var parts = new List<string>();
            for (int i = 0; i < args.Length; i++) {
                if (!string.IsNullOrWhiteSpace(args[i])) parts.Add(args[i]);
            }
            if (parts.Count == 0) {
                error = Usage;
                return false;
            }

            text = string.Join(" ", parts);
            return true;
        }

        public static string ConsoleLine(string playerName, string text)
        {
            return "lydevkit: agent " + Safe(playerName) + ": " + Safe(text);
        }

        public static string ChatLine(string playerName, string text)
        {
            return "lydevkit: chat " + Safe(playerName) + ": " + Safe(text);
        }

        static string Safe(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            return value.Replace("{", "").Replace("}", "");
        }
    }
}
