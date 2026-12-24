using MetricExtender;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod;
using MonoMod.Cil;
using System.Collections.Generic;
using System.Linq;

internal class patch_CompletionScreen {
    public static Texture metricextenderGoLeft = AssetLoaderHelper.LoadTexture("textures/metricextender/window/arrow_left");
    public static Texture metricextenderGoLeftHover = AssetLoaderHelper.LoadTexture("textures/metricextender/window/arrow_left_hover");
    public static Texture metricextenderGoRight = AssetLoaderHelper.LoadTexture("textures/metricextender/window/arrow_right");
    public static Texture metricextenderGoRightHover = AssetLoaderHelper.LoadTexture("textures/metricextender/window/arrow_right_hover");

    private static int metricextenderShownMetricOffset;
    public static Dictionary<CustomMetric, ScoreDataForDisplay> metricextenderCustomData;

    [MonoModIgnore]
    public extern void orig_RenderFrame(float deltaTime);
    public void RenderFrame(float deltaTime) {
        orig_RenderFrame(deltaTime);
        if (GameLogic.instance.GetCurrentScreen() is CompletionScreen) {

            Vector2 size = new Vector2(1115f, 735f);
            Vector2 botomLeft = (InputManager.screenSize / 2 - size / 2).Rounded() + new Vector2(0f, -10f);
            if (InputManager.screenSize.Y >= 1080f) {
                botomLeft.Y += 110f;
            }

            if (UIUtils.BasicButton(metricextenderGoLeft, metricextenderGoLeftHover, metricextenderGoLeft, botomLeft + new Vector2(181f, 100f)).RenderAndCheckIfPressed(true, true)) {
                metricextenderShownMetricOffset--;
                Assets.sounds.click_button.PlaySound(1);
            }
            if (UIUtils.BasicButton(metricextenderGoRight, metricextenderGoRightHover, metricextenderGoRight, botomLeft + new Vector2(889f, 100f)).RenderAndCheckIfPressed(true, true)) {
                metricextenderShownMetricOffset++;
                Assets.sounds.click_button.PlaySound(1);
            }
        }
    }

    [MonoModReplace]
    protected void RenderHistograms(Vector2 pos) {
        
		CompletionScreen.PositionHolder positionHolder;
		positionHolder.pos = pos;
		if (solEditScrn.GetSolution().GetPuzzle().isTutorial)
		{
			RenderNoHistogramText(Translations.Translate("Histograms and leaderboards are not available for tutorial puzzles."), ref positionHolder);
			return;
		}
		if (solEditScrn.GetSolution().GetPuzzle().isCustom)
		{
			RenderNoHistogramText(Translations.Translate("Histograms and leaderboards are not available for custom puzzles."), ref positionHolder);
			return;
		}
		if (GameLogic.instance.settingsData.enableHermitMode.Get())
		{
			RenderNoHistogramText(Translations.Translate("Histograms and leaderboards are hidden when *hermit mode* is enabled."), ref positionHolder);
			return;
		}
		ScoreMetric primaryMetric = (solEditScrn.GetSolution().GetPuzzle().productionInfo.HasValue() ? ScoreMetric.Instructions : ScoreMetric.Footprint);
        ScoreMetric secondaryMetric = (solEditScrn.GetSolution().GetPuzzle().productionInfo.HasValue() ? ScoreMetric.Footprint : ScoreMetric.Instructions);
        List <ScoreDataForDisplay> scores = [
            scoreData[ScoreMetric.Cost],
            scoreData[ScoreMetric.Cycles],
            scoreData[primaryMetric],
            scoreData[secondaryMetric]
        ];
        scores.AddRange(metricextenderCustomData.Values);
        metricextenderShownMetricOffset = Utils.Modulo(metricextenderShownMetricOffset, scores.Count);

        UIUtils.RenderHistogram(scores[metricextenderShownMetricOffset],                                 positionHolder.pos + new Vector2(119f, 185f), false);
		UIUtils.RenderHistogram(scores[Utils.Modulo(metricextenderShownMetricOffset + 1, scores.Count)], positionHolder.pos + new Vector2(424f, 185f), false);
		UIUtils.RenderHistogram(scores[Utils.Modulo(metricextenderShownMetricOffset + 2, scores.Count)], positionHolder.pos + new Vector2(730f, 185f), false);
    }

    [MonoModIgnore] internal static void RenderNoHistogramText(LocString text, ref CompletionScreen.PositionHolder pos) { }
    [MonoModIgnore] protected readonly SolutionEditorScreen solEditScrn;
    [MonoModIgnore] protected Dictionary<ScoreMetric, ScoreDataForDisplay> scoreData;

    [MonoModILInject(".ctor")]
    static void PatchCtor(MethodDefinition method, CustomAttribute attribute) {
        ILCursor cursor = new(new ILContext(method));
        cursor.Index = cursor.Instrs.Count - 1;
        MethodDefinition onCtor = method.DeclaringType.Methods.First(m => m.Name.Equals("metricextenderCtor"));

        cursor.EmitNop();
        Instruction newAfter = cursor.Previous;
        Instruction oldAfter = cursor.Next;
        foreach (var instr in cursor.Instrs) {
            if (ReferenceEquals(instr.Operand, oldAfter))
                instr.Operand = newAfter;
        }
        foreach (var handler in method.Body.ExceptionHandlers) {
            if (ReferenceEquals(handler.TryEnd, oldAfter))
                handler.TryEnd = newAfter;
            if (ReferenceEquals(handler.TryStart, oldAfter))
                handler.TryStart = newAfter;
            if (ReferenceEquals(handler.FilterStart, oldAfter))
                handler.FilterStart = newAfter;
            if (ReferenceEquals(handler.HandlerStart, oldAfter))
                handler.HandlerStart = newAfter;
            if (ReferenceEquals(handler.HandlerEnd, oldAfter))
                handler.HandlerEnd = newAfter;
        }

        cursor.EmitLdarg0();
        cursor.EmitLdarg1();
        cursor.EmitLdarg2();
        cursor.EmitCall(onCtor);
    }

    public void metricextenderCtor(SolutionEditorScreen solEditScrn, bool saveProgress) {
        metricextenderCustomData = [];
        Solution solution = solEditScrn.GetSolution();
        Puzzle puzzle = solution.GetPuzzle();

        foreach (var metricGroup in MetricAPI.CustomMetrics) {

            Dictionary<int, ScoreDataForDisplay> scoreData = CustomScoreManager.GetCustomScoreDataForDisplay(puzzle, metricGroup.customId, solution);
            Dictionary<int, int> scores = [];
            int index = -1;

            bool anyUpdated = false;

            foreach (var metric in metricGroup.metrics) {
                index++;
                if (metric is null) continue;
                ((patch_ScoreDataForDisplay)scoreData[index]).IsCustom = true;
                ((patch_ScoreDataForDisplay)scoreData[index]).metric = metric;

                int? solutionValue = metric.Getter(solEditScrn);
                anyUpdated = true;

                if (solutionValue != null) {
                    scoreData[index].current = solutionValue.Value;
                    scores[index] = solutionValue.Value;
                }
                metricextenderCustomData[metric] = scoreData[index];
            }
            if (anyUpdated)
                CustomScoreManager.UpdateCustomScoresFromSolution(solution, metricGroup.customId, scores, saveProgress);
        }
    }
}
