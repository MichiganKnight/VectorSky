using System.Text.Json;
using VectorSky.App.Common;

namespace VectorSky.App.Integrations.OpenMeteo
{
    public abstract class OpenMeteoApiClientBase(HttpClient httpClient, ILogger logger, string resourceName)
    {
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        public async Task<ApiResult<T>> GetAsync<T>(string endpoint, CancellationToken cancellationToken = default)
        {
            try
            {
                logger.LogInformation("GET Open-Meteo {Resource}: {Endpoint}", resourceName, endpoint);

                using HttpResponseMessage response = await httpClient.GetAsync(endpoint, cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    return ApiResult<T>.Fail(new Error("HTTP_ERROR", response.ReasonPhrase ?? "HTTP Request Failed"), (int)response.StatusCode, GetRetryAfter(response));
                }

                await using Stream stream = await response.Content.ReadAsStreamAsync(cancellationToken);

                T? dto = await JsonSerializer.DeserializeAsync<T>(stream, JsonOptions, cancellationToken);

                if (dto is null)
                {
                    return ApiResult<T>.Fail(new Error("DESERIALIZATION", "Unable to Deserialize Open-Meteo Response"));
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
                logger.LogError(exception, "Unexpected Open-Meteo {Resource} Error", resourceName);
                
                return ApiResult<T>.Fail(new Error("EXCEPTION", exception.Message));
            }
        }

        private static TimeSpan? GetRetryAfter(HttpResponseMessage response)
        {
            if (response.Headers.RetryAfter?.Delta is TimeSpan delta)
            {
                return delta > TimeSpan.Zero ? delta : null;
            }

            if (response.Headers.RetryAfter?.Date is DateTimeOffset date)
            {
                TimeSpan duration = date - DateTimeOffset.UtcNow;
                
                return duration > TimeSpan.Zero ? duration : null;
            }
            
            return null;
        }
    }
}