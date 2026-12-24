using Quintessential;
using System.IO;

namespace MetricExtender;

internal class MetricExtender : QuintessentialMod, IDataMod {
    public static MetricExtender Instance { get; }
    public override string ModId => "metricextender";
    public static CustomScoresData CustomScoresData;

    public override void Load() { }

    public override void LoadContent() {
        CustomScoresData = new CustomScoresData(Path.Combine(PlatformBridge.savePath, "metricextender_custom_scores.dat"));
    }
    public override void LoadCompatContent() { }
    public override void FinaliseContent() { }

    public override void PostLoad() { }
	public override void Unload() { }
}
