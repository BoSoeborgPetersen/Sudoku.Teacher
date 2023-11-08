namespace Sudoku.Teacher.Engine.Helpers;

public static class CandidateHelpers
{
    public static int[] Candidates(params int[] candidates) => candidates;
    public static IEnumerable<int> ExceptCandidate(this IEnumerable<int> candidates, int c) => candidates.Except(new int[] { c });
    public static IEnumerable<int> CountInRange(this Dictionary<int, int> candidatesCount, int min, int max) => candidatesCount.Where(kv => min <= kv.Value && kv.Value <= max).Select(kv => kv.Key);
    public static Dictionary<int, int> Except(this Dictionary<int, int> candidatesCount, params int[] candidates) => candidatesCount.Where(cc => !candidates.Contains(cc.Key)).ToDictionary(kv => kv.Key, kv => kv.Value);
    // For { 1, 2, 3 } => { 1, 2, 3 }, { 1, 2 }, { 1, 3 }, { 1 }, { 2, 3 }, { 2 }, { 3 }, { }
    public static IEnumerable<IEnumerable<T>> CartesianProduct<T>(this IEnumerable<T> source)
    {
        //if (!source.Any())
        //    return Enumerable.Repeat(Enumerable.Empty<T>(), 1);

        return source.Any() && CartesianProduct(source.Skip(1)) is IEnumerable<IEnumerable<T>> subsets ?
            subsets.Select(set => source.Take(1).Concat(set)).Concat(subsets) : Enumerable.Repeat(Enumerable.Empty<T>(), 1);

        //var haveNots = AllSubsets(source.Skip(1));
        //return haveNots.Select(set => source.Take(1).Concat(set)).Concat(haveNots);
    }
    public static IEnumerable<T[]> CartesianProductOfLength<T>(this IEnumerable<T> source, int length) =>
        CartesianProduct(source).Where(set => set.Count() == length).Select(set => set.ToArray());


}
