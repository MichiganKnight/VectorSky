namespace VectorSky.App.ViewModels.RadarInfo
{
    public sealed class RadarPageViewModel
    {
        public string DarkStyleUrl { get; init; } = string.Empty;

        public string LightStyleUrl { get; init; } = string.Empty;

        public double DefaultZoom { get; init; }

        public double DefaultOpacity { get; init; }

        public int MaximumRadarZoom { get; init; }

        public int MetadataRefreshMinutes { get; init; }

        public int AnimationIntervalMilliseconds { get; init; }
    }
}