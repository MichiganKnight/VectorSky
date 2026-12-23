namespace VectorSky.App.Config
{
    public sealed class CacheOptions
    {
        public const string SectionName = "Cache";

        public int ForecastMinutes { get; init; } = 20;

        public int GeocodingMinutes { get; init; } = 2880;
    }
}