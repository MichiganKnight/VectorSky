using System.Globalization;
using VectorSky.App.Integrations.OpenMeteo.DTOs;
using VectorSky.App.Models.WeatherInfo;

namespace VectorSky.App.Integrations.OpenMeteo.Mappers
{
    public static class ForecastMapper
    {
        private static readonly string[] TimeFormats =
        [
            "yyyy-MM-dd'T'HH:mm",
            "yyyy-MM-dd'T'HH:mm:ss"
        ];

        public static WeatherForecast? Map(ForecastResponseDto response)
        {
            CurrentWeather? current = MapCurrent(response.Current);

            if (current is null)
            {
                return null;
            }

            return new WeatherForecast
            {
                Latitude = response.Latitude,
                Longitude = response.Longitude,

                Timezone = response.Timezone ?? string.Empty,

                UtcOffsetSeconds = response.UtcOffsetSeconds,

                FetchedUtc = DateTimeOffset.UtcNow,

                Current = current,

                Hourly = MapHourly(response.Hourly),

                Daily = MapDaily(response.Daily)
            };
        }

        private static CurrentWeather? MapCurrent(
            CurrentWeatherDto? dto)
        {
            if (dto is null || !TryParseTime(dto.Time, out DateTime time))
            {
                return null;
            }

            return new CurrentWeather
            {
                LocalTime = time,

                IntervalSeconds = dto.Interval,

                TemperatureCelsius = dto.Temperature,

                ApparentTemperatureCelsius = dto.ApparentTemperature,

                Humidity = dto.Humidity,

                WeatherCode = dto.WeatherCode,

                WindSpeedKmh = dto.WindSpeed,

                WindDirectionDegrees = dto.WindDirection,

                PrecipitationMm = dto.Precipitation,

                IsDay = MapIsDay(dto.IsDay)
            };
        }

        private static IReadOnlyList<HourlyWeather> MapHourly(HourlyWeatherDto? dto)
        {
            List<HourlyWeather> results = [];

            if (dto?.Time is null)
            {
                return results;
            }

            for (int i = 0; i < dto.Time.Count; i++)
            {
                if (!TryParseTime(dto.Time[i], out DateTime time))
                {
                    continue;
                }

                results.Add(new HourlyWeather
                {
                    LocalTime = time,

                    TemperatureCelsius = GetValue(dto.Temperature, i),

                    WeatherCode = GetValue(dto.WeatherCode, i),

                    PrecipitationProbability = GetValue(dto.PrecipitationProbability, i),

                    IsDay = MapIsDay(GetValue(dto.IsDay, i))
                });
            }

            return results;
        }

        private static IReadOnlyList<DailyWeather> MapDaily(DailyWeatherDto? dto)
        {
            List<DailyWeather> results = [];

            if (dto?.Time is null)
            {
                return results;
            }

            for (int i = 0; i < dto.Time.Count; i++)
            {
                if (!DateOnly.TryParseExact(dto.Time[i], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly date))
                {
                    continue;
                }

                results.Add(new DailyWeather
                {
                    Date = date,

                    MaximumTemperatureCelsius = GetValue(dto.MaximumTemperature, i),

                    MinimumTemperatureCelsius = GetValue(dto.MinimumTemperature, i),

                    WeatherCode = GetValue(dto.WeatherCode, i),

                    PrecipitationProbability = GetValue(dto.PrecipitationProbability, i)
                });
            }

            return results;
        }

        private static bool TryParseTime(string? value, out DateTime time)
        {
            return DateTime.TryParseExact(value, TimeFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out time);
        }

        private static bool? MapIsDay(int? value)
        {
            return value switch
            {
                0 => false,
                1 => true,
                _ => null
            };
        }

        private static T? GetValue<T>(IReadOnlyList<T>? values, int index)
        {
            return values is not null && index < values.Count ? values[index] : default;
        }
    }
}