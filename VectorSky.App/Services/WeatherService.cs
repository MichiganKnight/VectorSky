using Microsoft.Extensions.Options;
using VectorSky.App.Cache;
using VectorSky.App.Common;
using VectorSky.App.Config;
using VectorSky.App.Integrations.OpenMeteo;
using VectorSky.App.Integrations.OpenMeteo.DTOs;
using VectorSky.App.Integrations.OpenMeteo.Mappers;
using VectorSky.App.Models.WeatherInfo;

namespace VectorSky.App.Services
{
    public interface IWeatherService
    {
        Task<WeatherForecastResult?> GetForecastAsync(double latitude, double longitude, CancellationToken cancellationToken = default);
    }

    public sealed class WeatherService(IOpenMeteoApiClient apiClient, ICacheService cache, IOptions<CacheOptions> cacheOptions, IOptions<OpenMeteoOptions> openMeteoOptions, ILogger<WeatherService> logger) : IWeatherService
    {
        private readonly CacheOptions _cacheOptions = cacheOptions.Value;
        private readonly OpenMeteoOptions _openMeteoOptions = openMeteoOptions.Value;

        public async Task<WeatherForecastResult?> GetForecastAsync(double latitude, double longitude, CancellationToken cancellationToken = default)
        {
            if (!double.IsFinite(latitude) || !double.IsFinite(longitude) || latitude < -90 || latitude > 90 || longitude < -180 || longitude > 180)
            {
                return null;
            }

            latitude = NormalizeCoordinate(latitude);
            longitude = NormalizeCoordinate(longitude);

            string cacheKey = CacheKeys.Forecast(latitude, longitude);

            string staleKey = CacheKeys.StaleForecast(latitude, longitude);

            WeatherForecast? forecast = await cache.GetOrCreateAsync<WeatherForecast>(cacheKey, TimeSpan.FromMinutes(_cacheOptions.ForecastMinutes), token => FetchForecastAsync(latitude, longitude, staleKey, token), cancellationToken);

            if (forecast is not null)
            {
                return new WeatherForecastResult
                {
                    Forecast = forecast
                };
            }

            WeatherForecast? stale = await cache.GetAsync<WeatherForecast>(staleKey);

            if (stale is null)
            {
                return null;
            }

            return new WeatherForecastResult
            {
                Forecast = stale,

                IsStale = true
            };
        }

        private async Task<WeatherForecast?> FetchForecastAsync(double latitude, double longitude, string staleKey, CancellationToken cancellationToken)
        {
            string? cooldown = await cache.GetAsync<string>(CacheKeys.ForecastCooldown);

            if (cooldown is not null)
            {
                logger.LogWarning("Open-Meteo Forecast Requests Are Cooling Down");

                return null;
            }

            logger.LogInformation("Fetching Weather Forecast for {Latitude}, {Longitude}", latitude, longitude);

            string endpoint = OpenMeteoEndpoints.Forecast(latitude, longitude, _openMeteoOptions.ForecastDays);

            ApiResult<ForecastResponseDto> result = await apiClient.GetAsync<ForecastResponseDto>(endpoint, cancellationToken);

            if (!result.Success || result.Value is null)
            {
                logger.LogWarning("Unable to Fetch Weather Forecast: {Message}", result.Error?.Message);

                await ApplyCooldownAsync(result.RetryAfter);

                return null;
            }

            WeatherForecast? forecast = ForecastMapper.Map(result.Value);

            if (forecast is null)
            {
                logger.LogWarning("Unable to Map Weather Forecast");

                await ApplyCooldownAsync(null);

                return null;
            }

            await cache.SetAsync(staleKey, forecast, TimeSpan.FromMinutes(_cacheOptions.ForecastStaleMinutes));

            return forecast;
        }

        private async Task ApplyCooldownAsync(TimeSpan? retryAfter)
        {
            TimeSpan minimum = TimeSpan.FromSeconds(_cacheOptions.ForecastFailureSeconds);

            TimeSpan duration = retryAfter.HasValue && retryAfter.Value > minimum ? retryAfter.Value : minimum;

            await cache.SetAsync(CacheKeys.ForecastCooldown, "cooldown", duration);
        }

        private static double NormalizeCoordinate(double value)
        {
            double rounded = Math.Round(value, 3, MidpointRounding.AwayFromZero);

            return rounded == 0 ? 0 : rounded;
        }
    }
}