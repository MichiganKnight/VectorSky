using System.Globalization;

namespace VectorSky.App.Cache
{
    public sealed class CacheKeys
    {
        public const string ForecastCooldown = "open-meteo:forecast:cooldown";
        
        public const string RadarCatalog = "librewxr:catalog";

        public const string RadarCatalogStale = "librewxr:catalog:stale";

        public const string RadarMetadataCooldown = "librewxr:metadata:cooldown";

        public const string RadarTileCooldown = "librewxr:tiles:cooldown";

        public static string LocationSearch(string query)
        {
            return $"location-search:{query.Trim().ToLowerInvariant()}";
        }

        public static string Forecast(double latitude, double longitude)
        {
            string lat = latitude.ToString("F3", CultureInfo.InvariantCulture);

            string lon = longitude.ToString("F3", CultureInfo.InvariantCulture);

            return $"weather:forecast:{lat}:{lon}";
        }

        public static string StaleForecast(double latitude, double longitude)
        {
            return $"{Forecast(latitude, longitude)}:stale";
        }
    }
}