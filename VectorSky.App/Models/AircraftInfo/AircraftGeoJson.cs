namespace VectorSky.App.Models.AircraftInfo
{
    public sealed record AircraftCollection(AircraftFeature[] Features, DateTimeOffset? UpdatedAt, bool IsStale = false, string? Message = null, int RetryAfterSeconds = 0)
    {
        public string Type => "FeatureCollection";
    }

    public sealed record AircraftFeature(string Id, AircraftGeometry Geometry, AircraftProperties Properties)
    {
        public string Type => "Feature";
    }

    public sealed record AircraftGeometry(double[] Coordinates)
    {
        public string Type => "Point";
    }

    public sealed record AircraftProperties(
        string Hex,
        string Callsign,
        string Registration,
        string AircraftType,
        string Description,
        string Category,
        string Role,
        string Icon,
        double? AltitudeFeet,
        double? GroundSpeedKnots,
        double? Heading,
        bool OnGround,

        string AirlineCode,
        string AirlineName,
        string AirlineShortName,
        string AirlineLogoFile
    );
}