using System;
using System.Collections.Generic;
using Vintagestory.API.Common;
using Vintagestory.API.Server;

namespace lydevkit
{
    public sealed class AgentCommand
    {
        readonly Action<string> log;

        public AgentCommand(Action<string> log)
        {
            this.log = log;
        }

        public TextCommandResult Handle(TextCommandCallingArgs args)
        {
            if (!AgentMessage.TryJoin(ReadArgs(args), out string text, out string error)) {
                return TextCommandResult.Success(error);
            }

            string name = args?.Caller?.Player?.PlayerName;
            if (string.IsNullOrEmpty(name)) name = "console";
            log(AgentMessage.ConsoleLine(name, text));
            return TextCommandResult.Success("lydevkit: agent message sent");
        }

        static string[] ReadArgs(TextCommandCallingArgs args)
        {
            if (args?.RawArgs == null || args.RawArgs.Length == 0) return Array.Empty<string>();
            var list = new List<string>();
            for (int i = 0; i < args.RawArgs.Length; i++) {
                if (!string.IsNullOrWhiteSpace(args.RawArgs[i])) list.Add(args.RawArgs[i]);
            }
            return list.ToArray();
        }
    }
}
