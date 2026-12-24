
using System.Collections.Generic;

namespace MetricExtender;

internal class CustomScoresData {
    private ConfigFile configFile;
    private static string solutionValue = "Score.{0}.{1}";
    public CustomScoresData(string filePath) {
        configFile = new ConfigFile(filePath);
    }
    internal static void Write() => MetricExtender.CustomScoresData.configFile.WriteFile();


    public int GetPuzzleScore(Solution sol, string leaderboardId) {
        var read = configFile.Get(new ConfigValueMap<int>(int.TryParse), Utils.FormatInvariant(solutionValue, [
            sol.nameOnDisk,
            leaderboardId
        ]));
        if (!read.HasValue())
            return -1;
        return read.GetValue();
    }
    public void SetPuzzleScore(Solution sol, string leaderboardId, int value) {
        if (value == -1) {
            configFile.Remove(Utils.FormatInvariant(solutionValue, [
                sol.nameOnDisk,
                leaderboardId
            ]));
        } else {
            configFile.Set(Utils.FormatInvariant(solutionValue, [
                sol.nameOnDisk,
                leaderboardId
            ]), value.ToInvariant());
        }
    }

    public Dictionary<string, int> LoadAllForSolution(Solution sol) {
        Dictionary<string, int> toReturn = [];
        foreach (var metricGroup in MetricAPI.CustomMetrics) {
            foreach (ScoreMetric metric in ScoreManager.metrics) {
                string key = CustomScoreManager.GetCustomLeaderboardKey(sol.GetPuzzle(), metricGroup.customId, metric);
                toReturn[key] = GetPuzzleScore(sol, key);
            }
        }
        return toReturn;
    }
}
