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
    }
}