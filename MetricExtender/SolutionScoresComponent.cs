using Quintessential;
using Quintessential.Components;
using Quintessential.Serialization;
using System.Collections.Generic;

namespace MetricExtender;

public class SolutionScoresComponent : ISolutionComponent {
    public static Identifier Id => "metricextender:custom_scores";
    Identifier IComponentBase<Solution>.Id => Id;

    internal static void Register() {
        Solution.RegisterComponent(Id, CODEC);
    }
    private static Codec<Dictionary<string, int>> scoresCodec = DictCodec<int>.Create(Codecs.INT);
    public static Codec<ISolutionComponent> CODEC = Codec<ISolutionComponent>.Create(
        scoresCodec.Seal("CustomScores", (ISolutionComponent component) => ((SolutionScoresComponent)component).CustomScores),
        (scores) => new SolutionScoresComponent() { CustomScores = scores }
    );
    public Dictionary<string, int> CustomScores = [];

    public void OnBind(Solution self) { }
    public void OnUnbind(Solution self) { }
}
