using VectorSky.App.Enums;
using VectorSky.App.Metadata;
using VectorSky.App.Models.WeatherInfo;
using VectorSky.App.Utilities;
using VectorSky.App.ViewModels.WeatherInfo;

namespace VectorSky.App.Mapping
{
    public interface IDashboardViewModelMapper
    {
        WeatherDashboardViewModel Map(WeatherForecastResult? result);
    }

    public sealed class DashboardViewModelMapper : IDashboardViewModelMapper
    {
        public WeatherDashboardViewModel Map(WeatherForecastResult? result)
        {
            if (result is null)
            {
                return new WeatherDashboardViewModel();
            }

            WeatherForecast forecast = result.Forecast;

            DateTime localNow = DateTime.SpecifyKind(DateTime.UtcNow.AddSeconds(forecast.UtcOffsetSeconds), DateTimeKind.Unspecified);

            DateOnly today = DateOnly.FromDateTime(localNow);

            return new WeatherDashboardViewModel
            {
                Timezone = forecast.Timezone,

                FetchedUtc = forecast.FetchedUtc,

                IsStale = result.IsStale,

                Current = MapCurrent(forecast.Current),

                Hourly = forecast.Hourly
                    .Where(hour => hour.LocalTime >= localNow)
                    .OrderBy(hour => hour.LocalTime)
                    .Take(24)
                    .Select(MapHourly)
                    .ToList(),

                Daily = forecast.Daily
                    .Where(day => day.Date >= today)
                    .Take(7)
                    .Select(day => MapDaily(day, today))
                    .ToList()
            };
        }

        private static CurrentWeatherViewModel MapCurrent(CurrentWeather weather)
        {
            return new CurrentWeatherViewModel
            {
                LocalTime = weather.LocalTime,

                Condition = WeatherConditionConfiguration.Get(weather.WeatherCode, weather.IsDay),

                Temperature = CreateTemperature(weather.TemperatureCelsius),

                ApparentTemperature = CreateTemperature(weather.ApparentTemperatureCelsius),

                Humidity = WeatherUnitFormatter.Percentage(weather.Humidity),

                WindSpeed = new MeasurementViewModel
                {
                    Imperial = WeatherUnitFormatter.WindSpeed(weather.WindSpeedKmh, UnitSystem.Imperial),

                    Metric = WeatherUnitFormatter.WindSpeed(weather.WindSpeedKmh, UnitSystem.Metric)
                },

                WindDirection = WeatherUnitFormatter.WindDirection(weather.WindDirectionDegrees),

                Precipitation = new MeasurementViewModel
                {
                    Imperial = WeatherUnitFormatter.Precipitation(weather.PrecipitationMm, UnitSystem.Imperial),

                    Metric = WeatherUnitFormatter.Precipitation(weather.PrecipitationMm, UnitSystem.Metric)
                },

                PrecipitationInterval = weather.IntervalSeconds is > 0 ? $"Previous {weather.IntervalSeconds.Value / 60:0.#} min" : string.Empty
            };
        }

        private static HourlyWeatherViewModel MapHourly(HourlyWeather weather)
        {
            return new HourlyWeatherViewModel
            {
                LocalTime = weather.LocalTime,

                Condition = WeatherConditionConfiguration.Get(weather.WeatherCode, weather.IsDay),

                Temperature = CreateTemperature(weather.TemperatureCelsius),

                PrecipitationProbability = WeatherUnitFormatter.Percentage(weather.PrecipitationProbability)
            };
        }

        private static DailyWeatherViewModel MapDaily(DailyWeather weather, DateOnly today)
        {
            return new DailyWeatherViewModel
            {
                Date = weather.Date,

                DayDisplay = weather.Date == today ? "Today" : weather.Date.ToString("dddd"),

                Condition = WeatherConditionConfiguration.Get(weather.WeatherCode),

                HighTemperature = CreateTemperature(weather.MaximumTemperatureCelsius),

                LowTemperature = CreateTemperature(weather.MinimumTemperatureCelsius),

                PrecipitationProbability = WeatherUnitFormatter.Percentage(weather.PrecipitationProbability)
            };
        }

        private static MeasurementViewModel CreateTemperature(double? celsius)
        {
            return new MeasurementViewModel
            {
                Imperial = WeatherUnitFormatter.Temperature(celsius, UnitSystem.Imperial),

                Metric = WeatherUnitFormatter.Temperature(celsius, UnitSystem.Metric)
            };
        }
    }
}