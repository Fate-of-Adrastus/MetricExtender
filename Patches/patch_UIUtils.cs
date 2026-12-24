using MonoMod;
using System;

internal class patch_UIUtils {
    [MonoModIgnore]
    public static extern void orig_RenderHistogram(ScoreDataForDisplay data, Vector2 pos, bool renderDiff);
    [MonoModIgnore]
    private static readonly Texture[] histogramLines;

    public static void RenderHistogram(patch_ScoreDataForDisplay data, Vector2 pos, bool renderDiff) {
        if (data.IsCustom) {
            Bounds2 bounds0 = Bounds2.WithSize(pos, new Vector2(258f, 376f));

            TextureRenderer.Render(Assets.textures.histograms.frame, bounds0.Min);
            void RenderGraphLine(int value, int scale) {
                float num = (230 * value / scale + 17);
                TextureRenderer.Render(Assets.textures.histograms.tick, Color.White, bounds0.Min + new Vector2(num, 186f));
                TextureRenderer.Render(histogramLines[value % histogramLines.Length], Color.White.WithAlpha(0.4f), bounds0.Min + new Vector2(num, 186f));
            }

            if (data.histogramData.HasValue() && data.histogramData.GetValue().maxScore > 0 && data.histogramData.GetValue().buckets.Length != 0) {

                HistogramData histogramData = data.histogramData.GetValue();
                int num = 118;
                int height = 126;
                for (int i = 0; i < histogramData.buckets.Length + 1; i++) {
                    RenderGraphLine(i, histogramData.buckets.Length);
                }
                int num2 = 0;
                for (int j = 0; j < histogramData.buckets.Length; j++) {
                    int num3 = 230 * j / histogramData.buckets.Length + 18;
                    int num4 = 230 * (j + 1) / histogramData.buckets.Length + 18 - num3;
                    int num5 = (int)(num * histogramData.buckets[j]);
                    Bounds2 bounds = Bounds2.WithCorners(new Vector2(0f, 0f), new Vector2(1f, histogramData.buckets[j]));
                    TextureRenderer.Render(Assets.textures.histograms.bar, Color.White, bounds0.Min + new Vector2(num3, bounds0.Height - 184f), new Vector2(num4, num5), bounds);
                    TextureRenderer.Render(Assets.textures.white, UIConsts.darkTextColor, bounds0.Min + new Vector2(num3, bounds0.Height - 185f + num5), new Vector2(num4, 1f));
                    TextureRenderer.Render(Assets.textures.white, UIConsts.darkTextColor, bounds0.Min + new Vector2(num3, bounds0.Height - 185f + Math.Min(num5, num2)), new Vector2(1f, Math.Abs(num5 - num2) + 1));
                    num2 = num5;
                }
                if (histogramData.maxScore == 10) {
                    TextureRenderer.RenderText("0", bounds0.Min + new Vector2(15f, bounds0.Height - 202f), Assets.fonts.crimson_9_75, UIConsts.darkTextColor, TextAlignment.Left, 1f, 0.6f, float.MaxValue, float.MaxValue, 0, default, null, int.MaxValue, false, true);
                    TextureRenderer.RenderText("2", bounds0.Min + new Vector2(65f, bounds0.Height - 202f), Assets.fonts.crimson_9_75, UIConsts.darkTextColor, TextAlignment.Center, 1f, 0.6f, float.MaxValue, float.MaxValue, 0, default, null, int.MaxValue, false, true);
                    TextureRenderer.RenderText("4", bounds0.Min + new Vector2(111f, bounds0.Height - 202f), Assets.fonts.crimson_9_75, UIConsts.darkTextColor, TextAlignment.Center, 1f, 0.6f, float.MaxValue, float.MaxValue, 0, default, null, int.MaxValue, false, true);
                    TextureRenderer.RenderText("6", bounds0.Min + new Vector2(157f, bounds0.Height - 202f), Assets.fonts.crimson_9_75, UIConsts.darkTextColor, TextAlignment.Center, 1f, 0.6f, float.MaxValue, float.MaxValue, 0, default, null, int.MaxValue, false, true);
                    TextureRenderer.RenderText("8", bounds0.Min + new Vector2(203f, bounds0.Height - 202f), Assets.fonts.crimson_9_75, UIConsts.darkTextColor, TextAlignment.Center, 1f, 0.6f, float.MaxValue, float.MaxValue, 0, default, null, int.MaxValue, false, true);
                    TextureRenderer.RenderText("10", bounds0.Min + new Vector2(252f, bounds0.Height - 202f), Assets.fonts.crimson_9_75, UIConsts.darkTextColor, TextAlignment.Right, 1f, 0.6f, float.MaxValue, float.MaxValue, 0, default, null, int.MaxValue, false, true);
                } else {
                    TextureRenderer.RenderText("0", bounds0.Min + new Vector2(15f, bounds0.Height - 201f), Assets.fonts.crimson_9_75, UIConsts.darkTextColor, TextAlignment.Left, 1f, 0.6f, float.MaxValue, float.MaxValue, 0, default, null, int.MaxValue, false, true);
                    TextureRenderer.RenderText(data.metric.FormatScore(histogramData.maxScore / 4), bounds0.Min + new Vector2(76f, bounds0.Height - 202f), Assets.fonts.crimson_9_75, UIConsts.darkTextColor, TextAlignment.Center, 1f, 0.6f, float.MaxValue, float.MaxValue, 0, default, null, int.MaxValue, false, true);
                    TextureRenderer.RenderText(data.metric.FormatScore(histogramData.maxScore * 2 / 4), bounds0.Min + new Vector2(133f, bounds0.Height - 202f), Assets.fonts.crimson_9_75, UIConsts.darkTextColor, TextAlignment.Center, 1f, 0.6f, float.MaxValue, float.MaxValue, 0, default, null, int.MaxValue, false, true);
                    TextureRenderer.RenderText(data.metric.FormatScore(histogramData.maxScore * 3 / 4), bounds0.Min + new Vector2(191f, bounds0.Height - 202f), Assets.fonts.crimson_9_75, UIConsts.darkTextColor, TextAlignment.Center, 1f, 0.6f, float.MaxValue, float.MaxValue, 0, default, null, int.MaxValue, false, true);
                    TextureRenderer.RenderText(data.metric.FormatScore(histogramData.maxScore), bounds0.Min + new Vector2(252f, bounds0.Height - 202f), Assets.fonts.crimson_9_75, UIConsts.darkTextColor, TextAlignment.Right, 1f, 0.6f, float.MaxValue, float.MaxValue, 0, default, null, int.MaxValue, false, true);
                }

                int GetLineOffset(int score) {
                    int num = Utils.Clamp((score - 1) * histogramData.buckets.Length / histogramData.maxScore, 0, histogramData.buckets.Length - 1);
                    return Utils.Clamp((int)(230f * (num + 0.5f) / histogramData.buckets.Length) + 18, 0, 230);
                }

                if (data.current.HasValue()) {
                    TextureRenderer.Render(Assets.textures.white, UIConsts.darkTextColor, bounds0.Min + new Vector2(GetLineOffset(data.current.GetValue()) - 1, bounds0.Height - 185f), new Vector2(3f, height));
                } else if (renderDiff) {
                    if (data.previous.HasValue())
                        TextureRenderer.Render(Assets.textures.white, UIConsts.darkTextColor.WithAlpha(0.7f), bounds0.Min + new Vector2(GetLineOffset(data.previous.GetValue()), bounds0.Height - 185f), new Vector2(2f, height));
                    if (data.best.HasValue())
                        TextureRenderer.Render(Assets.textures.white, UIConsts.darkTextColor, bounds0.Min + new Vector2(GetLineOffset(data.best.GetValue()) - 1, bounds0.Height - 185f), new Vector2(3f, height));
                } else {
                    if (data.best.HasValue())
                        TextureRenderer.Render(Assets.textures.white, UIConsts.darkTextColor, bounds0.Min + new Vector2(GetLineOffset(data.best.GetValue()) - 1, bounds0.Height - 185f), new Vector2(3f, height));
                }
            } else {
                int num6 = 15;
                for (int k = 0; k < num6 + 1; k++) {
                    RenderGraphLine(k, num6);
                }
            }
            if (data.current.HasValue()) {
                if (data.previous.HasValue())
                    TextureRenderer.RenderText(string.Format(Translations.Translate("Prev: {0}").ToUpper(), data.metric.FormatScore(data.previous.GetValue())), bounds0.Min + new Vector2(250f, 321f), Assets.fonts.crimson_9_75, UIConsts.darkTextColor, TextAlignment.Right, 1f, 0.6f, float.MaxValue, float.MaxValue, 0, default, null, int.MaxValue, false, true);
                if (data.current.HasValue())
                    TextureRenderer.RenderText(string.Format(Translations.Translate("Now: {0}").ToUpper().FormatBold(true), data.metric.FormatScore(data.current.GetValue())), bounds0.Min + new Vector2(134f, 321f), Assets.fonts.crimson_9_75, UIConsts.darkTextColor, TextAlignment.Center, 1f, 0.6f, float.MaxValue, float.MaxValue, 0, default, null, int.MaxValue, false, true);
                if (data.best.HasValue())
                    TextureRenderer.RenderText(string.Format(Translations.Translate("Best: {0}").ToUpper(), data.metric.FormatScore(data.best.GetValue())), bounds0.Min + new Vector2(18f, 321f), Assets.fonts.crimson_9_75, UIConsts.darkTextColor, TextAlignment.Left, 1f, 0.6f, float.MaxValue, float.MaxValue, 0, default, null, int.MaxValue, false, true);
            } else if (renderDiff) {
                string orDefault = data.previous.Map(score => data.metric.FormatScore(score)).GetOrDefault(Translations.Translate("N/A"));
                TextureRenderer.RenderText(string.Format(Translations.Translate("This: {0}").ToUpper(), orDefault), bounds0.Min + new Vector2(250f, 321f), Assets.fonts.crimson_9_75, UIConsts.darkTextColor, TextAlignment.Right, 1f, 0.6f, float.MaxValue, float.MaxValue, 0, default, null, int.MaxValue, false, true);
                if (data.best.HasValue())
                    TextureRenderer.RenderText(string.Format(Translations.Translate("Best: {0}").ToUpper(), data.metric.FormatScore(data.best.GetValue())).FormatBold(true), bounds0.Min + new Vector2(18f, 321f), Assets.fonts.crimson_9_75, UIConsts.darkTextColor, TextAlignment.Left, 1f, 0.6f, float.MaxValue, float.MaxValue, 0, default, null, int.MaxValue, false, true);
            }
            Maybe<int> topPercentileScore = MaybeHelper.empty;
            if (GameLogic.instance.settingsData.showGlobalRecords.Get()) {
                topPercentileScore = GameLogic.instance.scoreManager.GetTopPercentile(data.leaderboardKey);
                if (topPercentileScore.HasValue()) {
                    TextureRenderer.Render(Assets.textures.histograms.global_record, bounds0.Min + new Vector2(13f, 136f));
                    TextureRenderer.RenderText(Translations.Translate("Top Percentile").ToUpper(), bounds0.Min + new Vector2(18f, bounds0.Height - 230f), Assets.fonts.crimson_10_5, UIConsts.darkTextColor, TextAlignment.Left, 1f, 0.6f, float.MaxValue, float.MaxValue, 0, default, null, int.MaxValue, false, true);
                    TextureRenderer.RenderText(data.metric.FormatScore(topPercentileScore.GetValue()), bounds0.Min + new Vector2(250f, bounds0.Height - 230f), Assets.fonts.crimson_10_5, UIConsts.darkTextColor, TextAlignment.Right, 1f, 0.6f, float.MaxValue, float.MaxValue, 0, default, null, int.MaxValue, false, true);
                }
            }
            GameLogic.instance.scoreManager.GetLeaderboardEntries(data.leaderboardKey).OnValue(leaderboardData => {
                int i = 0;
                while (i < leaderboardData.entries.Count) {
                    LeaderboardEntry leaderboardEntry = leaderboardData.entries[i];
                    int num = i * 25 + 230;
                    if (!topPercentileScore.HasValue()) {
                        goto IL_009E;
                    }
                    num += 25;
                    if (leaderboardData.entries.Count != ScoreManager.leaderboardEntriesToGet) {
                        goto IL_009E;
                    }
                    if (i != leaderboardData.entries.Count - 1) {
                        if (i == leaderboardData.entries.Count - 2 && leaderboardData.entries[^1].isPlayer) {
                            leaderboardEntry = leaderboardData.entries[^1];
                            goto IL_009E;
                        }
                        goto IL_009E;
                    }
                IL_01B3:
                    i++;
                    continue;
                IL_009E:
                    string text = leaderboardEntry.userDisplayName.EscapeFormatting();
                    string text2 = data.metric.FormatScore(leaderboardEntry.score);
                    if (leaderboardEntry.isPlayer) {
                        text = text.FormatBold(true);
                        text2 = text2.FormatBold(true);
                    }
                    TextureRenderer.RenderText(text, bounds0.Min + new Vector2(18f, bounds0.Height - num), Assets.fonts.crimson_10_5, UIConsts.darkTextColor, TextAlignment.Left, 1f, 0.6f, float.MaxValue, float.MaxValue, 0, default, null, int.MaxValue, false, true);
                    TextureRenderer.RenderText(text2, bounds0.Min + new Vector2(250f, bounds0.Height - num), Assets.fonts.crimson_10_5, UIConsts.darkTextColor, TextAlignment.Right, 1f, 0.6f, float.MaxValue, float.MaxValue, 0, default, null, int.MaxValue, false, true);
                    goto IL_01B3;
                }
            });
            TextureRenderer.RenderText(data.metric.Name.ToString().TranslateToUpper().FormatBold(true), bounds0.Center + new Vector2(2f, 151f), Assets.fonts.crimson_12, UIConsts.darkTextColor, TextAlignment.Center, 1f, 0.6f, float.MaxValue, float.MaxValue, 0, default, null, int.MaxValue, false, true);

        } else {
            orig_RenderHistogram(data, pos, renderDiff);
        }
    }
}
