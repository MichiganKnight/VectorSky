using Microsoft.AspNetCore.Mvc;

namespace VectorSky.App.Controllers
{
    public class DashboardController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Error()
        {
            return Problem(title: "An Unexpected Error Occurred", statusCode: StatusCodes.Status500InternalServerError);
        }
    }
}