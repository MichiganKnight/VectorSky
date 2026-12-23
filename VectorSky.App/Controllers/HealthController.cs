using Microsoft.AspNetCore.Mvc;

namespace VectorSky.App.Controllers
{
    public class HealthController : Controller
    {
        [HttpGet("/health")]
        public IActionResult Get()
        {
            return Ok(new
            {
                healthy = true
            });
        }
    }
}