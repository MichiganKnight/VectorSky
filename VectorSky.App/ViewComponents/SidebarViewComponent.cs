using Microsoft.AspNetCore.Mvc;
using VectorSky.App.ViewModels.NavigationInfo;

namespace VectorSky.App.ViewComponents
{
    public sealed class SidebarViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            string? currentController = ViewContext.RouteData.Values["controller"]?.ToString();

            IReadOnlyList<NavigationItemViewModel> model =
            [
                CreateItem("Dashboard", "Dashboard", "Index", "bi bi-house-door-fill", currentController),
                CreateItem("Live Map", "Radar", "Index", "bi bi-globe-americas", currentController)
            ];
            
            return View(model);
        }

        private static NavigationItemViewModel CreateItem(string name, string controller, string action, string icon, string? currentController)
        {
            return new NavigationItemViewModel
            {
                Name = name,
                Controller = controller,
                Action = action,
                Icon = icon,
                IsActive = string.Equals(controller, currentController, StringComparison.OrdinalIgnoreCase)
            };
        }
    }
}