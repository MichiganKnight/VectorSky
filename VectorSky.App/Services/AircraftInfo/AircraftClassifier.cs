using VectorSky.App.Models.AircraftInfo;

namespace VectorSky.App.Services.AircraftInfo
{
    public static class AircraftClassifier
    {
        private static readonly string[] CargoPrefixes =
        [
            "FDX", "UPS", "GTI", "CLX", "CKS", "BOX", "GEC", "ABW"
        ];
        
        private static readonly string[] CommercialPrefixes =
        [
            "AAL", "UAL", "DAL", "SWA", "JBU",
            "FFT", "NKS", "ASA", "SKW", "RPA",
            "ENY", "ASH", "JIA", "ACA", "BAW",
            "DLH", "AFR", "KLM", "UAE", "RYR",
            "EZY", "SAS", "JAL", "ANA", "QFA",
            "CPA", "SIA", "WJA", "QTR"
        ];

        public static string GetRole(AdsbAircraft aircraft)
        {
            string callsign = Normalize(aircraft.Callsign);
            string category = Normalize(aircraft.Category);

            if (((aircraft.DatabaseFlags ?? 0) & 1) != 0)
            {
                return "military";
            }

            if (MatchesCallsign(callsign, CargoPrefixes))
            {
                return "cargo";
            }

            if (MatchesCallsign(category, CommercialPrefixes))
            {
                return "commercial";
            }

            if (GetIcon(aircraft) == "helicopter")
            {
                return "helicopter";
            }

            if (category == "A1")
            {
                return "light";
            }
            
            return "unknown";
        }

        public static string GetIcon(AdsbAircraft aircraft)
        {
            string type = Normalize(aircraft.AircraftType);
            string category = Normalize(aircraft.Category);

            if (category == "A7" || StartsWithAny(type, "R22", "R44", "R66", "EC13", "EC14", "AS50", "B06", "B407", "H60", "AW139"))
            {
                return "helicopter";
            }

            if (StartsWithAny(type, "F15", "F16", "F18", "F35", "F22", "EUFI", "RFAL"))
            {
                return "fighter";
            }

            if (StartsWithAny(type, "B74", "A38", "A34"))
            {
                return "four-engine";
            }

            if (StartsWithAny(type, "B76", "B77", "B78", "A33", "A35"))
            {
                return "widebody";
            }

            if (StartsWithAny(type, "B73", "B75", "A31", "A32", "BCS", "E17", "E19", "E29", "CRJ"))
            {
                return "narrowbody";
            }

            if (StartsWithAny(type, "AT4", "AT7", "DH8", "C130", "BE20", "PC12"))
            {
                return "turboprop";
            }

            if (StartsWithAny(type, "C172", "C182", "C152", "PA28", "PA32", "SR22", "DA40"))
            {
                return "lighter";
            }
            
            return "generic";
        }

        private static bool MatchesCallsign(string callsign, IEnumerable<string> prefixes)
        {
            return prefixes.Any(prefix => callsign.Length > prefix.Length && callsign.StartsWith(prefix, StringComparison.Ordinal) && char.IsDigit(callsign[prefix.Length]));
        }

        private static bool StartsWithAny(string value, params string[] prefixes)
        {
            return prefixes.Any(prefix => value.StartsWith(prefix, StringComparison.Ordinal));
        }

        private static string Normalize(string? value)
        {
            return value?.Trim().ToUpperInvariant() ?? string.Empty;
        }
    }
}