using MetricExtender;
using Mono.Cecil;
using MonoMod;
using MonoMod.Cil;
using System.Collections.Generic;
using System.Linq;

internal class patch_PuzzleInfoScreen {

    private static int metricextenderShownMetricOffset;
    public static Dictionary<CustomMetric, ScoreDataForDisplay> metricextenderCustomData;

    [MonoModIgnore] private extern void orig_SelectSolution(Solution solution);
    private void SelectSolution(Solution solution) {
        orig_SelectSolution(solution);

        metricextenderCustomData = [];
        Puzzle puzzle = solution.GetPuzzle();
        foreach (var metricGroup in MetricAPI.CustomMetrics) {
            Dictionary<int, ScoreDataForDisplay> scoreData = CustomScoreManager.GetCustomScoreDataForDisplay(puzzle, metricGroup.customId, solution);
            int index = -1;
            foreach (var metric in metricGroup.metrics) {
                index++;
                if (metric is null) continue;
                ((patch_ScoreDataForDisplay)scoreData[index]).IsCustom = true;
                ((patch_ScoreDataForDisplay)scoreData[index]).metric = metric;
                metricextenderCustomData[metric] = scoreData[index];
            }
        }
    }


    [MonoModILInject("RenderFrame")]
    static void PatchSolutionButtonRender(MethodDefinition method, CustomAttribute attribute) {
        ILCursor cursor = new(new ILContext(method));
        MethodDefinition getText = method.DeclaringType.Methods.First(m => m.Name.Equals("metricextenderGetSolutionButtonText"));

        cursor.GotoNext(MoveType.After, instr => instr.MatchStloc(13));
        cursor.GotoNext(MoveType.Before, instr => instr.MatchStloc(13));
        int endCount = cursor.Index;
        cursor.GotoPrev(MoveType.Before, instr => instr.MatchLdstr("{0} {3}  /  {1} {4}  /  {2} {5}"));
        cursor.RemoveRange(endCount - cursor.Index);
        cursor.EmitLdarg0();
        cursor.EmitLdloc(11);
        cursor.EmitCall(getText);

        MethodDefinition displayMetrics = method.DeclaringType.Methods.First(m => m.Name.Equals("metricextenderDisplayMetrics"));
        cursor.GotoNext(MoveType.After, instr => instr.MatchStloc(29));
        while (cursor.Next != null)
            cursor.Remove();
        cursor.EmitLdarg0();
        cursor.EmitLdloc1();
        cursor.EmitCall(displayMetrics);
        cursor.EmitRet();
    }

    public void metricextenderDisplayMetrics(Vector2 pos) {

        if (UIUtils.BasicButton(patch_CompletionScreen.metricextenderGoLeft, patch_CompletionScreen.metricextenderGoLeftHover, patch_CompletionScreen.metricextenderGoLeft, pos + new Vector2(604, 100)).RenderAndCheckIfPressed(true, true)) {
            metricextenderShownMetricOffset--;
            Assets.sounds.click_button.PlaySound(1);
        }
        if (UIUtils.BasicButton(patch_CompletionScreen.metricextenderGoRight, patch_CompletionScreen.metricextenderGoRightHover, patch_CompletionScreen.metricextenderGoRight, pos + new Vector2(1383, 100)).RenderAndCheckIfPressed(true, true)) {
            metricextenderShownMetricOffset++;
            Assets.sounds.click_button.PlaySound(1);
        }

        ScoreMetric primaryMetric = (puzzle.productionInfo.HasValue() ? ScoreMetric.Instructions : ScoreMetric.Footprint);
        ScoreMetric secondaryMetric = (puzzle.productionInfo.HasValue() ? ScoreMetric.Footprint : ScoreMetric.Instructions);
        List<ScoreDataForDisplay> scores = [
            scoreData[ScoreMetric.Cost],
            scoreData[ScoreMetric.Cycles],
            scoreData[primaryMetric],
            scoreData[secondaryMetric]
        ];
        if (metricextenderCustomData != null)
            scores.AddRange(metricextenderCustomData.Values);
        metricextenderShownMetricOffset = Utils.Modulo(metricextenderShownMetricOffset, scores.Count);

        UIUtils.RenderHistogram(scores[metricextenderShownMetricOffset], pos + new Vector2(608f, 449f), true);
        UIUtils.RenderHistogram(scores[Utils.Modulo(metricextenderShownMetricOffset + 1, scores.Count)], pos + new Vector2(883f, 449f), true);
        UIUtils.RenderHistogram(scores[Utils.Modulo(metricextenderShownMetricOffset + 2, scores.Count)], pos + new Vector2(1159f, 449f), true);
    }
    public string metricextenderGetSolutionButtonText(Solution solution) {

        ScoreMetric primaryMetric = (puzzle.productionInfo.HasValue() ? ScoreMetric.Instructions : ScoreMetric.Footprint);
        ScoreMetric secondaryMetric = (puzzle.productionInfo.HasValue() ? ScoreMetric.Footprint : ScoreMetric.Instructions);
        LocString primaryName = (solution.GetPuzzle().productionInfo.HasValue() ? Translations.Translate("Instrs") : Translations.Translate("Area"));
        LocString secondaryName = (solution.GetPuzzle().productionInfo.HasValue() ? Translations.Translate("Area") : Translations.Translate("Instrs"));
        List<string> scores = [
            UIUtils.FormatMetricScore(ScoreMetric.Cost, solution.scores[ScoreMetric.Cost]) + " " + Translations.Translate("Cost"),
            UIUtils.FormatMetricScore(ScoreMetric.Cycles, solution.scores[ScoreMetric.Cycles]) + " " + Translations.Translate("Cycles"),
            UIUtils.FormatMetricScore(primaryMetric, solution.scores[primaryMetric]) + " " + primaryName,
            UIUtils.FormatMetricScore(primaryMetric, solution.scores[primaryMetric]) + " " + secondaryName,
        ];
        foreach (var metricGroup in MetricAPI.CustomMetrics) {
            int index = -1;
            foreach (var metric in metricGroup.metrics) {
                index++;
                if (metric is null) continue;
                string leaderboardKey = CustomScoreManager.GetCustomLeaderboardKey(puzzle, metricGroup.customId, (ScoreMetric)index);
                if ( solution.TryGetComponent(SolutionScoresComponent.Id, out var cp) && cp is SolutionScoresComponent scoresComponent &&
                    scoresComponent.CustomScores.TryGetValue(leaderboardKey, out int value) && value != -1
                ) {
                    scores.Add(metric.FormatScore(value) + " " + metric.Name);
                } else {
                    scores.Add("N/A " + metric.Name);
                }
            }
        }

        return string.Join("  /  ", [
            scores[Utils.Modulo(metricextenderShownMetricOffset, scores.Count)],
            scores[Utils.Modulo(metricextenderShownMetricOffset + 1, scores.Count)],
            scores[Utils.Modulo(metricextenderShownMetricOffset + 2, scores.Count)]
        ]);
    }
    [MonoModIgnore] private Puzzle puzzle;
    [MonoModIgnore] private Dictionary<ScoreMetric, ScoreDataForDisplay> scoreData;
}
