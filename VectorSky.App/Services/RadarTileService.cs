using Microsoft.Extensions.Options;
using VectorSky.App.Cache;
using VectorSky.App.Common;
using VectorSky.App.Config;
using VectorSky.App.Integrations.LibreWxr;
using VectorSky.App.Models.RadarInfo;

namespace VectorSky.App.Services
{
    public interface IRadarTileService
    {
        Task<RadarTile?> GetTileAsync(RadarFrame frame, long generation, int zoom, int x, int y, CancellationToken cancellationToken = default);
    }
    
    public sealed class RadarTileService(ILibreWxrApiClient apiClient, RadarTileCache tileCache, ICacheService cache, IOptions<LibreWxrOptions> options) : IRadarTileService
    {
        private readonly LibreWxrOptions _options = options.Value;
        
        public Task<RadarTile?> GetTileAsync(RadarFrame frame, long generation, int zoom, int x, int y, CancellationToken cancellationToken = default)
        {
            string revision = frame.IsNowcast ? $"nowcast:{generation}" : "observed";

            string cacheKey = $"radar:tile:{revision}:{frame.Timestamp}:{zoom}:{x}:{y}:{_options.ColorScheme}";
            
            return tileCache.GetOrCreateAsync(cacheKey, token => FetchTileAsync(frame, zoom, x, y, token), cancellationToken);
        }

        private async Task<RadarTile?> FetchTileAsync(RadarFrame frame, int zoom, int x, int y, CancellationToken cancellationToken)
        {
            string? cooldown = await cache.GetAsync<string>(CacheKeys.RadarTileCooldown);

            if (cooldown is not null)
            {
                return null;
            }
            
            string endpoint = LibreWxrEndpoints.RadarTile(frame.Timestamp, zoom, x, y, _options.ColorScheme);

            TimeSpan lifetime = TimeSpan.FromMinutes(frame.IsNowcast ? Math.Min(_options.TileCacheMinutes, 3) : _options.TileCacheMinutes);
            
            ApiResult<RadarTile> result = await apiClient.GetTileAsync(endpoint, lifetime, cancellationToken);

            if (result.Success)
            {
                return result.Value;
            }

            if (result.StatusCode == 429)
            {
                TimeSpan minimum = TimeSpan.FromMinutes(1);

                TimeSpan cooldownDuration = result.RetryAfter.HasValue && result.RetryAfter.Value > minimum ? result.RetryAfter.Value : minimum;

                await cache.SetAsync(CacheKeys.RadarTileCooldown, "cooldown", cooldownDuration);
            }
            
            return null;
        }
    }
}