using Quintessential;
using System.Collections.Generic;
using System.Linq;

namespace MetricExtender;

public static class MetricAPI {
    internal static List<MetricGrouping> CustomMetrics = [];
    public static IEnumerable<CustomMetric> GetCustomMetrics() => CustomMetrics.SelectMany(group => group.metrics.Where(m => m != null));


    public static void AddCustomMetric(this QuintessentialMod mod, string metricGroupId, CustomMetric metric1, CustomMetric metric2, CustomMetric metric3, CustomMetric metric4) {
        if (!metricGroupId.All("0123456789_abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ".Contains))
            throw new System.Exception($"The metric group id '{metricGroupId}' must not contain special characters!");
        
        string id = mod.ModId + "-" + metricGroupId;
        if (CustomMetrics.Any(m => m.customId == id))
            throw new System.Exception($"A metric with the group id '{metricGroupId}' has already been added.");

        CustomMetrics.Add(new MetricGrouping() {
            customId = id,
            metrics = [metric1, metric2, metric3, metric4]
        });
    }

}
