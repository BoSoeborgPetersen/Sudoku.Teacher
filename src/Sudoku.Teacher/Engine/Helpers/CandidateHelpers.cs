namespace Sudoku.Teacher.Engine.Helpers;

public static class CandidateHelpers
{
    public static int[] Candidates(params int[] candidates) => candidates;
    public static IEnumerable<int> ExceptCandidate(this IEnumerable<int> candidates, int c) => candidates.Except([c]);
    public static IEnumerable<int> CountInRange(this Dictionary<int, int> candidatesCount, int min, int max) => candidatesCount.Where(kv => min <= kv.Value && kv.Value <= max).Select(kv => kv.Key);
    public static Dictionary<int, int> Except(this Dictionary<int, int> candidatesCount, params int[] candidates) => candidatesCount.Where(cc => !candidates.Contains(cc.Key)).ToDictionary(kv => kv.Key, kv => kv.Value);
    /// <summary>
    /// All combinations with the given length, in the order of the source.
    /// For { 1, 2, 3 } with length 2 => { 1, 2 }, { 1, 3 }, { 2, 3 }
    /// </summary>
    public static IEnumerable<T[]> Combinations<T>(this IEnumerable<T> source, int length)
    {
        return Combine(source.ToArray(), 0, length);

        static IEnumerable<T[]> Combine(T[] items, int start, int length)
        {
            if (length == 0)
            {
                yield return [];
                yield break;
            }

            for (int i = start; i <= items.Length - length; i++)
                foreach (T[] rest in Combine(items, i + 1, length - 1))
                    yield return [items[i], .. rest];
        }
    }
}
