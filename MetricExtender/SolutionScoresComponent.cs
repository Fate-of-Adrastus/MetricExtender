using Quintessential;
using Quintessential.Components;
using System.Collections.Generic;

namespace MetricExtender;

public class SolutionScoresComponent : ISolutionComponent {
    public static Identifier Id => "metricextender:custom_scores";
    Identifier IComponentBase<Solution>.Id => Id;
    public Dictionary<string, int> CustomScores = [];

    public void OnBind(Solution self) { }
    public void OnUnbind(Solution self) { }
}
