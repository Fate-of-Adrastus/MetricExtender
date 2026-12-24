using Quintessential;

namespace MetricExtender;

internal class MetricExtender : QuintessentialMod, IDataMod {
    public static MetricExtender Instance { get; }
    public override string ModId => "metricextender";

    public override void Load() { }

    public override void LoadContent() {
        SolutionScoresComponent.Register();
    }
    public override void LoadCompatContent() { }
    public override void FinaliseContent() { }

    public override void PostLoad() { }
	public override void Unload() { }
}
