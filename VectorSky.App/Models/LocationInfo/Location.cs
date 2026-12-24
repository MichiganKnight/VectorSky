namespace VectorSky.App.Models.LocationInfo
{
    public sealed class Location
    {
        public string Id { get; init; } = string.Empty;

        public string DisplayName { get; init; } = string.Empty;

        public string? AdministrativeArea { get; init; }

        public string? Country { get; init; }
        public string? CountryCode { get; init; }

        public double Latitude { get; init; }
        public double Longitude { get; init; }

        public string? Timezone { get; init; }
    }
}