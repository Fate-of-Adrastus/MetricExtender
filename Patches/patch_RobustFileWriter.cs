using MonoMod;
using System;

internal class patch_RobustFileWriter {
    internal void metricextenderClearTimer() {
        timeOfLastWrite = DateTime.MinValue;
    }

    [MonoModIgnore]
    private DateTime timeOfLastWrite;
}
