namespace VectorSky.App.Config
{
    public sealed class CacheOptions
    {
        public const string SectionName = "Cache";

        public int ForecastMinutes { get; init; } = 20;

        public int ForecastStaleMinutes { get; init; } = 360;

        public int ForecastFailureSeconds { get; init; } = 60;

        public int GeocodingMinutes { get; init; } = 2880;
        
        public int RadarMetadataMinutes { get; init; } = 3;

        public int RadarMetadataStaleMinutes { get; init; } = 15;
    }
}