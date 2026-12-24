namespace VectorSky.App.Metadata
{
    public sealed record WeatherConditionInfo(string Description, string Icon);

    public static class WeatherConditionConfiguration
    {
        public static WeatherConditionInfo Get(int? weatherCode, bool? isDay = true)
        {
            bool daytime = isDay != false;

            return weatherCode switch
            {
                0 => new WeatherConditionInfo("Clear Sky", daytime ? "bi bi-sun-fill" : "bi bi-moon-stars-fill"),

                1 => new WeatherConditionInfo("Mainly Clear", daytime ? "bi bi-cloud-sun" : "bi bi-cloud-moon"),

                2 => new WeatherConditionInfo("Partly Cloudy", daytime ? "bi bi-cloud-sun-fill" : "bi bi-cloud-moon-fill"),

                3 => new WeatherConditionInfo("Overcast", "bi bi-clouds-fill"),

                45 or 48 => new WeatherConditionInfo("Fog", "bi bi-cloud-fog2-fill"),

                51 => new WeatherConditionInfo("Light Drizzle", "bi bi-cloud-drizzle"),

                53 or 55 => new WeatherConditionInfo("Drizzle", "bi bi-cloud-drizzle-fill"),

                56 or 57 => new WeatherConditionInfo("Freezing Drizzle", "bi bi-cloud-sleet-fill"),

                61 => new WeatherConditionInfo("Light Rain", "bi bi-cloud-rain"),

                63 => new WeatherConditionInfo("Moderate Rain", "bi bi-cloud-rain-fill"),

                65 => new WeatherConditionInfo("Heavy Rain", "bi bi-cloud-rain-heavy-fill"),

                66 or 67 => new WeatherConditionInfo("Freezing Rain", "bi bi-cloud-sleet-fill"),

                71 => new WeatherConditionInfo("Light Snow", "bi bi-cloud-snow"),

                73 or 75 => new WeatherConditionInfo("Snow", "bi bi-cloud-snow-fill"),

                77 => new WeatherConditionInfo("Snow Grains", "bi bi-snow"),

                80 or 81 => new WeatherConditionInfo("Rain Showers", "bi bi-cloud-rain-fill"),

                82 => new WeatherConditionInfo("Heavy Rain Showers", "bi bi-cloud-rain-heavy-fill"),

                85 or 86 => new WeatherConditionInfo("Snow Showers", "bi bi-cloud-snow-fill"),

                95 => new WeatherConditionInfo("Thunderstorm", "bi bi-cloud-lightning-rain-fill"),

                96 or 99 => new WeatherConditionInfo("Thunderstorm With Hail", "bi bi-cloud-hail-fill"),

                _ => new WeatherConditionInfo("Unknown Conditions", "bi bi-question-circle")
            };
        }
    }
}