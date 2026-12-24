using Microsoft.AspNetCore.Mvc;
using VectorSky.App.Models.AircraftInfo;
using VectorSky.App.Services.AircraftInfo;

namespace VectorSky.App.Controllers
{
    public sealed class AircraftController(AircraftService aircraftService) : Controller
    {
        [HttpGet("/api/aircraft/positions")]
        public async Task<IActionResult> Positions(double? latitude, double? longitude, int radius = 100, CancellationToken cancellationToken = default)
        {
            if (latitude is null || longitude is null || !double.IsFinite(latitude.Value) || !double.IsFinite(longitude.Value) || latitude.Value is < -90 or > 90 || longitude.Value is < -180 or > 180 || radius is < 1 or > 250)
            {
                return BadRequest("Invalid Aircraft Query");
            }
            
            AircraftCollection result = await aircraftService.GetAircraftAsync(latitude.Value, longitude.Value, radius, cancellationToken);
            
            return Ok(result);
        }
    }
}