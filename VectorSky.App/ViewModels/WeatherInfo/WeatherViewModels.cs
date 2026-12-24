using VectorSky.App.Metadata;

namespace VectorSky.App.ViewModels.WeatherInfo
{
    public sealed class MeasurementViewModel
    {
        public string Imperial { get; init; } = "—";

        public string Metric { get; init; } = "—";
    }

    public sealed class WeatherDashboardViewModel
    {
        public CurrentWeatherViewModel? Current { get; init; }

        public IReadOnlyList<HourlyWeatherViewModel> Hourly { get; init; } = [];

        public IReadOnlyList<DailyWeatherViewModel> Daily { get; init; } = [];

        public string Timezone { get; init; } = string.Empty;

        public DateTimeOffset? FetchedUtc { get; init; }

        public bool IsStale { get; init; }

        public bool HasForecast => Current is not null;
    }

    public sealed class CurrentWeatherViewModel
    {
        public DateTime LocalTime { get; init; }

        public required WeatherConditionInfo Condition { get; init; }

        public MeasurementViewModel Temperature { get; init; } = new();

        public MeasurementViewModel ApparentTemperature { get; init; } = new();

        public MeasurementViewModel WindSpeed { get; init; } = new();

        public MeasurementViewModel Precipitation { get; init; } = new();

        public string Humidity { get; init; } = "—";

        public string WindDirection { get; init; } = "—";

        public string PrecipitationInterval { get; init; } = string.Empty;
    }

    public sealed class HourlyWeatherViewModel
    {
        public DateTime LocalTime { get; init; }

        public string TimeDisplay => LocalTime.ToString("h tt");

        public required WeatherConditionInfo Condition { get; init; }

        public MeasurementViewModel Temperature { get; init; } = new();

        public string PrecipitationProbability { get; init; } = "—";
    }

    public sealed class DailyWeatherViewModel
    {
        public DateOnly Date { get; init; }

        public string DayDisplay { get; init; } = string.Empty;

        public required WeatherConditionInfo Condition { get; init; }

        public MeasurementViewModel HighTemperature { get; init; } = new();

        public MeasurementViewModel LowTemperature { get; init; } = new();

        public string PrecipitationProbability { get; init; } = "—";
    }
}