namespace VectorSky.App.Services.AircraftInfo
{
    public sealed record AirlineInfo(string Icao, string Name, string ShortName, string Role);

    public static class AirlineCatalog
    {
        private static readonly AirlineInfo[] Airlines =
        [
            // North American Airlines

            new("AAL", "American Airlines", "American", "commercial"),
            new("UAL", "United Airlines", "United", "commercial"),
            new("DAL", "Delta Air Lines", "Delta", "commercial"),
            new("SWA", "Southwest Airlines", "Southwest", "commercial"),
            new("ASA", "Alaska Airlines", "Alaska", "commercial"),
            new("JBU", "JetBlue Airways", "JetBlue", "commercial"),
            new("FFT", "Frontier Airlines", "Frontier", "commercial"),
            new("NKS", "Spirit Airlines", "Spirit", "commercial"),
            new("HAL", "Hawaiian Airlines", "Hawaiian", "commercial"),
            new("ACA", "Air Canada", "Air Canada", "commercial"),
            new("WJA", "WestJet", "WestJet", "commercial"),
            new("VOI", "Volaris", "Volaris", "commercial"),
            new("AMX", "Aeromexico", "Aeromexico", "commercial"),

            // Regional Airlines

            new("SKW", "SkyWest Airlines", "SkyWest", "commercial"),
            new("RPA", "Republic Airways", "Republic", "commercial"),
            new("ENY", "Envoy Air", "Envoy", "commercial"),
            new("ASH", "Mesa Airlines", "Mesa", "commercial"),
            new("JIA", "PSA Airlines", "PSA", "commercial"),
            new("PDT", "Piedmont Airlines", "Piedmont", "commercial"),
            new("EDV", "Endeavor Air", "Endeavor", "commercial"),

            // European Airlines

            new("BAW", "British Airways", "British Airways", "commercial"),
            new("DLH", "Lufthansa", "Lufthansa", "commercial"),
            new("AFR", "Air France", "Air France", "commercial"),
            new("KLM", "KLM Royal Dutch Airlines", "KLM", "commercial"),
            new("SAS", "Scandinavian Airlines", "SAS", "commercial"),
            new("RYR", "Ryanair", "Ryanair", "commercial"),
            new("EZY", "easyJet", "easyJet", "commercial"),
            new("IBE", "Iberia", "Iberia", "commercial"),
            new("FIN", "Finnair", "Finnair", "commercial"),
            new("SWR", "Swiss International Air Lines", "Swiss", "commercial"),
            new("AUA", "Austrian Airlines", "Austrian", "commercial"),
            new("THY", "Turkish Airlines", "Turkish", "commercial"),

            // International Airlines

            new("UAE", "Emirates", "Emirates", "commercial"),
            new("QTR", "Qatar Airways", "Qatar Airways", "commercial"),
            new("ETD", "Etihad Airways", "Etihad", "commercial"),
            new("JAL", "Japan Airlines", "Japan Airlines", "commercial"),
            new("ANA", "All Nippon Airways", "ANA", "commercial"),
            new("KAL", "Korean Air", "Korean Air", "commercial"),
            new("SIA", "Singapore Airlines", "Singapore", "commercial"),
            new("CPA", "Cathay Pacific", "Cathay Pacific", "commercial"),
            new("QFA", "Qantas Airways", "Qantas", "commercial"),
            new("ANZ", "Air New Zealand", "Air New Zealand", "commercial"),
            new("AIC", "Air India", "Air India", "commercial"),
            new("EVA", "EVA Air", "EVA Air", "commercial"),

            // Cargo Airlines

            new("FDX", "FedEx Express", "FedEx", "cargo"),
            new("UPS", "UPS Airlines", "UPS", "cargo"),
            new("GTI", "Atlas Air", "Atlas Air", "cargo"),
            new("CLX", "Cargolux Airlines", "Cargolux", "cargo"),
            new("CKS", "Kalitta Air", "Kalitta Air", "cargo"),
            new("GEC", "Lufthansa Cargo", "Lufthansa Cargo", "cargo"),
            new("ABX", "ABX Air", "ABX Air", "cargo"),
            new("AJT", "Amerijet International", "Amerijet", "cargo"),
            new("NCA", "Nippon Cargo Airlines", "Nippon Cargo", "cargo"),
            new("BOX", "AeroLogic", "AeroLogic", "cargo"),

            // Business Aviation

            new("EJA", "NetJets Aviation", "NetJets", "business"),
            new("LXJ", "Flexjet", "Flexjet", "business"),
            new("VJT", "VistaJet", "VistaJet", "business")
        ];
        
        private static readonly Dictionary<string, AirlineInfo> Lookup = Airlines.ToDictionary(airline => airline.Icao, StringComparer.OrdinalIgnoreCase);

        public static AirlineInfo? Find(string? callsign)
        {
            string value = callsign?.Trim().ToUpperInvariant() ?? string.Empty;

            if (value.Length < 4)
            {
                return null;
            }

            if (!value[3..].Any(char.IsDigit))
            {
                return null;
            }
            
            string prefix = value[..3];
            
            return Lookup.GetValueOrDefault(prefix);
        }
    }
}