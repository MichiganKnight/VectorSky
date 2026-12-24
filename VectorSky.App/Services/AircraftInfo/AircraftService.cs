using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using VectorSky.App.Models.AircraftInfo;

namespace VectorSky.App.Services.AircraftInfo
{
    public sealed class AircraftService(IHttpClientFactory httpClientFactory, IMemoryCache cache, IOptions<AdsbOptions> options, ILogger<AircraftService> logger, IWebHostEnvironment environment)
    {
        private readonly AdsbOptions _options = options.Value;
        
        private readonly SemaphoreSlim _gate = new(1, 1);

        private DateTime _budgetDay;
        private int _requestsToday;

        private DateTimeOffset _nextRequest;
        private DateTimeOffset _blockedUntil;

        public async Task<AircraftCollection> GetAircraftAsync(double latitude, double longitude, int radius, CancellationToken cancellationToken = default)
        {
            latitude = Math.Round(latitude * 4) / 4;
            longitude = Math.Round(longitude * 4) / 4;

            radius = Math.Clamp((int)Math.Ceiling((radius + 15) / 25.0) * 25, 25, 250);

            string key = FormattableString.Invariant($"adsb:{latitude:F2}:{longitude:F2}:{radius}");

            AircraftCollection? cached = cache.Get<AircraftCollection>(key);

            if (IsFresh(cached))
            {
                return cached!;
            }
            
            await _gate.WaitAsync(cancellationToken);

            try
            {
                cached = cache.Get<AircraftCollection>(key);

                if (IsFresh(cached))
                {
                    return cached!;
                }

                DateTimeOffset now = DateTimeOffset.UtcNow;

                if (_budgetDay != now.UtcDateTime.Date)
                {
                    _budgetDay = now.UtcDateTime.Date;
                    _requestsToday = 0;
                }

                if (now < _blockedUntil)
                {
                    return Unavailable(cached, "ADS-B Provider Rate Limit", _blockedUntil - now);
                }

                if (_requestsToday >= Math.Clamp(_options.DailyRequestBudget, 1, 500))
                {
                    DateTimeOffset reset = new(now.UtcDateTime.Date.AddDays(1), TimeSpan.Zero);

                    return Unavailable(cached, "Daily Aircraft Request Budget Reached", reset - now);
                }

                if (now < _nextRequest)
                {
                    return Unavailable(cached, "Waiting for Next Aircraft Refresh", _nextRequest - now);
                }

                _requestsToday++;

                _nextRequest = now.AddSeconds(_options.CacheSeconds);

                string endpoint = FormattableString.Invariant($"v2/point/{latitude:F2}/{longitude:F2}/{radius}");

                using HttpClient client = httpClientFactory.CreateClient("Adsb");

                using HttpResponseMessage response = await client.GetAsync(endpoint, CancellationToken.None);

                if (response.StatusCode == HttpStatusCode.TooManyRequests)
                {
                    DateTimeOffset receivedAt = DateTimeOffset.UtcNow;

                    _blockedUntil = response.Headers.RetryAfter?.Date ?? receivedAt.Add(response.Headers.RetryAfter?.Delta ?? TimeSpan.FromHours(1));

                    return Unavailable(cached, "ADS-B Provider Rate Limit", _blockedUntil - receivedAt);
                }

                response.EnsureSuccessStatusCode();

                AdsbResponse? payload = await response.Content.ReadFromJsonAsync<AdsbResponse>(cancellationToken);

                if (payload is null)
                {
                    throw new JsonException("Empty ADS-B Response");
                }

                AircraftFeature[] features = (payload.Aircraft ?? [])
                    .Select(CreateFeature)
                    .OfType<AircraftFeature>()
                    .DistinctBy(feature => feature.Id)
                    .ToArray();

                AircraftCollection result = new(features, DateTimeOffset.UtcNow);

                cache.Set(key, result, TimeSpan.FromMinutes(2));

                return result;
            }
            catch (Exception exception) when (exception is HttpRequestException or JsonException or OperationCanceledException)
            {
                logger.LogWarning(exception, "Unable to Retrieve ADS-B Aircraft Data");

                return Unavailable(cached, "Aircraft Feed Temporarily Unavailable", TimeSpan.FromSeconds(_options.CacheSeconds));
            }
            finally
            {
                _gate.Release();
            }
        }

        private bool IsFresh(AircraftCollection? collection)
        {
            return collection?.UpdatedAt is { } updatedAt && DateTimeOffset.UtcNow - updatedAt < TimeSpan.FromSeconds(_options.CacheSeconds);
        }

        private static AircraftCollection Unavailable(AircraftCollection? cached, string message, TimeSpan retryAfter)
        {
            int seconds = Math.Max(1, (int)Math.Ceiling(retryAfter.TotalSeconds));

            return cached is null
                ? new AircraftCollection([], null, true, message, seconds)
                : cached with
                {
                    IsStale = true,
                    Message = message,
                    RetryAfterSeconds = seconds
                };
        }

        private AircraftFeature? CreateFeature(AdsbAircraft aircraft)
        {
            if (string.IsNullOrWhiteSpace(aircraft.Hex) || aircraft.Latitude is not double latitude || aircraft.Longitude is not double longitude || !double.IsFinite(latitude) || !double.IsFinite(longitude) || latitude is < -90 or > 90 || longitude is < -180 or > 180 || aircraft.PositionAgeSeconds > 60)
            {
                return null;
            }

            string hex = aircraft.Hex.Trim().ToUpperInvariant();
            
            bool onGround = aircraft.BarometricAltitude.ValueKind == JsonValueKind.String && aircraft.BarometricAltitude.GetString() == "ground";

            double? altitude = aircraft.GeometricAltitude;

            if (aircraft.BarometricAltitude.ValueKind == JsonValueKind.Number)
            {
                altitude = aircraft.BarometricAltitude.GetDouble();
            }

            double? heading = aircraft.Track ?? aircraft.TrueHeading;

            string icon = heading.HasValue ? AircraftClassifier.GetIcon(aircraft) : "unknown";
            
            string role = AircraftClassifier.GetRole(aircraft);
            
            AirlineInfo? airline = role == "military" ? null : AirlineCatalog.Find(aircraft.Callsign);

            string logoFile = string.Empty;

            if (airline is not null && !string.IsNullOrWhiteSpace(environment.WebRootPath))
            {
                string filename = $"{airline.Icao}.png";
                
                string path = Path.Combine(environment.WebRootPath, "images", "airlines", filename);

                if (File.Exists(path))
                {
                    logoFile = filename;
                }
            }
            
            return new AircraftFeature(hex, new AircraftGeometry([longitude, latitude]), new AircraftProperties(hex, aircraft.Callsign?.Trim() ?? string.Empty, aircraft.Registration?.Trim() ?? string.Empty, aircraft.AircraftType?.Trim() ?? string.Empty, aircraft.Description?.Trim() ?? string.Empty, aircraft.Category ?? string.Empty, role, icon, onGround ? null : altitude, aircraft.GroundSpeed, heading, onGround, airline?.Icao ?? string.Empty, airline?.Name ?? string.Empty, airline?.ShortName ?? string.Empty, logoFile));
        }
    }
}