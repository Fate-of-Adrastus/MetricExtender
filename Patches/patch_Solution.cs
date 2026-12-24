using MetricExtender;
using MonoMod.Utils;

internal class patch_Solution {

    public static extern Maybe<Solution> orig_GetSolutionAt(string path);


    public static Maybe<Solution> GetSolutionAt(string path) {
        var orig = orig_GetSolutionAt(path);
        if (orig.HasValue()) {
            Solution solution = orig.GetValue();

            if (!solution.TryGetComponent(SolutionScoresComponent.Id, out var component)) {
                component = new SolutionScoresComponent();
                solution.AddComponent(component);
            }
            var scores = MetricExtender.MetricExtender.CustomScoresData.LoadAllForSolution(solution);
            ((SolutionScoresComponent)component).CustomScores.AddRange(scores);
        }
        return orig;
    }
}
