namespace Sudoku.Teacher.Engine.Helpers;

public static class FieldHelpers
{
    public static IEnumerable<Field> Solved(this IEnumerable<Field> fields) => fields.Where(f => f.Solved);
    public static IEnumerable<Field> Unsolved(this IEnumerable<Field> fields) => fields.Where(f => !f.Solved);
    //public static IEnumerable<Field> Except(this IEnumerable<Field> fields, Field f) => fields.Except(new List<Field>() { f });
    public static IEnumerable<Field> Except(this IEnumerable<Field> fields, Field f1) => fields.Where(f2 => f1 != f2);
    public static IEnumerable<Field> WithCandidate(this IEnumerable<Field> fields, int c) => fields.Where(f => f.HasCandidate(c));
    public static IEnumerable<Field> WithCandidates(this IEnumerable<Field> fields, IEnumerable<int> candidates) => fields.Where(f => candidates.All(f.Candidates.Contains));
    public static IEnumerable<Field> WithCandidateCount(this IEnumerable<Field> fields, int n) => fields.Where(f => f.Candidates.Count == n);
    public static IEnumerable<Field> WithMinCandidateCount(this IEnumerable<Field> fields, int n) => fields.Where(f => f.Candidates.Count >= n);
    public static IEnumerable<Field> WithMaxCandidateCount(this IEnumerable<Field> fields, int n) => fields.Where(f => f.Candidates.Count <= n);
    //public static IEnumerable<Field> HasAtLeastReversedCandidateCount(this IEnumerable<Field> fields, IEnumerable<int> candidates, int n) => fields.Where(f => f.Candidates.Except(candidates).Count > n);
    public static IEnumerable<Field> SameCandidates(this IEnumerable<Field> fields, Field f1) => fields.Where(f => f.Candidates.SequenceEqual(f1.Candidates));
    public static IEnumerable<Field> HasCandidates(this IEnumerable<Field> fields, Field f1) => fields.Where(f => f1.Candidates.All(f.Candidates.Contains));
    public static IEnumerable<Field> HasAnyCandidates(this IEnumerable<Field> fields, Field f1) => fields.Where(f => f1.Candidates.Any(f.Candidates.Contains));
}
