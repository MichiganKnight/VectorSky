namespace VectorSky.App.Config
{
    public sealed class LibreWxrOptions
    {
        public const string SectionName = "LibreWxr";
        
        public string BaseUrl { get; init; } = string.Empty;

        public string MetadataEndpoint { get; init; } = "public/weather-maps.json";
        
        public double DefaultOpacity { get; init; } = 0.7;
        
        public int MaximumZoom { get; init; } = 12;
        
        public int ColorScheme { get; init; } = 7;
        
        public int TileCacheMegabytes { get; init; } = 64;
        
        public int TileCacheMinutes { get; init; } = 15;
        
        public int AnimationIntervalMilliseconds { get; init; } = 700;
    }
}