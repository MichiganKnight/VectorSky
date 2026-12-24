namespace VectorSky.App.Models.AircraftInfo
{
    public sealed class AdsbOptions
    {
        public const string SectionName = "Adsb";
        
        public string BaseUrl { get; set; } = "https://api.adsb.lol/";
        
        public int CacheSeconds { get; set; } = 20;
        
        public int DailyRequestBudget { get; set; } = 450;
        
        public int TimeoutSeconds { get; set; } = 15;
    }
}