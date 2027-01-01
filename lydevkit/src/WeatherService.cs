using System.Collections.Generic;
using Vintagestory.API.Server;
using Vintagestory.GameContent;

namespace lydevkit
{
    public static class WeatherService
    {
        public static string Apply(ICoreServerAPI api, string preset)
        {
            WeatherSystemServer weather = api.ModLoader.GetModSystem<WeatherSystemServer>(true);
            if (weather == null) return "lydevkit: weather system is missing";

            if (!Map(preset, out string eventCode, out string patternCode, out float precip)) {
                return "lydevkit: unknown weather preset " + preset;
            }

            weather.ReloadConfigs();
            if (weather.weatherSimByMapRegion == null || weather.weatherSimByMapRegion.Count == 0) {
                return "lydevkit: no weather region is loaded";
            }

            bool ok = true;
            foreach (KeyValuePair<long, WeatherSimulationRegion> entry in weather.weatherSimByMapRegion) {
                WeatherSimulationRegion region = entry.Value;
                ok &= region.SetWeatherEvent(eventCode, true);
                ok &= region.SetWeatherPattern(patternCode, true);
                if (region.CurWeatherEvent != null) {
                    region.CurWeatherEvent.AllowStop = true;
                    region.CurWeatherEvent.OnBeginUse();
                }
                region.TickEvery25ms(0.025f);
            }

            weather.OverridePrecipitation = precip;
            weather.broadCastConfigUpdate();
            if (!ok) return "lydevkit: weather preset failed";
            return null;
        }

        static bool Map(string preset, out string eventCode, out string patternCode, out float precip)
        {
            eventCode = null;
            patternCode = null;
            precip = 0;
            switch ((preset ?? "").ToLowerInvariant()) {
            case "clear":
                eventCode = "noevent";
                patternCode = "clearsky";
                precip = -1;
                return true;
            case "rain":
                eventCode = "noevent";
                patternCode = "overcast";
                precip = 1;
                return true;
            case "thunder":
                eventCode = "lightthunder";
                patternCode = "cumulonimbus";
                precip = 1;
                return true;
            case "storm":
                eventCode = "heavythunder";
                patternCode = "cumulonimbus";
                precip = 1;
                return true;
            default:
                return false;
            }
        }
    }
}
