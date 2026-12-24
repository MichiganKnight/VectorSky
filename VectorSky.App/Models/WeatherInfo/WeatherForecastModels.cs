namespace VectorSky.App.Models.WeatherInfo
{
    public sealed class WeatherForecast
    {
        public double Latitude { get; init; }
        public double Longitude { get; init; }

        public string Timezone { get; init; } = string.Empty;

        public int UtcOffsetSeconds { get; init; }

        public DateTimeOffset FetchedUtc { get; init; }

        public required CurrentWeather Current { get; init; }

        public IReadOnlyList<HourlyWeather> Hourly { get; init; } = [];

        public IReadOnlyList<DailyWeather> Daily { get; init; } = [];
    }

    public sealed class CurrentWeather
    {
        public DateTime LocalTime { get; init; }

        public int? IntervalSeconds { get; init; }

        public double? TemperatureCelsius { get; init; }

        public double? ApparentTemperatureCelsius { get; init; }

        public double? Humidity { get; init; }

        public int? WeatherCode { get; init; }

        public double? WindSpeedKmh { get; init; }

        public double? WindDirectionDegrees { get; init; }

        public double? PrecipitationMm { get; init; }

        public bool? IsDay { get; init; }
    }

    public sealed class HourlyWeather
    {
        public DateTime LocalTime { get; init; }

        public double? TemperatureCelsius { get; init; }

        public int? WeatherCode { get; init; }

        public double? PrecipitationProbability { get; init; }

        public bool? IsDay { get; init; }
    }

    public sealed class DailyWeather
    {
        public DateOnly Date { get; init; }

        public double? MaximumTemperatureCelsius { get; init; }

        public double? MinimumTemperatureCelsius { get; init; }

        public int? WeatherCode { get; init; }

        public double? PrecipitationProbability { get; init; }
    }

    public sealed class WeatherForecastResult
    {
        public required WeatherForecast Forecast { get; init; }

        public bool IsStale { get; init; }
    }
}