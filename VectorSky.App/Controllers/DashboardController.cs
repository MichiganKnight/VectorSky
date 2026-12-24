using Microsoft.AspNetCore.Mvc;
using VectorSky.App.Mapping;
using VectorSky.App.Models.WeatherInfo;
using VectorSky.App.Services;
using VectorSky.App.ViewModels.WeatherInfo;

namespace VectorSky.App.Controllers
{
    public class DashboardController(IWeatherService weatherService, IDashboardViewModelMapper dashboardViewModelMapper) : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Weather([FromQuery] double? latitude, [FromQuery] double? longitude, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid || !IsValidLocation(latitude, longitude))
            {
                return BadRequest("Invalid Location");
            }

            WeatherForecastResult? forecast = await weatherService.GetForecastAsync(latitude!.Value, longitude!.Value, cancellationToken);

            WeatherDashboardViewModel viewModel = dashboardViewModelMapper.Map(forecast);

            return PartialView("~/Views/Dashboard/Partials/_WeatherContent.cshtml", viewModel);
        }

        [HttpGet("/api/weather/forecast")]
        public async Task<IActionResult> Forecast([FromQuery] double? latitude, [FromQuery] double? longitude, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid || !IsValidLocation(latitude, longitude))
            {
                return BadRequest("Invalid Location");
            }

            WeatherForecastResult? result = await weatherService.GetForecastAsync(latitude!.Value, longitude!.Value, cancellationToken);

            if (result is null)
            {
                return Problem(title: "Weather Data Is Temporarily Unavailable", statusCode: StatusCodes.Status503ServiceUnavailable);
            }

            return Json(result);
        }

        public IActionResult Error()
        {
            return Problem(title: "An Unexpected Error Occurred", statusCode: StatusCodes.Status500InternalServerError);
        }

        private static bool IsValidLocation(double? latitude, double? longitude)
        {
            return latitude.HasValue && longitude.HasValue && double.IsFinite(latitude.Value) && double.IsFinite(longitude.Value) && latitude.Value >= -90 && latitude.Value <= 90 && longitude.Value >= -180 && longitude.Value <= 180;
        }
    }
}