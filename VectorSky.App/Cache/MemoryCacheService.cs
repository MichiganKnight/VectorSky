using Microsoft.Extensions.Caching.Memory;

namespace VectorSky.App.Cache
{
    public sealed class MemoryCacheService(IMemoryCache cache) : ICacheService
    {
        private readonly SemaphoreSlim[] _locks = Enumerable.Range(0, 64)
            .Select(_ => new SemaphoreSlim(1, 1))
            .ToArray();
        
        public Task<T?> GetAsync<T>(string key)
        {
            cache.TryGetValue(key, out T? value);
            
            return Task.FromResult(value);
        }

        public Task SetAsync<T>(string key, T value, TimeSpan expiration)
        {
            cache.Set(key, value, expiration);

            return Task.CompletedTask;
        }

        public Task RemoveAsync(string key)
        {
            cache.Remove(key);
            
            return Task.CompletedTask;
        }

        public async Task<T?> GetOrCreateAsync<T>(string key, TimeSpan expiration, Func<CancellationToken, Task<T?>> factory, CancellationToken cancellationToken = default) where T : class
        {
            T? cached = await GetAsync<T>(key);

            if (cached is not null)
            {
                return cached;
            }

            SemaphoreSlim semaphore = GetLock(key);

            await semaphore.WaitAsync(cancellationToken);

            try
            {
                cached = await GetAsync<T>(key);

                if (cached is not null)
                {
                    return cached;
                }

                T? result = await factory(cancellationToken);

                if (result is not null)
                {
                    await SetAsync(key, result, expiration);
                }

                return result;
            }
            finally
            {
                semaphore.Release();
            }
        }

        private SemaphoreSlim GetLock(string key)
        {
            int hash = StringComparer.Ordinal.GetHashCode(key);
            
            int index = (hash & int.MaxValue) % _locks.Length;
            
            return _locks[index];
        }
    }
}