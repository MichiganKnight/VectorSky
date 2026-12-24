using System.Text.Json.Serialization;

namespace VectorSky.App.Integrations.OpenMeteo.DTOs
{
    public sealed class ForecastResponseDto
    {
        public double Latitude { get; init; }
        public double Longitude { get; init; }

        public string? Timezone { get; init; }

        [JsonPropertyName("utc_offset_seconds")]
        public int UtcOffsetSeconds { get; init; }

        public CurrentWeatherDto? Current { get; init; }

        public HourlyWeatherDto? Hourly { get; init; }

        public DailyWeatherDto? Daily { get; init; }
    }

    public sealed class CurrentWeatherDto
    {
        public string? Time { get; init; }

        public int? Interval { get; init; }

        [JsonPropertyName("temperature_2m")]
        public double? Temperature { get; init; }

        [JsonPropertyName("apparent_temperature")]
        public double? ApparentTemperature { get; init; }

        [JsonPropertyName("relative_humidity_2m")]
        public double? Humidity { get; init; }

        [JsonPropertyName("weather_code")]
        public int? WeatherCode { get; init; }

        [JsonPropertyName("wind_speed_10m")]
        public double? WindSpeed { get; init; }

        [JsonPropertyName("wind_direction_10m")]
        public double? WindDirection { get; init; }

        public double? Precipitation { get; init; }

        [JsonPropertyName("is_day")]
        public int? IsDay { get; init; }
    }

    public sealed class HourlyWeatherDto
    {
        public IReadOnlyList<string>? Time { get; init; }

        [JsonPropertyName("temperature_2m")]
        public IReadOnlyList<double?>? Temperature { get; init; }

        [JsonPropertyName("weather_code")]
        public IReadOnlyList<int?>? WeatherCode { get; init; }

        [JsonPropertyName("precipitation_probability")]
        public IReadOnlyList<double?>? PrecipitationProbability { get; init; }

        [JsonPropertyName("is_day")]
        public IReadOnlyList<int?>? IsDay { get; init; }
    }

    public sealed class DailyWeatherDto
    {
        public IReadOnlyList<string>? Time { get; init; }

        [JsonPropertyName("temperature_2m_max")]
        public IReadOnlyList<double?>? MaximumTemperature { get; init; }

        [JsonPropertyName("temperature_2m_min")]
        public IReadOnlyList<double?>? MinimumTemperature { get; init; }

        [JsonPropertyName("weather_code")]
        public IReadOnlyList<int?>? WeatherCode { get; init; }

        [JsonPropertyName("precipitation_probability_max")]
        public IReadOnlyList<double?>? PrecipitationProbability { get; init; }
    }
}