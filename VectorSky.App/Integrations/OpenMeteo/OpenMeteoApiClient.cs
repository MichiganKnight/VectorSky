using VectorSky.App.Common;

namespace VectorSky.App.Integrations.OpenMeteo
{
    public interface IOpenMeteoApiClient
    {
        Task<ApiResult<T>> GetAsync<T>(string endpoint, CancellationToken cancellationToken = default);
    }
    
    public class OpenMeteoApiClient(HttpClient httpClient, ILogger<OpenMeteoApiClient> logger) : OpenMeteoApiClientBase(httpClient, logger, "Forecast"), IOpenMeteoApiClient
    {
    }
}