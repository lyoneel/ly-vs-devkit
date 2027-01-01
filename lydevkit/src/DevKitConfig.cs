using System;
using System.IO;
using Newtonsoft.Json;

namespace lydevkit
{
    public sealed class KitState
    {
        public string armor = "copper";
        public string tools = "copper";
        public string backpack = KitCatalog.DefaultBackpack;
        public bool extras = true;
        public bool auto = true;
    }

    public sealed class DevKitConfig
    {
        public KitState kit = new KitState();

        public static string ConfigPath(string dataPath) => Path.Combine(dataPath, "ModConfig", "lydevkit.json");

        public static DevKitConfig LoadOrSeed(string dataPath, Action<string> log)
        {
            string path = ConfigPath(dataPath);
            Directory.CreateDirectory(Path.GetDirectoryName(path));

            DevKitConfig config;
            if (!File.Exists(path)) {
                config = new DevKitConfig();
                config.Clamp(log);
                File.WriteAllText(path, JsonConvert.SerializeObject(config, Formatting.Indented) + Environment.NewLine);
                log?.Invoke("lydevkit: seeded " + path);
                return config;
            }

            try {
                config = JsonConvert.DeserializeObject<DevKitConfig>(File.ReadAllText(path)) ?? new DevKitConfig();
            }
            catch (Exception ex) {
                log?.Invoke("lydevkit: could not read lydevkit.json, using defaults: " + ex.Message);
                config = new DevKitConfig();
            }

            if (config.kit == null) config.kit = new KitState();
            config.Clamp(log);
            return config;
        }

        public void Save(string dataPath, Action<string> log)
        {
            string path = ConfigPath(dataPath);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            if (kit == null) kit = new KitState();
            Clamp(log);
            File.WriteAllText(path, JsonConvert.SerializeObject(this, Formatting.Indented) + Environment.NewLine);
        }

        public void Clamp(Action<string> log)
        {
            if (kit == null) kit = new KitState();
            if (!KitCatalog.IsArmorChoice(kit.armor)) {
                log?.Invoke("lydevkit: unknown kit armor " + kit.armor + ", using copper");
                kit.armor = "copper";
            }
            if (!KitCatalog.IsToolsChoice(kit.tools)) {
                log?.Invoke("lydevkit: unknown kit tools " + kit.tools + ", using copper");
                kit.tools = "copper";
            }
            if (!KitCatalog.IsBackpackChoice(kit.backpack)) {
                log?.Invoke("lydevkit: unknown kit backpack " + kit.backpack + ", using " + KitCatalog.DefaultBackpack);
                kit.backpack = KitCatalog.DefaultBackpack;
            }
        }
    }
}
