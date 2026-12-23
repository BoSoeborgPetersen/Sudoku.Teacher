namespace Sudoku.Teacher.Engine.Helpers;

public static class AreaHelpers
{
    public static Area[] Areas(params Area[] areas) => areas;
    public static IEnumerable<T> Except<T>(this IEnumerable<T> source, params T[] values) => source.Where(x => !values.Contains(x));
    public static IEnumerable<T> WithCandidate<T>(this IEnumerable<T> areas, int c) where T : Area => areas.Where(f => f.HasCandidate(c));
    public static bool SameType(this IEnumerable<Area> areas) => areas.Any() && areas.All(a => a.GetType() == areas.First().GetType());
    public static Dictionary<int, int> CandidatesCount(this Area area) => area.Fields.Unsolved().SelectMany(f => f.Candidates).GroupBy(c => c).ToDictionary(g => g.Key, g => g.Count());
}
