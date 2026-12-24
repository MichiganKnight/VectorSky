using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using VectorSky.App.Config;
using VectorSky.App.Models.RadarInfo;

namespace VectorSky.App.Cache
{
    public sealed class RadarTileCache : IDisposable
    {
        private readonly MemoryCache _cache;
        
        private readonly SemaphoreSlim[] _locks = Enumerable.Range(0, 64)
            .Select(_ => new SemaphoreSlim(1, 1))
            .ToArray();

        public RadarTileCache(IOptions<LibreWxrOptions> options)
        {
            long maximumBytes = Math.Clamp(options.Value.TileCacheMegabytes, 8, 512) * 1024L * 1024L;
            
            _cache = new MemoryCache(new MemoryCacheOptions
            {
                SizeLimit = maximumBytes
            });
        }

        public async Task<RadarTile?> GetOrCreateAsync(string key, Func<CancellationToken, Task<RadarTile?>> factory, CancellationToken cancellationToken = default)
        {
            if (_cache.TryGetValue(key, out RadarTile? cached))
            {
                return cached;
            }

            int hash = StringComparer.Ordinal.GetHashCode(key);
            
            SemaphoreSlim semaphore = _locks[(hash & int.MaxValue) % _locks.Length];
            
            await semaphore.WaitAsync(cancellationToken);

            try
            {
                if (_cache.TryGetValue(key, out cached))
                {
                    return cached;
                }

                RadarTile? tile = await factory(cancellationToken);

                if (tile is not null && tile.ExpiresUtc > DateTimeOffset.UtcNow)
                {
                    _cache.Set(key, tile, new MemoryCacheEntryOptions
                    {
                        Size = Math.Max(1024, tile.Bytes.LongLength),

                        AbsoluteExpiration = tile.ExpiresUtc
                    });
                }

                return tile;
            }
            finally
            {
                semaphore.Release();
            }
        }
        
        public void Dispose()
        {
            _cache.Dispose();

            foreach (SemaphoreSlim semaphore in _locks)
            {
                semaphore.Dispose();
            }
        }
    }
}