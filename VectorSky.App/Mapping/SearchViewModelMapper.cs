using VectorSky.App.Models;
using VectorSky.App.Models.LocationInfo;
using VectorSky.App.ViewModels.SearchInfo;

namespace VectorSky.App.Mapping
{
    public interface ISearchViewModelMapper
    {
        SearchSuggestionsViewModel Map(string query, IReadOnlyList<Location> locations);
    }

    public sealed class SearchViewModelMapper : ISearchViewModelMapper
    {
        public SearchSuggestionsViewModel Map(string query, IReadOnlyList<Location> locations)
        {
            return new SearchSuggestionsViewModel
            {
                Query = query,

                Results = locations
                    .Select(MapLocation)
                    .ToList()
            };
        }

        private static LocationViewModel MapLocation(Location location)
        {
            return new LocationViewModel
            {
                Id = location.Id,

                DisplayName = location.DisplayName,

                AdministrativeArea = location.AdministrativeArea,

                Country = location.Country,
                CountryCode = location.CountryCode,

                Latitude = location.Latitude,
                Longitude = location.Longitude,

                Timezone = location.Timezone
            };
        }
    }
}