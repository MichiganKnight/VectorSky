namespace VectorSky.App.Config
{
    public sealed class MapDisplayOptions
    {
        public const string SectionName = "Map";

        public string DarkStyleUrl { get; init; } = string.Empty;

        public string LightStyleUrl { get; init; } = string.Empty;

        public double DefaultZoom { get; init; } = 7;
    }
}