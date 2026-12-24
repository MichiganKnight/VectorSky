using GeoTimeZone;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using VectorSky.App.Config;
using VectorSky.App.Models.RadarInfo;
using VectorSky.App.Services;
using VectorSky.App.ViewModels.RadarInfo;

namespace VectorSky.App.Controllers
{
    public class RadarController(IRadarService radarService, IRadarTileService radarTileService, IOptions<MapDisplayOptions> mapOptions, IOptions<LibreWxrOptions> radarOptions, IOptions<CacheOptions> cacheOptions) : Controller
    {
        private readonly MapDisplayOptions _mapOptions = mapOptions.Value;
        private readonly LibreWxrOptions _radarOptions = radarOptions.Value;
        private readonly CacheOptions _cacheOptions = cacheOptions.Value;
        
        [HttpGet]
        public IActionResult Index()
        {
            RadarPageViewModel viewModel = new()
            {
                DarkStyleUrl = _mapOptions.DarkStyleUrl,

                LightStyleUrl = _mapOptions.LightStyleUrl,

                DefaultZoom = _mapOptions.DefaultZoom,

                DefaultOpacity = Math.Clamp(_radarOptions.DefaultOpacity, 0, 1),

                MaximumRadarZoom = Math.Clamp(_radarOptions.MaximumZoom, 0, 12),

                MetadataRefreshMinutes = _cacheOptions.RadarMetadataMinutes,

                AnimationIntervalMilliseconds = _radarOptions.AnimationIntervalMilliseconds
            };
            
            return View(viewModel);
        }
        
        [HttpGet("/api/radar/frames")]
        public async Task<IActionResult> Frames(CancellationToken cancellationToken)
        {
            RadarCatalogResult? result = await radarService.GetCatalogAsync(cancellationToken);

            if (result is null)
            {
                return Problem(title: "Radar Metadata Is Temporarily Unavailable", statusCode: StatusCodes.Status503ServiceUnavailable);
            }

            return Json(result);
        }

        [HttpGet("/api/radar/tiles/{kind}/{timestamp:long}/{z:int}/{x:int}/{y:int}.png")]
        public async Task<IActionResult> Tile(string kind, long timestamp, int z, int x, int y, CancellationToken cancellationToken)
        {
            Response.Headers["Cache-Control"] = "no-store";

            if (kind is not ("observed" or "nowcast") || timestamp <= 0 || !IsValidTile(z, x, y))
            {
                return BadRequest("Invalid Radar Tile");
            }

            RadarCatalogResult? result = await radarService.GetCatalogAsync(cancellationToken);

            if (result is null)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable);
            }

            bool isNowcast = kind == "nowcast";

            RadarFrame? frame = result.Catalog.Frames.FirstOrDefault(frame => frame.Timestamp == timestamp && frame.IsNowcast == isNowcast);

            if (frame is null)
            {
                return NotFound();
            }

            RadarTile? tile = await radarTileService.GetTileAsync(frame, result.Catalog.GeneratedTimestamp, z, x, y, cancellationToken);

            if (tile is null)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable);
            }

            int remainingSeconds = Math.Max(0, (int)(tile.ExpiresUtc - DateTimeOffset.UtcNow).TotalSeconds);

            Response.Headers["Cache-Control"] = remainingSeconds > 0 ? $"public, max-age={remainingSeconds}" : "no-store";

            return File(tile.Bytes, "image/png");
        }
        
        [HttpGet("/api/radar/timezone")]
        public IActionResult GetTimeZone(double? latitude, double? longitude)
        {
            if (latitude is null || longitude is null || !double.IsFinite(latitude.Value) || !double.IsFinite(longitude.Value) || latitude.Value is < -90 or > 90 || longitude.Value is < -180 or > 180)
            {
                return BadRequest("Invalid Coordinates");
            }

            string timeZone = TimeZoneLookup.GetTimeZone(latitude.Value, longitude.Value).Result;

            return Ok(new
            {
                TimeZone = timeZone
            });
        }

        private bool IsValidTile(int zoom, int x, int y)
        {
            int maximumZoom = Math.Clamp(_radarOptions.MaximumZoom, 0, 12);

            if (zoom < 0 || zoom > maximumZoom)
            {
                return false;
            }

            int tileCount = 1 << zoom;

            return x >= 0 && x < tileCount && y >= 0 && y < tileCount;
        }
    }
}