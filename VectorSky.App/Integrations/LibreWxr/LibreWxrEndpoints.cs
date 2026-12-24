namespace VectorSky.App.Integrations.LibreWxr
{
    public static class LibreWxrEndpoints
    {
        public static string RadarTile(long timestamp, int zoom, int x, int y, int colorScheme)
        {
            return $"v2/radar/{timestamp}/256/{zoom}/{x}/{y}/{colorScheme}/1_1.png";
        }
    }
}