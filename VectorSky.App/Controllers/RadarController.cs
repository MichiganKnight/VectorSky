using Microsoft.AspNetCore.Mvc;

namespace VectorSky.App.Controllers
{
    public class RadarController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
    }
}