namespace Sudoku.Teacher.Engine.Helpers;

public static class FieldHelpers
{
    public static Field[] Fields(params Field[] fields) => fields;
    public static IEnumerable<int> SharedCandidates(Field[] fields) => fields.SelectMany(f => f.Candidates);
    public static IEnumerable<Field> WithColor(this IEnumerable<Field> fields, int color) => fields.Where(f => f.Color == color);
    public static IEnumerable<Field> Solved(this IEnumerable<Field> fields) => fields.Where(f => f.Solved);
    public static IEnumerable<Field> Unsolved(this IEnumerable<Field> fields) => fields.Where(f => !f.Solved);
    //public static IEnumerable<Field> Except(this IEnumerable<Field> fields, Field f) => fields.Except(new List<Field>() { f });
    //public static IEnumerable<Field> Except(this IEnumerable<Field> fields, Field f1) => fields.Where(f2 => f1 != f2);
    public static IEnumerable<Field> Except(this IEnumerable<Field> fields, params Field[] fields2) => fields.Where(f => !fields2.Contains(f));
    public static IEnumerable<Field> Except2(this IEnumerable<Field> fields, IEnumerable<Field> fields2) => fields.Where(f => !fields2.Contains(f));
    //public static IEnumerable<Field> After(this IEnumerable<Field> fields, Field f1) => fields.Where(f => f.ArrayPosition > f1.ArrayPosition);
    public static IEnumerable<Field> WithCandidate(this IEnumerable<Field> fields, int c) => fields.Where(f => f.HasCandidate(c));
    //public static IEnumerable<Field> WithCandidates(this IEnumerable<Field> fields, IEnumerable<int> candidates) => fields.Where(f => candidates.All(f.Candidates.Contains));
    public static IEnumerable<Field> WithCandidates(this IEnumerable<Field> fields, params int[] candidates) => fields.Where(f => candidates.All(f.Candidates.Contains));
    public static IEnumerable<Field> WithCandidateCount(this IEnumerable<Field> fields, int n) => fields.Where(f => f.Candidates.Count == n);
    public static IEnumerable<Field> WithMinCandidateCount(this IEnumerable<Field> fields, int n) => fields.Where(f => f.Candidates.Count >= n);
    public static IEnumerable<Field> WithMaxCandidateCount(this IEnumerable<Field> fields, int n) => fields.Where(f => f.Candidates.Count <= n);
    public static IEnumerable<Field> WithSharedCandidatesCount(this IEnumerable<Field> fields, IEnumerable<Field> fields2, int n) => fields.Where(f => fields2.Union(new Field[] { f }).SelectMany(f2 => f2.Candidates).Distinct().Count() == n);
    public static IEnumerable<Field[]> WithMaxSharedCandidatesCount(this IEnumerable<IEnumerable<Field>> sets, int n) => sets.Where(set => set.SelectMany(f2 => f2.Candidates).Distinct().Count() <= n).Select(set => set.ToArray());
    public static IEnumerable<Field[]> WithSameBlock(this IEnumerable<IEnumerable<Field>> sets) => sets.Where(set => set.Any() && set.Skip(1).All(f => f.SameBlock(set.First()))).Select(set => set.ToArray());
    public static IEnumerable<Field> SameBlock(this IEnumerable<Field> fields, Field f) => fields.Where(x => x.SameBlock(f));
    //public static IEnumerable<Field> HasAtLeastReversedCandidateCount(this IEnumerable<Field> fields, IEnumerable<int> candidates, int n) => fields.Where(f => f.Candidates.Except(candidates).Count > n);
    public static IEnumerable<Field> SameCandidates(this IEnumerable<Field> fields, Field f1) => fields.Where(f => f.Candidates.SequenceEqual(f1.Candidates));
    public static IEnumerable<Field> HasCandidates(this IEnumerable<Field> fields, Field f1) => fields.Where(f => f1.Candidates.All(f.Candidates.Contains));
    public static IEnumerable<Field> HasAnyCandidates(this IEnumerable<Field> fields, Field f1) => fields.Where(f => f1.Candidates.Any(f.Candidates.Contains));
    public static bool HasOtherCandidates(this IEnumerable<Field> fields, params int[] candidates) => fields.Any(f => f.Candidates.Any(c => !candidates.Contains(c)));

    public static bool HasMaxSharedCandidatesCount(this IEnumerable<Field> fields, int n) => fields.SelectMany(f2 => f2.Candidates).Distinct().Count() <= n;

    public static IEnumerable<Field> WithAnyCandidates(this IEnumerable<Field> fields, IEnumerable<int> candidates) => fields.Where(f => f.Candidates.Where(candidates.Contains).Any());
    public static IEnumerable<Field> WithAtLeastCandidateCount(this IEnumerable<Field> fields, IEnumerable<int> candidates, int n) => fields.Where(f => f.Candidates.Where(candidates.Contains).Count() >= n);
    public static IEnumerable<Field> WithAtLeastOtherCandidateCount(this IEnumerable<Field> fields, IEnumerable<int> candidates, int n) => fields.Where(f => f.Candidates.Where(c => !candidates.Contains(c)).Count() >= n);
    //public static IEnumerable<Field> WithAtLeastCandidateCountFromSharedCandidates(this IEnumerable<Field> fields, int n, params Field[] fields2) => fields.Where(f => f.Candidates.Where(SharedCandidates(fields2).Contains).Count() >= n);
}
