using VectorSky.App.Models.AircraftInfo;

namespace VectorSky.App.Services.AircraftInfo
{
    public static class AircraftClassifier
    {
        public static string GetRole(AdsbAircraft aircraft)
        {
            if (((aircraft.DatabaseFlags ?? 0) & 1) != 0)
            {
                return "military";
            }

            AirlineInfo? airline = AirlineCatalog.Find(aircraft.Callsign);

            if (airline is not null)
            {
                return airline.Role;
            }
            
            string icon = GetIcon(aircraft);
            string category = Normalize(aircraft.Category);

            if (icon is "helicopter" or "heavy-helicopter")
            {
                return "helicopter";
            }

            if (icon == "business")
            {
                return "business";
            }

            if (icon == "light" || category == "A1")
            {
                return "light";
            }
            
            return "unknown";
        }

        public static string GetIcon(AdsbAircraft aircraft)
        {
            string type = Normalize(aircraft.AircraftType);
            string category = Normalize(aircraft.Category);

            return type switch
        {
            // Boeing

            "B733" or "B734" or "B735" or "B736" or "B737" or "B738" or "B739" => "b737",

            "B37M" or "B38M" or "B39M" or "B3XM" => "b737max",

            "B752" or "B753" => "b757",

            "B762" or "B763" or "B764" => "b767",

            "B772" or "B773" or "B77L" or "B77W" or "B778" or "B779" => "b777",

            "B788" or "B789" or "B78X" => "b787",

            "B741" or "B742" or "B743" or "B744" or "B748" or "B74S" => "b747",

            // Airbus

            "A318" or "A319" or "A19N" => "a319",

            "A320" => "a320",

            "A20N" => "a320neo",

            "A321" or "A21N" => "a321",

            "BCS1" or "BCS3" => "a220",

            "A332" or "A333" or "A338" or "A339" => "a330",

            "A342" or "A343" or "A345" or "A346" => "a340",

            "A359" or "A35K" => "a350",

            "A388" => "a380",

            // Regional Jets

            "E135" or "E145" => "regional-jet",

            "E170" or "E175" or "E190" or "E195" or "E75L" or "E75S" or "E290" or "E295" => "embraer",

            "CRJ1" or "CRJ2" or "CRJ7" or "CRJ9" or "CRJX" => "regional-jet",

            "MD81" or "MD82" or "MD83" or "MD87" or "MD88" or "MD90" or "B712" => "rear-engine",

            // Turboprops

            "AT43" or "AT45" or "AT46" or "AT72" or "AT75" or "AT76" => "atr",

            "DH8A" or "DH8B" or "DH8C" or "DH8D" => "dash8",

            "C130" or "C30J" => "c130",

            "C17" => "c17",

            "BE20" or "BE30" or "PC12" => "small-turboprop",

            // Business Aviation

            "GLF4" or "GLF5" or "GLF6" or "GLEX" or "GL7T" or "CL30" or "CL35" or "FA7X" or "FA8X" or "LJ45" or "C56X" or "C680" or "C700" => "business",

            // General Aviation

            "C150" or "C152" or "C172" or "C182" or "C206" or "PA28" or "PA32" or "SR22" or "DA40" or "DA42" => "light",

            // Helicopters

            "H47" => "heavy-helicopter",

            "R22" or "R44" or "R66" or "EC35" or "EC45" or "AS50" or "B06" or "B407" or "B412" or "H60" or "A139" or "S76" => "helicopter",

            // Military Airframes

            "F16" or "F35" => "fighter",

            "F15" or "F18" or "F22" => "fighter-twin",

            "EUFI" or "RFAL" => "delta-wing",

            // Fallbacks

            _ when category == "A7" => "helicopter",
            _ when category == "A1" => "light",
            _ => "generic"
        };
        }

        private static string Normalize(string? value)
        {
            return value?.Trim().ToUpperInvariant() ?? string.Empty;
        }
    }
}