using System.Linq;

namespace Sudoku.Teacher.Engine.Helpers;

public static class CandidateHelpers
{
    public static int[] Candidates(params int[] candidates) => candidates;
    public static IEnumerable<int> ExceptCandidate(this IEnumerable<int> candidates, int c) => candidates.Except(new int[] { c });
    public static IEnumerable<int> CountInRange(this Dictionary<int, int> candidatesCount, int min, int max) => candidatesCount.Where(kv => min <= kv.Value && kv.Value <= max).Select(kv => kv.Key);
    public static Dictionary<int, int> Except(this Dictionary<int, int> candidatesCount, params int[] candidates) => candidatesCount.Where(cc => !candidates.Contains(cc.Key)).ToDictionary(kv => kv.Key, kv => kv.Value);
    // For { 1, 2, 3 } => { 1, 2, 3 }, { 1, 2 }, { 1, 3 }, { 1 }, { 2, 3 }, { 2 }, { 3 }, { }
    public static IEnumerable<IEnumerable<T>> CartesianProduct<T>(this IEnumerable<T> source)
        => source.Any() && CartesianProduct(source.Skip(1)) is IEnumerable<IEnumerable<T>> subsets ?
            subsets.Select(set => source.Take(1).Concat(set)).Concat(subsets) : Enumerable.Repeat(Enumerable.Empty<T>(), 1);
    public static IEnumerable<IEnumerable<T>> CartesianProductWhere<T>(this IEnumerable<T> source, Func<IEnumerable<T>, bool> predicate)
    {
        var temp = (source.Any() && CartesianProductWhere(source.Skip(1), predicate) is IEnumerable<IEnumerable<T>> subsets ?
                    subsets.Select(set => source.Take(1).Concat(set)).Where(set => set.Count() < 2 || predicate.Invoke(set)).Concat(subsets) : Enumerable.Repeat(Enumerable.Empty<T>(), 1)).ToArray();
        return temp;
    }
    //public static IEnumerable<IEnumerable<T>> AllPermutations<T>(this IEnumerable<T> source, Func<IEnumerable<T>, bool> predicate, int size = -1) =>
    //    size == 1 ? source.Select(t => new T[] { t }) :
    //        source.AllPermutations(predicate, size == -1 ? source.Count() : --size).SelectMany(t => source, (t1, t2) => t1.Concat(new T[] { t2 })).Where(set => set.Count() < 2 || predicate.Invoke(set));
    public static IEnumerable<T[]> Permute<T>(this IEnumerable<T> source, Func<IEnumerable<T>, bool> predicate)
    {
        return permut(source.ToArray(), Enumerable.Empty<T>());

        IEnumerable<T[]> permut(IEnumerable<T> remainder, IEnumerable<T> prefix) =>
            !remainder.Any() ? 
                new[] { prefix.ToArray() } :
                remainder.SelectMany((c, i) => permut(
                    remainder.Take(i).Concat(remainder.Skip(i + 1)).ToArray(),
                    prefix.Append(c)).Where(predicate.Invoke));
    }
    //{
    //    int[] work = new int[source.Length];
    //    for (int i = 0; i < work.Length; i++)
    //    {
    //        work[i] = i;
    //    }
    //    foreach (int[] index in GetIntPermutations(work, 0, work.Length))
    //    {
    //        T[] result = new T[index.Length];
    //        for (int i = 0; i < index.Length; i++) result[i] = source[index[i]];
    //        yield return result;
    //    }
    //}
    public static IEnumerable<T[]> CartesianProductOfLength<T>(this IEnumerable<T> source, int length) =>
        CartesianProduct(source).Where(set => set.Count() == length).Select(set => set.ToArray());
}
