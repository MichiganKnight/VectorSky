using Microsoft.AspNetCore.Mvc;
using VectorSky.App.Mapping;
using VectorSky.App.Models;
using VectorSky.App.Models.LocationInfo;
using VectorSky.App.Services;
using VectorSky.App.ViewModels.SearchInfo;

namespace VectorSky.App.Controllers
{
    [Route("search")]
    public class SearchController(ISearchService searchService, ISearchViewModelMapper searchViewModelMapper) : Controller
    {
        [HttpGet("suggestions")]
        public async Task<IActionResult> Suggestions([FromQuery] string? q, CancellationToken cancellationToken)
        {
            string query = q?.Trim() ?? string.Empty;

            if (query.Length > 100)
            {
                return BadRequest(new
                {
                    message = "Seach Query Is Too Long"
                });
            }

            if (query.Length < 2)
            {
                return Json(new SearchSuggestionsViewModel
                {
                    Query = query
                });
            }

            IReadOnlyList<Location> locations = await searchService.SearchAsync(query, cancellationToken);

            if (locations is null)
            {
                return Problem(title: "Location Search Is Temporarily Unavailable", statusCode: StatusCodes.Status503ServiceUnavailable);
            }
            
            SearchSuggestionsViewModel viewModel = searchViewModelMapper.Map(query, locations);
            
            return Json(viewModel);
        }
    }
}