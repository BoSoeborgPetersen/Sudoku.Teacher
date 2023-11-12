using Sudoku.Teacher.Engine.Helpers;
using Sudoku.Teacher.Model.Explain;
using Sudoku.Teacher.Model.Result;
using static Sudoku.Teacher.Engine.Helpers.FieldHelpers;
using static System.Linq.Enumerable;

namespace Sudoku.Teacher.Engine.Tactics;

public static class HiddenTactics
{
    private static IEnumerable<IEnumerable<int>> CandidateCountSets(Block b, int count) =>
        b.CandidatesCount().CountInRange(2, count).ToArray() is var cands && cands.Length >= count ?
            cands.CartesianProductOfLength(count) : Repeat(Empty<int>(), 1);

    private static bool CheckFieldsWithCandidatesCountAndAnyOtherCandidates(IEnumerable<Field> fields, IEnumerable<int> candidates, int count) =>
        fields.WithAtLeastCandidateCount(candidates, 1).ToArray() is var fs && fs.Count() == count && fs.WithAtLeastOtherCandidateCount(candidates, 1).Any();

    /// <summary>
    /// HiddenX. This tactic goes trough each block and with help from the BlockCount method, checks each set of X candidates with a maximum of X occurrences each, 
    /// and if they are in the same X fields, then the other candidates in those fields are eliminated.
    /// </summary>
    public static IEnumerable<Opportunity> HiddenX(this GameBoard gb, int size)
    {
        foreach (Block b in gb.Blocks.Unsolved())
            foreach (var candidates in CandidateCountSets(b, size))
                if (CheckFieldsWithCandidatesCountAndAnyOtherCandidates(b.Fields.Unsolved(), candidates, size))
                    if (b.Fields.Unsolved().WithAnyCandidates(candidates).ToArray() is var fields && fields.Any())
                        yield return new KeepFieldsCandidates(fields, candidates, new BlockColoring(b, 1),
                            new FieldsCandidatesColoring(fields, candidates, 3), new KeepFieldsCandidatesColoring(fields, candidates, 2));
    }

    /// <summary>
    /// 3. Hidden Singles. 
    /// For each block with a candidate that is only present in one field, the candidate is used to solve that field.
    /// </summary>
    public static IEnumerable<Opportunity> HiddenSingles(this GameBoard gb)
    {
        foreach (Block b in gb.Blocks.Unsolved())
            foreach (int c in b.CandidatesWithCount(1))
                foreach (Field f in b.Fields.Unsolved().WithCandidate(c))
                    yield return new SolveField(f, c, new BlockColoring(b, 1), new FieldCandidateColoring(f, c, 1));
    }

    /// <summary>
    /// 5. Hidden Pairs. 
    /// For each block, checks each par of two candidates with exactly two occurrences each, 
    /// and if they are in the same two fields, then the other candidates in those fields are eliminated.
    /// </summary>
    public static IEnumerable<Opportunity> HiddenPairs(this GameBoard gb) => gb.HiddenX(2);

    /// <summary>
    /// 7. Hidden Triples. 
    /// For each block, checks each set of three candidates with a maximum of three occurrences each, 
    /// and if they are in the same three fields, then the other candidates in those fields are eliminated.
    /// </summary>
    public static IEnumerable<Opportunity> HiddenTriples(this GameBoard gb) => gb.HiddenX(3);

    /// <summary>
    /// 9. Hidden Quads. 
    /// For each block, checks each set of four candidates with a maximum of four occurrences each, 
    /// and if they are in the same four fields, then the other candidates in those fields are eliminated.
    /// </summary>
    public static IEnumerable<Opportunity> HiddenQuads(this GameBoard gb) => gb.HiddenX(4);

}
