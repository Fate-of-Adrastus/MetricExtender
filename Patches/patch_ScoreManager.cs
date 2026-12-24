using MonoMod;
using System.Collections.Generic;

internal class patch_ScoreManager : ScoreManager {
    [MonoModIgnore]
    private Dictionary<string, string> histogramData;

    internal Dictionary<string, string> metricextenderGetHistogramData() {
        return histogramData;
    }

    [MonoModIgnore]
    private static extern string GetZachtronicsLeaderboardPlayerUrl(string playerId);
    internal static string metricextenderGetZachtronicsLeaderboardPlayerUrl(string playerId) {
        return GetZachtronicsLeaderboardPlayerUrl(playerId);
    }
}
