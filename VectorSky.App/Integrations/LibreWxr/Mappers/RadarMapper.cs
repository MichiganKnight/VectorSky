using VectorSky.App.Integrations.LibreWxr.DTOs;
using VectorSky.App.Models.RadarInfo;

namespace VectorSky.App.Integrations.LibreWxr.Mappers
{
    public static class RadarMapper
    {
        public static RadarCatalog? Map(RadarMetadataResponseDto response)
        {
            if (response.Radar is null)
            {
                return null;
            }

            List<RadarFrame> past = MapFrames(response.Radar.Past, false);

            if (past.Count == 0)
            {
                return null;
            }

            past = past.TakeLast(12).ToList();
            
            long latestObserved = past[^1].Timestamp;

            List<RadarFrame> nowcast = MapFrames(response.Radar.Nowcast, true)
                .Where(frame => frame.Timestamp > latestObserved && frame.Timestamp <= latestObserved + 3600)
                .ToList();
            
            DateTimeOffset fetchedUtc = DateTimeOffset.UtcNow;

            return new RadarCatalog
            {
                GeneratedTimestamp = response.Generated > 0 ? response.Generated : fetchedUtc.ToUnixTimeSeconds(),

                FetchedUtc = fetchedUtc,

                Frames = [.. past, .. nowcast]
            };
        }

        private static List<RadarFrame> MapFrames(IReadOnlyList<RadarFrameDto>? frames, bool isNowcast)
        {
            return (frames ?? [])
                .Where(frame => frame.Time > 0 && frame.Time <= 253402300799)
                .DistinctBy(frame => frame.Time)
                .OrderBy(frame => frame.Time)
                .Select(frame => new RadarFrame
                {
                    Timestamp = frame.Time,
                    
                    IsNowcast = isNowcast
                })
                .ToList();
        }
    }
}