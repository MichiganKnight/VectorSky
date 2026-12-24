namespace VectorSky.App.Integrations.LibreWxr.DTOs
{
    public sealed class RadarMetadataResponseDto
    {
        public string? Version { get; init; }

        public long Generated { get; init; }

        public string? Host { get; init; }

        public RadarFramesDto? Radar { get; init; }
    }

    public sealed class RadarFramesDto
    {
        public IReadOnlyList<RadarFrameDto>? Past { get; init; }

        public IReadOnlyList<RadarFrameDto>? Nowcast { get; init; }
    }

    public sealed class RadarFrameDto
    {
        public long Time { get; init; }

        public string? Path { get; init; }
    }
}