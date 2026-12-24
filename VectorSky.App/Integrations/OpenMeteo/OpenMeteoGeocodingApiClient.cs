using VectorSky.App.Common;

namespace VectorSky.App.Integrations.OpenMeteo
{
    public interface IOpenMeteoGeocodingApiClient
    {
        Task<ApiResult<T>> GetAsync<T>(string endpoint, CancellationToken cancellationToken = default);
    }
    
    public sealed class OpenMeteoGeocodingApiClient(HttpClient httpClient, ILogger<IOpenMeteoGeocodingApiClient> logger) : OpenMeteoApiClientBase(httpClient, logger, "Geocoding"), IOpenMeteoGeocodingApiClient
    {
    }
}