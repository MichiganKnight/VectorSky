using Microsoft.Extensions.Options;
using VectorSky.App.Cache;
using VectorSky.App.Common;
using VectorSky.App.Config;
using VectorSky.App.Integrations.LibreWxr;
using VectorSky.App.Integrations.LibreWxr.DTOs;
using VectorSky.App.Integrations.LibreWxr.Mappers;
using VectorSky.App.Models.RadarInfo;

namespace VectorSky.App.Services
{
    public interface IRadarService
    {
        Task<RadarCatalogResult?> GetCatalogAsync(CancellationToken cancellationToken = default);
    }
    
    public sealed class RadarService(ILibreWxrApiClient apiClient, ICacheService cache, IOptions<CacheOptions> cacheOptions, IOptions<LibreWxrOptions> radarOptions, ILogger<RadarService> logger) : IRadarService
    {
        private readonly CacheOptions _cacheOptions = cacheOptions.Value;
        private readonly LibreWxrOptions _radarOptions = radarOptions.Value;
        
        public async Task<RadarCatalogResult?> GetCatalogAsync(CancellationToken cancellationToken = default)
        {
            RadarCatalog? catalog = await cache.GetOrCreateAsync<RadarCatalog>(CacheKeys.RadarCatalog, TimeSpan.FromMinutes(_cacheOptions.RadarMetadataMinutes), FetchCatalogAsync, cancellationToken);

            if (catalog is not null)
            {
                return new RadarCatalogResult
                {
                    Catalog = catalog
                };
            }
            
            RadarCatalog? stale = await cache.GetAsync<RadarCatalog>(CacheKeys.RadarCatalogStale);

            return stale is null
                ? null
                : new RadarCatalogResult
                {
                    Catalog = stale,
                    IsStale = true
                };
        }

        private async Task<RadarCatalog?> FetchCatalogAsync(CancellationToken cancellationToken)
        {
            string? cooldown = await cache.GetAsync<string>(CacheKeys.RadarMetadataCooldown);

            if (cooldown is not null)
            {
                return null;
            }
            
            ApiResult<RadarMetadataResponseDto> result = await apiClient.GetMetadataAsync(_radarOptions.MetadataEndpoint, cancellationToken);
            
            RadarCatalog? catalog = result.Success && result.Value is not null ? RadarMapper.Map(result.Value) : null;

            if (catalog is null)
            {
                logger.LogWarning("Unable to Retrieve Radar Catalog: {Message}", result.Error?.Message);

                TimeSpan minimum = TimeSpan.FromMinutes(1);

                TimeSpan cooldownDuration = result.RetryAfter.HasValue && result.RetryAfter.Value > minimum ? result.RetryAfter.Value : minimum;

                await cache.SetAsync(CacheKeys.RadarMetadataCooldown, "cooldown", cooldownDuration);
                
                return null;
            }
            
            await cache.SetAsync(CacheKeys.RadarCatalogStale, catalog, TimeSpan.FromMinutes(_cacheOptions.RadarMetadataStaleMinutes));
            
            return catalog;
        }
    }
}