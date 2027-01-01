using System;
using System.Collections.Generic;
using System.IO;
using lydevkit;

namespace lydevkit.tests
{
    public static class Program
    {
        static int checks;
        static int failures;

        static void Check(bool condition, string label)
        {
            checks++;
            if (condition) {
                Console.WriteLine("ok   " + label);
                return;
            }

            failures++;
            Console.WriteLine("FAIL " + label);
        }

        static bool HasPiece(DressLoadout loadout, int slot, string code)
        {
            foreach (DressPiece piece in loadout.Worn) {
                if (piece.Slot == slot && piece.Code == code) return true;
            }
            return false;
        }

        static bool HasCode(List<KitStack> stacks, string code)
        {
            foreach (KitStack stack in stacks) {
                if (stack.Code == code) return true;
            }
            return false;
        }

        public static int Main()
        {
            string temp = Path.Combine(Path.GetTempPath(), "lydevkit-test-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(temp);
            try {
    DevKitConfig seeded = DevKitConfig.LoadOrSeed(temp, _ => { });
    Check(seeded.kit.armor == "copper", "default kit armor copper");
    Check(seeded.kit.tools == "copper", "default kit tools copper");
    Check(seeded.kit.extras, "default kit extras on");
    Check(seeded.kit.auto, "default kit auto on");
    Check(seeded.kit.backpack == "sturdy", "default kit backpack sturdy");
    string saved = File.ReadAllText(DevKitConfig.ConfigPath(temp));
    Check(!saved.Contains("uid") && !saved.Contains("player"), "saved json has no player-uid map");

    File.WriteAllText(DevKitConfig.ConfigPath(temp), "{\n  \"kit\": { \"armor\": \"not-a-set\", \"tools\": \"copper\", \"extras\": true, \"auto\": true }\n}\n");
    DevKitConfig clamped = DevKitConfig.LoadOrSeed(temp, _ => { });
    Check(clamped.kit.armor == "copper", "unknown armor clamps to copper");
    Check(clamped.kit.backpack == "sturdy", "missing backpack clamps to sturdy");

    File.WriteAllText(DevKitConfig.ConfigPath(temp), "{\n  \"kit\": { \"armor\": \"copper\", \"tools\": \"copper\", \"backpack\": \"not-a-bag\", \"extras\": true, \"auto\": true }\n}\n");
    DevKitConfig bagClamped = DevKitConfig.LoadOrSeed(temp, _ => { });
    Check(bagClamped.kit.backpack == "sturdy", "unknown backpack clamps to sturdy");

    Check(!DressCatalog.TryGet("no-such-set", out _), "unknown dress set returns false");
    Check(DressCatalog.TryGet("copper", out DressLoadout copper), "copper dress resolves");
    Check(HasPiece(copper, 13, "armor-body-lamellar-copper"), "copper wears lamellar copper body");
    Check(HasPiece(copper, 2, "clothes-upperbody-commoner-shirt"), "copper wears commoner shirt");
    Check(DressCatalog.TryGet("hunter", out DressLoadout hunter), "hunter dress resolves");
    Check(HasPiece(hunter, 0, "clothes-head-hunter-cape"), "hunter wears hunter cape");
    Check(DressCatalog.TryGet("nadiya-barber", out DressLoadout barber), "nadiya-barber dress resolves");
    Check(HasPiece(barber, 2, "clothes-nadiya-upperbody-barber"), "nadiya-barber wears nadiya upperbody");

    List<KitStack> copperTools = KitCatalog.ToolStacks("copper");
    Check(HasCode(copperTools, "spear-generic-copper"), "copper tools include copper spear");
    Check(HasCode(copperTools, "pickaxe-copper"), "copper tools include copper pickaxe");
    List<KitStack> steelTools = KitCatalog.ToolStacks("steel");
    Check(HasCode(steelTools, "blade-falx-steel"), "steel tools include steel falx");
    Check(HasCode(steelTools, "shield-blackguard"), "steel tools include blackguard shield");
    List<KitStack> goldTools = KitCatalog.ToolStacks("gold");
    Check(HasCode(goldTools, "spear-generic-ornategold"), "gold tools include ornate gold spear");
    Check(KitCatalog.BackpackCode("sturdy") == "backpack-sturdy", "sturdy backpack code");
    Check(KitCatalog.BackpackCode("hunter") == "hunterbackpack", "hunter backpack code");
    Check(KitCatalog.BackpackCode("none") == null, "none backpack has no code");
    Check(KitCatalog.IsBackpackChoice("basket") && KitCatalog.IsBackpackChoice("linen") && KitCatalog.IsBackpackChoice("normal"), "backpack tiers accepted");
    Check(!KitCatalog.IsBackpackChoice("mining"), "mining bag is not a kit backpack tier");

    Check(CreatureCatalog.TryResolve("wolf", out string wolf) && wolf == "wolf-eurasian-adult-male", "wolf alias");
    Check(CreatureCatalog.TryResolve("chicken", out string chicken) && chicken == "chicken-rooster", "chicken alias");
    Check(!CreatureCatalog.IsValidCount(0), "spawn count 0 rejected");
    Check(!CreatureCatalog.IsValidCount(17), "spawn count 17 rejected");
    Check(CreatureCatalog.IsValidCount(1) && CreatureCatalog.IsValidCount(16), "spawn count 1 and 16 accepted");

    Check(PlaceResolver.Resolve("at", 0, 0, 0, 0, 25, 32, 54, 511999, 512003, new Random(1),
        out double hx, out double hy, out double hz, out _), "hud conversion resolves");
    Check(hx == 512024 && hy == 32 && hz == 512057, "HUD 25 32 54 plus origin yields 512024 32 512057");

    var online = new List<string> { "LyoneeL", "Other" };
    Check(CallerTarget.Pick("LyoneeL", online, out List<string> named, out _) && named.Count == 1 && named[0] == "LyoneeL", "named player pick");
    Check(CallerTarget.Pick("", online, out List<string> all, out _) && all.Count == 2, "empty name returns every online player");
    Check(!CallerTarget.Pick("Missing", online, out _, out string unknown) && unknown == "lydevkit: no online player named Missing", "unknown name fails");
    Check(!CallerTarget.Pick("", new List<string>(), out _, out string none) && none == "lydevkit: no online players", "no online players fails");

    Check(VitalsClamp.ClampHealth(-1, 15) == 0, "health clamp low");
    Check(VitalsClamp.ClampHealth(20, 15) == 15, "health clamp high");
    Check(VitalsClamp.ClampFood(-1, 1500) == 0, "food clamp low");
    Check(VitalsClamp.ClampFood(2000, 1500) == 1500, "food clamp high");
    Check(VitalsClamp.ClampNutrition(-1, 1500) == 0, "nutrition clamp low");
    Check(VitalsClamp.ClampNutrition(2000, 1500) == 1500, "nutrition clamp high");
    Check(VitalsClamp.ClampTemp(20) == 31, "temp clamp low");
    Check(VitalsClamp.ClampTemp(50) == 45, "temp clamp high");
    Check(VitalsClamp.TryStability(0, out double s0) && s0 == 0, "stability 0");
    Check(VitalsClamp.TryStability(100, out double s100) && s100 == 1, "stability 100");
    Check(VitalsClamp.TryStability(25, out double s25) && s25 == 0.25, "stability 25");
    Check(!VitalsClamp.TryStability(101, out _), "stability 101 rejected");

    Check(CommandParse.TryParse(new[] { "dress", "copper" }, out ParsedCommand dressCopper, out _) && dressCopper.SetOrPreset == "copper", "parse dress copper");
    Check(CommandParse.TryParse(new[] { "dress", "copper", "LyoneeL" }, out ParsedCommand dressNamed, out _) && dressNamed.PlayerName == "LyoneeL", "parse dress copper LyoneeL");
    Check(CommandParse.TryParse(new[] { "dress", "hunter" }, out ParsedCommand dressHunter, out _) && dressHunter.SetOrPreset == "hunter", "parse dress hunter");
    Check(CommandParse.TryParse(new[] { "kit" }, out ParsedCommand kitBare, out _) && kitBare.Subcommand == "kit", "parse kit");
    Check(CommandParse.TryParse(new[] { "kit", "copper" }, out ParsedCommand kitCopper, out _) && kitCopper.SetOrPreset == "copper", "parse kit copper");
    Check(CommandParse.TryParse(new[] { "kit", "armor", "plate-steel" }, out ParsedCommand kitArmor, out _) && kitArmor.KitValue == "plate-steel", "parse kit armor plate-steel");
    Check(CommandParse.TryParse(new[] { "kit", "tools", "iron" }, out ParsedCommand kitTools, out _) && kitTools.KitValue == "iron", "parse kit tools iron");
    Check(CommandParse.TryParse(new[] { "kit", "backpack", "sturdy" }, out ParsedCommand kitBag, out _) && kitBag.KitField == "backpack" && kitBag.KitValue == "sturdy" && kitBag.PlayerName == null, "parse kit backpack sturdy");
    Check(CommandParse.TryParse(new[] { "kit", "backpack", "hunter", "LyoneeL" }, out ParsedCommand kitBagNamed, out _) && kitBagNamed.KitValue == "hunter" && kitBagNamed.PlayerName == "LyoneeL", "parse kit backpack hunter LyoneeL");
    Check(CommandParse.TryParse(new[] { "kit", "armor", "copper" }, out ParsedCommand kitArmorBare, out _) && kitArmorBare.PlayerName == null, "parse kit armor copper with no player");
    Check(CommandParse.TryParse(new[] { "kit", "backpack", "none" }, out ParsedCommand kitBagNone, out _) && kitBagNone.KitValue == "none", "parse kit backpack none");
    Check(!CommandParse.TryParse(new[] { "kit", "backpack", "mining" }, out _, out _), "parse kit backpack mining fails");
    Check(CommandParse.TryParse(new[] { "weather", "storm" }, out ParsedCommand weather, out _) && weather.SetOrPreset == "storm", "parse weather storm");
    Check(CommandParse.TryParse(new[] { "spawn", "wolf", "3", "near", "8" }, out ParsedCommand spawn, out _) && spawn.Count == 3 && spawn.Place == "near" && spawn.NearBlocks == 8, "parse spawn wolf 3 near 8");
    Check(CommandParse.TryParse(new[] { "heal" }, out ParsedCommand heal, out _) && heal.Amount == null, "parse heal");
    Check(CommandParse.TryParse(new[] { "heal", "8" }, out ParsedCommand heal8, out _) && heal8.Amount == 8, "parse heal 8");
    Check(CommandParse.TryParse(new[] { "food" }, out _, out _), "parse food");
    Check(CommandParse.TryParse(new[] { "food", "400" }, out ParsedCommand food400, out _) && food400.Amount == 400, "parse food 400");
    Check(CommandParse.TryParse(new[] { "satiety" }, out ParsedCommand satiety, out _) && satiety.Subcommand == "satiety" && satiety.Amount == null && satiety.PlayerName == null, "parse satiety");
    Check(CommandParse.TryParse(new[] { "satiety", "400" }, out ParsedCommand satiety400, out _) && satiety400.Amount == 400 && satiety400.PlayerName == null, "parse satiety 400");
    Check(CommandParse.TryParse(new[] { "nutrition" }, out ParsedCommand nutrition, out _) && nutrition.Nutrient == "all" && nutrition.Amount == null && nutrition.PlayerName == null, "parse nutrition");
    Check(CommandParse.TryParse(new[] { "nutrition", "all", "400" }, out ParsedCommand nutritionAll, out _) && nutritionAll.Nutrient == "all" && nutritionAll.Amount == 400 && nutritionAll.PlayerName == null, "parse nutrition all 400");
    Check(CommandParse.TryParse(new[] { "nutrition", "fruit", "200" }, out ParsedCommand nutritionFruit, out _) && nutritionFruit.Nutrient == "fruit" && nutritionFruit.Amount == 200 && nutritionFruit.PlayerName == null, "parse nutrition fruit 200");
    Check(CommandParse.TryParse(new[] { "nutrition", "protein", "200", "LyoneeL" }, out ParsedCommand nutritionNamed, out _) && nutritionNamed.PlayerName == "LyoneeL", "parse nutrition protein 200 LyoneeL");
    Check(CommandParse.IsNutrient("dairy") && !CommandParse.IsNutrient("hunger"), "nutrient names");
    Check(CommandParse.TryParse(new[] { "temp" }, out _, out _), "parse temp");
    Check(CommandParse.TryParse(new[] { "temp", "32" }, out ParsedCommand temp32, out _) && temp32.Amount == 32, "parse temp 32");
    Check(CommandParse.TryParse(new[] { "stability" }, out _, out _), "parse stability");
    Check(CommandParse.TryParse(new[] { "stability", "25" }, out ParsedCommand stab25, out _) && stab25.Amount == 25, "parse stability 25");
    Check(CommandParse.TryParse(new[] { "clear" }, out ParsedCommand clear, out _) && clear.Subcommand == "clear", "parse clear");
    Check(CommandParse.TryParse(new[] { "day" }, out ParsedCommand day, out _) && day.Subcommand == "day", "parse day");
    Check(!CommandParse.TryParse(new[] { "spawn", "wolf", "0" }, out _, out _), "parse spawn count 0 fails");
                Check(!CommandParse.TryParse(new[] { "nope" }, out _, out _), "unknown subcommand fails");
    Check(!AgentMessage.TryJoin(Array.Empty<string>(), out _, out string agentEmpty) && agentEmpty == AgentMessage.Usage, "agent empty fails");
    Check(AgentMessage.TryJoin(new[] { "set", "fruit", "to", "200" }, out string agentText, out _) && agentText == "set fruit to 200", "agent joins words");
    Check(AgentMessage.ConsoleLine("LyoneeL", "hello {world}") == "lydevkit: agent LyoneeL: hello world", "agent console line");
    Check(AgentMessage.ChatLine("LyoneeL", "hunger is 800") == "lydevkit: chat LyoneeL: hunger is 800", "agent chat line");
    Check(!ChangeNotice.ShouldBroadcast("status", "lydevkit: version 0.5.0"), "status is not broadcast");
    Check(CommandParse.Usage.Contains("/lydev "), "usage names /lydev");
    Check(AgentMessage.Usage == "lydevkit: usage: /lyagent <message>", "agent usage names /lyagent");
    Check(ChangeNotice.ShouldBroadcast("satiety", "lydevkit: satiety set to 800 on LyoneeL"), "satiety change is broadcast");
            }
            finally {
                try { Directory.Delete(temp, true); } catch { }
            }

            Console.WriteLine("checks " + checks + " failures " + failures);
            return failures == 0 ? 0 : 1;
        }
    }
}
