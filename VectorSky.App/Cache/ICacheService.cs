namespace VectorSky.App.Cache
{
    public interface ICacheService
    {
        Task<T?> GetAsync<T>(string key);

        Task SetAsync<T>(string key, T value, TimeSpan expiration);
        
        Task RemoveAsync(string key);
        
        Task<T?> GetOrCreateAsync<T>(string key, TimeSpan expiration, Func<CancellationToken, Task<T?>> factory, CancellationToken cancellationToken = default) where T : class;
    }
}