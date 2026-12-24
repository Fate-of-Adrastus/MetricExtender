using System;

namespace MetricExtender;

public class CustomMetric {

    /// <summary>
    /// Gets the value for the custom metric.<br/>
    /// If you return <i>null</i> the a value will not be stored for this solution.
    /// </summary>
    public Func<SolutionEditorScreen, int?> Getter;

    /// <summary>
    /// The name of this custom metric.
    /// </summary>
    public LocString Name;

    /// <summary>
    /// Used to format the score values before display.
    /// </summary>
    public Func<int, string> FormatScore;

    public CustomMetric(Func<SolutionEditorScreen, int?> getter, LocString name, Func<int, string> formatScore = null) {
        Getter = getter;
        Name = name;
        FormatScore = formatScore?? Utils.FormatInt;
    }
}

class MetricGrouping {
    public CustomMetric[] metrics;
    public string customId;
}
