using System.Text.Json;
using VectorSky.App.Common;

namespace VectorSky.App.Integrations.OpenMeteo
{
    public interface IOpenMeteoGeocodingApiClient
    {
        Task<ApiResult<T>> GetAsync<T>(string endpoint, CancellationToken cancellationToken = default);
    }
    
    public sealed class OpenMeteoGeocodingApiClient(HttpClient httpClient, ILogger<IOpenMeteoGeocodingApiClient> logger) : IOpenMeteoGeocodingApiClient
    {
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        public async Task<ApiResult<T>> GetAsync<T>(string endpoint, CancellationToken cancellationToken = default)
        {
            try
            {
                logger.LogInformation("GET Open-Mateo Geocoding: {Endpoint}", endpoint);

                using HttpResponseMessage response = await httpClient.GetAsync(endpoint, cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    return ApiResult<T>.Fail(new Error("HTTP_ERROR", response.ReasonPhrase ?? "HTTP Request Failed"), (int)response.StatusCode);
                }

                await using Stream stream = await response.Content.ReadAsStreamAsync(cancellationToken);

                T? dto = await JsonSerializer.DeserializeAsync<T>(stream, JsonOptions, cancellationToken);

                if (dto is null)
                {
                    return ApiResult<T>.Fail(new Error("DESERIALIZATION", "Unable to Deserialize Open-Mateo Response"));
                }

                return ApiResult<T>.Ok(dto, (int)response.StatusCode);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (OperationCanceledException)
            {
                return ApiResult<T>.Fail(new Error("TIMEOUT", "The Request Timed Out"));
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Unexpected Open-Mateo Geocoding Error");
                
                return ApiResult<T>.Fail(new Error("EXCEPTION", exception.Message));
            }
        }
    }
}