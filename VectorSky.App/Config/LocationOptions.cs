namespace VectorSky.App.Config
{
    public sealed class LocationOptions
    {
        public const string SectionName = "Location";

        public string DefaultName { get; init; } = "Chicago";
        
        public string DefaultAdministrativeArea { get; init; } = "Illinois";

        public string DefaultCountry { get; init; } = "United States";
        public string DefaultCountryCode { get; init; } = "US";

        public double DefaultLatitude { get; init; } = 41.8781;
        public double DefaultLongitude { get; init; } = -87.6298;

        public string DefaultTimezone { get; init; } = "America/Chicago";
    }
}