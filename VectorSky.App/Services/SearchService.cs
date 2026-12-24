using Microsoft.Extensions.Options;
using VectorSky.App.Cache;
using VectorSky.App.Common;
using VectorSky.App.Config;
using VectorSky.App.Integrations.OpenMeteo;
using VectorSky.App.Integrations.OpenMeteo.DTOs;
using VectorSky.App.Integrations.OpenMeteo.Mappers;
using VectorSky.App.Models;
using VectorSky.App.Models.LocationInfo;

namespace VectorSky.App.Services
{
    public interface ISearchService
    {
        Task<IReadOnlyList<Location>> SearchAsync(string query, CancellationToken cancellationToken = default);
    }
    
    public sealed class SearchService(IOpenMeteoGeocodingApiClient apiClient, ICacheService cache, IOptions<CacheOptions> cacheOptions, IOptions<OpenMeteoOptions> openMeteoOptions, ILogger<SearchService> logger) : ISearchService
    {
        private readonly CacheOptions _cacheOptions = cacheOptions.Value;
        private readonly OpenMeteoOptions _openMeteoOptions = openMeteoOptions.Value;

        public Task<IReadOnlyList<Location>> SearchAsync(string query, CancellationToken cancellationToken = default)
        {
            string normalizedQuery = query.Trim();

            if (normalizedQuery.Length < 2 || normalizedQuery.Length > 100)
            {
                return Task.FromResult<IReadOnlyList<Location>?>([]);
            }
            
            string cacheKey = CacheKeys.LocationSearch(normalizedQuery);
            
            return cache.GetOrCreateAsync<IReadOnlyList<Location>>(cacheKey, TimeSpan.FromMinutes(_cacheOptions.GeocodingMinutes), token => FetchLocationsAsync(normalizedQuery, token), cancellationToken);
        }

        private async Task<IReadOnlyList<Location>?> FetchLocationsAsync(string query, CancellationToken cancellationToken)
        {
            logger.LogInformation("Searching Open-Mateo for {Query}", query);

            string endpoint = OpenMeteoEndpoints.Search(query, _openMeteoOptions.SearchResultLimit);

            ApiResult<GeocodingResponseDto> result = await apiClient.GetAsync<GeocodingResponseDto>(endpoint, cancellationToken);

            if (!result.Success || result.Value is null)
            {
                logger.LogWarning("Unable to Search Open-Meteo for {Query}: {Message}", query, result.Error?.Message);
                
                return null;
            }

            return GeocodingMapper.Map(result.Value);
        }
    }
}