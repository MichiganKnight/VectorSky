using System.Globalization;
using VectorSky.App.Integrations.OpenMeteo.DTOs;
using VectorSky.App.Models;
using VectorSky.App.Models.LocationInfo;

namespace VectorSky.App.Integrations.OpenMeteo.Mappers
{
    public static class GeocodingMapper
    {
        public static IReadOnlyList<Location> Map(GeocodingResponseDto response)
        {
            List<Location> locations = [];

            foreach (GeocodingLocationDto dto in response.Results ?? [])
            {
                Location? location = MapLocation(dto);

                if (location is not null)
                {
                    locations.Add(location);
                }
            }
            
            return locations;
        }

        private static Location? MapLocation(GeocodingLocationDto dto)
        {
            if (!dto.Id.HasValue || string.IsNullOrWhiteSpace(dto.Name) || !dto.Latitude.HasValue || !dto.Longitude.HasValue)
            {
                return null;
            }

            double latitude = dto.Latitude.Value;
            double longitude = dto.Longitude.Value;

            if (!double.IsFinite(latitude) || !double.IsFinite(longitude) || latitude < -90 || latitude > 90 || longitude < -180 || longitude > 180)
            {
                return null;
            }

            return new Location
            {
                Id = dto.Id.Value.ToString(CultureInfo.InvariantCulture),

                DisplayName = dto.Name,

                AdministrativeArea = dto.AdministrativeArea,

                Country = dto.Country,
                CountryCode = dto.CountryCode,

                Latitude = latitude,
                Longitude = longitude,

                Timezone = dto.Timezone
            };
        }
    }
}