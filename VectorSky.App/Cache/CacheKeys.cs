namespace VectorSky.App.Cache
{
    public sealed class CacheKeys
    {
        public static string LocationSearch(string query)
        {
            return $"location-search:{query.Trim().ToLowerInvariant()}";
        }
    }
}