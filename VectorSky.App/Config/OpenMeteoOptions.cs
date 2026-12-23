namespace VectorSky.App.Config
{
    public sealed class OpenMeteoOptions
    {
        public const string SectionName = "OpenMeteo";
        
        public string ForecastBaseUrl { get; init; } = string.Empty;
        public string GeocodingBaseUrl { get; init; } = string.Empty;

        public int ForecastDays { get; init; } = 7;
        
        public int SearchResultLimit { get; init; } = 10;
    }
}