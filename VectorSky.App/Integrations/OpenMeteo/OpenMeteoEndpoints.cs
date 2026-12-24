using System.Globalization;

namespace VectorSky.App.Integrations.OpenMeteo
{
    public static class OpenMeteoEndpoints
    {
        public static string Search(string query, int resultLimit = 10)
        {
            string encodedQuery = Uri.EscapeDataString(query);
            
            int count = Math.Clamp(resultLimit, 1, 100);

            return $"v1/search?name={encodedQuery}&count={count}&language=en&format=json";
        }

        public static string Forecast(double latitude, double longitude, int forecastDays = 7)
        {
            string lat = latitude.ToString("F3", CultureInfo.InvariantCulture);
            string lon = longitude.ToString("F3", CultureInfo.InvariantCulture);
            
            string current = string.Join(",", "temperature_2m", "apparent_temperature", "relative_humidity_2m", "weather_code", "wind_speed_10m", "wind_direction_10m", "precipitation", "is_day");
            string hourly = string.Join(",", "temperature_2m", "weather_code", "precipitation_probability", "is_day");
            string daily = string.Join(",", "temperature_2m_max", "temperature_2m_min", "weather_code", "precipitation_probability_max");
            
            return $"v1/forecast?latitude={lat}&longitude={lon}&current={current}&hourly={hourly}&daily={daily}&forecast_days={Math.Clamp(forecastDays, 2, 7)}&temperature_unit=celsius&wind_speed_unit=kmh&precipitation_unit=mm&timezone=auto";
        }
    }
}