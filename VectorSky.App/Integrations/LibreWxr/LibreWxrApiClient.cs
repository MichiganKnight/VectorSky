using System.Net.Http.Headers;
using VectorSky.App.Common;
using VectorSky.App.Integrations.LibreWxr.DTOs;
using VectorSky.App.Models.RadarInfo;

namespace VectorSky.App.Integrations.LibreWxr
{
    public interface ILibreWxrApiClient
    {
        Task<ApiResult<RadarMetadataResponseDto>> GetMetadataAsync(string endpoint, CancellationToken cancellationToken = default);
        
        Task<ApiResult<RadarTile>> GetTileAsync(string endpoint, TimeSpan maximumCacheLifetime, CancellationToken cancellationToken = default);
    }
    
    public sealed class LibreWxrApiClient(HttpClient httpClient, ILogger<LibreWxrApiClient> logger) : ILibreWxrApiClient
    {
        public async Task<ApiResult<RadarMetadataResponseDto>> GetMetadataAsync(string endpoint, CancellationToken cancellationToken = default)
        {
            try
            {
                logger.LogInformation("GET LibreWXR Metadata: {Endpoint}", endpoint);

                using HttpResponseMessage response = await httpClient.GetAsync(endpoint, cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    return CreateFailure<RadarMetadataResponseDto>(response);
                }

                RadarMetadataResponseDto? dto = await response.Content.ReadFromJsonAsync<RadarMetadataResponseDto>(cancellationToken);

                if (dto is null)
                {
                    return ApiResult<RadarMetadataResponseDto>.Fail(new Error("DESERIALIZATION", "Unable to Deserialize Radar Metadata"));
                }

                return ApiResult<RadarMetadataResponseDto>.Ok(dto, (int)response.StatusCode);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.LogWarning(exception, "Unable to Retrieve LibreWXR Metadata");
                
                return ApiResult<RadarMetadataResponseDto>.Fail(new Error("EXCEPTION", exception.Message));
            }
        }

        public async Task<ApiResult<RadarTile>> GetTileAsync(string endpoint, TimeSpan maximumCacheLifetime, CancellationToken cancellationToken = default)
        {
            try
            {
                logger.LogDebug("GET LibreWXR Tile: {Endpoint}", endpoint);
                
                using HttpResponseMessage response = await httpClient.GetAsync(endpoint, cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    return CreateFailure<RadarTile>(response);
                }
                
                string? contentType = response.Content.Headers.ContentType?.MediaType;

                if (contentType != "image/png")
                {
                    return ApiResult<RadarTile>.Fail(new Error("INVALID_CONTENT", "Expected a PNG Radar Tile"));
                }
                
                byte[] bytes = await response.Content.ReadAsByteArrayAsync(cancellationToken);

                RadarTile tile = new()
                {
                    Bytes = bytes,

                    ExpiresUtc = GetExpiration(response, maximumCacheLifetime)
                };
                
                return ApiResult<RadarTile>.Ok(tile, (int)response.StatusCode);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.LogWarning(exception, "Unable to Retrieve LibreWXR Tile");
                
                return ApiResult<RadarTile>.Fail(new Error("EXCEPTION", exception.Message));
            }
        }

        private static ApiResult<T> CreateFailure<T>(HttpResponseMessage response)
        {
            TimeSpan? retryAfter = response.Headers.RetryAfter?.Delta;

            if (!retryAfter.HasValue && response.Headers.RetryAfter?.Date is DateTimeOffset date)
            {
                retryAfter = date - DateTimeOffset.UtcNow;
            }
            
            return ApiResult<T>.Fail(new Error("HTTP_ERROR", response.ReasonPhrase ?? "HTTP Request Failed"), (int)response.StatusCode, retryAfter);
        }

        private static DateTimeOffset GetExpiration(HttpResponseMessage response, TimeSpan maximumLifetime)
        {
            DateTimeOffset now = DateTimeOffset.UtcNow;

            CacheControlHeaderValue? cacheControl = response.Headers.CacheControl;

            if (cacheControl?.NoStore == true || cacheControl?.NoCache == true || cacheControl?.Private == true)
            {
                return now;
            }
            
            TimeSpan? providerLifetime = cacheControl?.SharedMaxAge ?? cacheControl?.MaxAge;
            
            TimeSpan lifetime = providerLifetime.HasValue ? providerLifetime.Value - (response.Headers.Age ?? TimeSpan.Zero) : maximumLifetime;

            if (response.Content.Headers.Expires is DateTimeOffset expires)
            {
                TimeSpan remaining = expires - now;

                if (remaining < lifetime)
                {
                    lifetime = remaining;
                }
            }

            if (lifetime > maximumLifetime)
            {
                lifetime = maximumLifetime;
            }

            return now.Add(lifetime > TimeSpan.Zero ? lifetime : TimeSpan.Zero);
        }
    }
}