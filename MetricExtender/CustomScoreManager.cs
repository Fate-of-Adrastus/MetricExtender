using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MetricExtender;

internal static class CustomScoreManager {

    public static Dictionary<int, ScoreDataForDisplay> GetCustomScoreDataForDisplay(Puzzle puzzle, string metricGroupId, Maybe<Solution> solution) {
        Dictionary<int, ScoreDataForDisplay> dictionary = [];
        foreach (ScoreMetric metric in ScoreManager.metrics) {

            ScoreDataForDisplay scoreData = new() {
                type = metric,
                leaderboardKey = GetCustomLeaderboardKey(puzzle, metricGroupId, metric),
                histogramData = MaybeHelper.empty
            };

            if (solution.HasValue() && solution.GetValue().TryGetComponent(SolutionScoresComponent.Id, out var component) && component is SolutionScoresComponent scoresComponent) {
                if (scoresComponent.CustomScores.TryGetValue(scoreData.leaderboardKey, out int old) && old != -1)
                    scoreData.previous = old;
            }
            if (AppConsts.requireSteam) {
                GameLogic.instance.scoreManager.GetLeaderboardEntries(scoreData.leaderboardKey).OnValue(entries => {
                    for (int i = 0; i < entries.entries.Count; i++) {
                        if (entries.entries[i].isPlayer) {
                            scoreData.best = entries.entries[i].score;
                            return;
                        }
                    }
                });
            } else {
                scoreData.best = GetCustomPuzzleBest(scoreData.leaderboardKey);
            }
            try {
                if (((patch_ScoreManager)GameLogic.instance.scoreManager).metricextenderGetHistogramData().TryGetValue(scoreData.leaderboardKey, out string text)) {
                    int[] array = [.. text.Split(',').Select(str => int.Parse(str)).Where(i => i != -1)];
                    if (array.Length >= 2) {
                        List<float> list = [.. array.Skip(1).Select(i => (float)i)];
                        float max = list.Max();
                        for (int i = 0; i < list.Count; i++) {
                            list[i] /= max;
                        }
                        scoreData.histogramData = new HistogramData {
                            maxScore = array[0],
                            buckets = [.. list]
                        };
                    }
                }
            } catch { }
            dictionary[(int)metric] = scoreData;
        }
        return dictionary;
    }

    public static void UpdateCustomScoresFromSolution(Solution solution, string metricGroupId, Dictionary<int, int> metricScores, bool upload) {
        if (!solution.TryGetComponent(SolutionScoresComponent.Id, out var component)) {
            component = new SolutionScoresComponent();
            solution.AddComponent(component);
        }
        SolutionScoresComponent scoresComponent = (SolutionScoresComponent)component;
        foreach (ScoreMetric scoreMetric in ScoreManager.metrics) {
            if (!metricScores.TryGetValue((int)scoreMetric, out int num)) {
                metricScores[(int)scoreMetric] = -1;
                num = -1;
            }
            scoresComponent.CustomScores[GetCustomLeaderboardKey(solution.GetPuzzle(), metricGroupId, scoreMetric)] = num;
        }
        ((patch_RobustFileWriter)(object)PlatformBridge.fileWriter).metricextenderClearTimer();
        PlatformBridge.fileWriter.AttemptWrites();
        solution.Save();

        foreach (ScoreMetric scoreMetric in ScoreManager.metrics) {
            string leaderboardKey = GetCustomLeaderboardKey(solution.GetPuzzle(), metricGroupId, scoreMetric);
            if (metricScores[(int)scoreMetric] != -1) {

                int num2 = Math.Min(metricScores[(int)scoreMetric], GetCustomPuzzleBest(leaderboardKey).GetOrDefault(int.MaxValue));
                // TODO Max comparison, inverted scale.
                GameLogic.instance.saveData.configFile.Set("Best." + leaderboardKey, Utils.ToInvariant(num2));
            }
        }
        if (upload && !solution.GetPuzzle().isCustom) {
            string zachtronicsLeaderboardPlayerUrl = patch_ScoreManager.metricextenderGetZachtronicsLeaderboardPlayerUrl(GameLogic.instance.saveData.GetPlayerId());
            Dictionary<string, string> dictionary = [];
            foreach (ScoreMetric scoreMetric in ScoreManager.metrics) {
                dictionary[GetCustomLeaderboardKey(solution.GetPuzzle(), metricGroupId, scoreMetric)] = metricScores[(int)scoreMetric].ToInvariant();
            }
            GameLogic.instance.httpManager.PostHtmlForm(zachtronicsLeaderboardPlayerUrl, dictionary, _ => { }, () => { });

            //this.UploadToExternalLeaderboards(solution, MaybeHelper.empty); // & I have no idea what was this used for.
        }
    }

    public static string GetCustomLeaderboardKey(Puzzle puzzle, string metricGroupId, ScoreMetric metric) {
        return Utils.FormatInvariant("Q.{0}_{1}.{2}",
        [
            puzzle.puzzleId,
            metricGroupId,
            (int)metric
        ]);
    }

    public static Maybe<int> GetCustomPuzzleBest(string leaderboardKey) {
        return GameLogic.instance.saveData.configFile.Get(new ConfigValueMap<int>(int.TryParse), "Best." + leaderboardKey);
    }
}
