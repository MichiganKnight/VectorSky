namespace VectorSky.App.Models.RadarInfo
{
    public sealed class RadarCatalog
    {
        public long GeneratedTimestamp { get; init; }

        public DateTimeOffset FetchedUtc { get; init; }

        public IReadOnlyList<RadarFrame> Frames { get; init; } = [];
    }

    public sealed class RadarFrame
    {
        public long Timestamp { get; init; }

        public bool IsNowcast { get; init; }

        public DateTimeOffset TimeUtc => DateTimeOffset.FromUnixTimeSeconds(Timestamp);
    }

    public sealed class RadarCatalogResult
    {
        public required RadarCatalog Catalog { get; init; }

        public bool IsStale { get; init; }
    }

    public sealed class RadarTile
    {
        public required byte[] Bytes { get; init; }

        public DateTimeOffset ExpiresUtc { get; init; }
    }
}