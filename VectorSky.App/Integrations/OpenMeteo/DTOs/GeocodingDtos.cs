using System.Text.Json.Serialization;

namespace VectorSky.App.Integrations.OpenMeteo.DTOs
{
    public sealed class GeocodingResponseDto
    {
        public IReadOnlyList<GeocodingLocationDto>? Results { get; init; }
        
        [JsonPropertyName("generationtime_ms")]
        public double? GenerationTimeMilliseconds { get; init; }
    }

    public sealed class GeocodingLocationDto
    {
        public long? Id { get; init; }
        
        public string? Name { get; init; }
        
        public double? Latitude { get; init; }
        public double? Longitude { get; init; }
        
        public string? Country { get; init; }
        
        [JsonPropertyName("country_code")]
        public string? CountryCode { get; init; }
        
        [JsonPropertyName("admin1")]
        public string? AdministrativeArea { get; init; }
        
        public string? Timezone { get; init; }
    }
}