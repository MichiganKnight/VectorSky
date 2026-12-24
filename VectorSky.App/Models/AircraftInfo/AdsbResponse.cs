using System.Text.Json;
using System.Text.Json.Serialization;

namespace VectorSky.App.Models.AircraftInfo
{
    public sealed class AdsbResponse
    {
        [JsonPropertyName("ac")]
        public List<AdsbAircraft>? Aircraft { get; set; }
    }

    public sealed class AdsbAircraft
    {
        [JsonPropertyName("hex")]
        public string? Hex { get; set; }

        [JsonPropertyName("flight")]
        public string? Callsign { get; set; }

        [JsonPropertyName("r")]
        public string? Registration { get; set; }

        [JsonPropertyName("t")]
        public string? AircraftType { get; set; }

        [JsonPropertyName("desc")]
        public string? Description { get; set; }

        [JsonPropertyName("category")]
        public string? Category { get; set; }

        [JsonPropertyName("dbFlags")]
        public int? DatabaseFlags { get; set; }

        [JsonPropertyName("lat")]
        public double? Latitude { get; set; }

        [JsonPropertyName("lon")]
        public double? Longitude { get; set; }

        [JsonPropertyName("alt_baro")]
        public JsonElement BarometricAltitude { get; set; }

        [JsonPropertyName("alt_geom")]
        public double? GeometricAltitude { get; set; }

        [JsonPropertyName("gs")]
        public double? GroundSpeed { get; set; }

        [JsonPropertyName("track")]
        public double? Track { get; set; }

        [JsonPropertyName("true_heading")]
        public double? TrueHeading { get; set; }

        [JsonPropertyName("seen_pos")]
        public double? PositionAgeSeconds { get; set; }
    }
}