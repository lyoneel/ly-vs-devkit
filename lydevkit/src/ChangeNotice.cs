namespace lydevkit
{
    public static class ChangeNotice
    {
        public static bool ShouldBroadcast(string subcommand, string reply)
        {
            if (subcommand == "status") return false;
            if (string.IsNullOrEmpty(reply)) return false;
            return reply.StartsWith("lydevkit: ");
        }
    }
}
