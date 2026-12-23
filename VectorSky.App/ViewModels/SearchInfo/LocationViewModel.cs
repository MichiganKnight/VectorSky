namespace VectorSky.App.ViewModels.SearchInfo
{
    public sealed class LocationViewModel
    {
        public string Id { get; init; } = string.Empty;

        public string DisplayName { get; init; } = string.Empty;

        public string? AdministrativeArea { get; init; }

        public string? Country { get; init; }
        public string? CountryCode { get; init; }

        public double Latitude { get; init; }
        public double Longitude { get; init; }

        public string? Timezone { get; init; }

        public string Subtitle => string.Join(", ", new[]
        {
            AdministrativeArea, Country
        }.Where(value => !string.IsNullOrWhiteSpace(value)));
    }
}