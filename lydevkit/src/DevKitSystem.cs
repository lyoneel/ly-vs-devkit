using System;
using Vintagestory.API.Common;
using Vintagestory.API.Datastructures;
using Vintagestory.API.Server;

namespace lydevkit
{
    public class DevKitSystem : ModSystem
    {
        ICoreServerAPI api;
        DevKitConfig config;
        KitService kits;
        SpawnService spawns;
        DevKitCommand command;
        AgentCommand agent;

        public override bool ShouldLoad(EnumAppSide forSide) => forSide == EnumAppSide.Server;

        public override void StartServerSide(ICoreServerAPI serverApi)
        {
            api = serverApi;
            config = DevKitConfig.LoadOrSeed(api.DataBasePath, Log);
            kits = new KitService(api, config, Log);
            spawns = new SpawnService(api);
            command = new DevKitCommand(api, config, kits, spawns, Log);
            agent = new AgentCommand(Log);

            api.Event.PlayerNowPlaying += OnNowPlaying;
            api.Event.PlayerRespawn += OnRespawn;
            api.Event.PlayerChat += OnChat;
            api.Event.ServerRunPhase(EnumServerRunPhase.RunGame, OnRunGame);

            api.ChatCommands.GetOrCreate("lydev")
                .WithDescription("Debug dress, kit, weather, spawn, vitals, day, and clear.")
                .IgnoreAdditionalArgs()
                .RequiresPrivilege(Privilege.controlserver)
                .HandleWith(args => command.Handle(args));

            api.ChatCommands.GetOrCreate("lyagent")
                .WithDescription("Send a message to the agent console.")
                .IgnoreAdditionalArgs()
                .RequiresPrivilege(Privilege.controlserver)
                .HandleWith(args => agent.Handle(args));

            Log("lydevkit: started");
        }

        void OnRunGame()
        {
            CatalogProbe.Run(api, Log);
        }

        void OnNowPlaying(IServerPlayer byPlayer)
        {
            CatalogProbe.LogInventory(byPlayer, "PlayerNowPlaying before kit", Log);
            TryJoinKit(byPlayer);
        }

        void TryJoinKit(IServerPlayer byPlayer)
        {
            if (byPlayer?.Entity == null) return;
            if (!byPlayer.GetModData("createCharacter", false)) {
                api.Event.RegisterCallback(_ => TryJoinKit(byPlayer), 500);
                return;
            }

            kits.OnReady(byPlayer);
            CatalogProbe.LogInventory(byPlayer, "PlayerNowPlaying after kit", Log);
        }

        void OnRespawn(IServerPlayer byPlayer)
        {
            CatalogProbe.LogInventory(byPlayer, "PlayerRespawn before kit", Log);
            kits.OnRespawn(byPlayer);
            CatalogProbe.LogInventory(byPlayer, "PlayerRespawn after kit", Log);
        }

        void OnChat(IServerPlayer byPlayer, int channelId, ref string message, ref string data, BoolRef consumed)
        {
            if (byPlayer == null || string.IsNullOrEmpty(message)) return;
            Log(AgentMessage.ChatLine(byPlayer.PlayerName, message));
        }

        void Log(string message)
        {
            api.Logger.Notification(message);
        }
    }
}
