using VectorSky.App.Enums;

namespace VectorSky.App.Utilities
{
    public static class WeatherUnitFormatter
    {
        public static string Temperature(double? celsius, UnitSystem unitSystem)
        {
            if (!celsius.HasValue)
            {
                return "—";
            }

            return unitSystem switch
            {
                UnitSystem.Imperial => $"{celsius.Value * 9 / 5 + 32:0}°F",

                _ => $"{celsius.Value:0}°C"
            };
        }

        public static string WindSpeed(double? kmh, UnitSystem unitSystem)
        {
            if (!kmh.HasValue)
            {
                return "—";
            }

            return unitSystem switch
            {
                UnitSystem.Imperial => $"{kmh.Value / 1.609344:0} mph",

                _ => $"{kmh.Value:0} km/h"
            };
        }

        public static string Precipitation(double? millimeters, UnitSystem unitSystem)
        {
            if (!millimeters.HasValue)
            {
                return "—";
            }

            return unitSystem switch
            {
                UnitSystem.Imperial => $"{millimeters.Value / 25.4:0.00} in",

                _ => $"{millimeters.Value:0.0} mm"
            };
        }

        public static string Percentage(double? value)
        {
            return value.HasValue ? $"{value.Value:0}%" : "—";
        }

        public static string WindDirection(double? degrees)
        {
            if (!degrees.HasValue || !double.IsFinite(degrees.Value))
            {
                return "—";
            }

            string[] directions =
            [
                "N", "NNE", "NE", "ENE",
                "E", "ESE", "SE", "SSE",
                "S", "SSW", "SW", "WSW",
                "W", "WNW", "NW", "NNW"
            ];

            double normalized = ((degrees.Value % 360) + 360) % 360;

            int index = (int)Math.Floor((normalized + 11.25) / 22.5) % 16;

            return directions[index];
        }
    }
}