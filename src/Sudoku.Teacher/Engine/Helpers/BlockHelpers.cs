namespace Sudoku.Teacher.Engine.Helpers;

public static class BlockHelpers
{
    public static IEnumerable<Block> WithFields(this IEnumerable<Block> blocks, IEnumerable<Field> fields) => blocks.Where(b => fields.All(b.Fields.Contains));
    public static IEnumerable<Block> With(this IEnumerable<Block> blocks, params Field[] fields) => blocks.Where(b => fields.All(b.Fields.Contains));
    public static IEnumerable<Block> Solved(this IEnumerable<Block> blocks) => blocks.Where(f => f.Solved);
    public static IEnumerable<T> Unsolved<T>(this IEnumerable<T> blocks) where T : Block => blocks.Where(f => !f.Solved);
    //public static IEnumerable<(int, int)> CandidatesCount(this Block block) => 
    //    block.Fields.Unsolved().SelectMany(f => f.Candidates).GroupBy(c => c).Select(g => (g.Key, g.Count()));
    public static IEnumerable<int> CandidatesWithCount(this Block block, int n) =>
        block.Fields.Unsolved().SelectMany(f => f.Candidates).GroupBy(c => c).Where(g => g.Count() == n).Select(g => g.Key);
    public static IEnumerable<Block> WithCandidateCount(this IEnumerable<Block> blocks, int c, int n) =>
        blocks.Where(b => b.HasCandidateCount(c, n));
    public static bool HasCandidateCount(this Block block, int c, int n) =>
        block.Fields.Unsolved().Where(f => f.HasCandidate(c)).Count() == n;
    //public static IEnumerable<IGrouping<int, int>> CandidatesCount(this Block block) => block.Fields.Unsolved().SelectMany(f => f.Candidates).GroupBy(c => c);
    //public static Dictionary<int, int> CandidatesCount(this Block block) => block.Fields.Unsolved().SelectMany(f => f.Candidates).GroupBy(c => c).ToDictionary(g => g.Key, g => g.Count());
}
