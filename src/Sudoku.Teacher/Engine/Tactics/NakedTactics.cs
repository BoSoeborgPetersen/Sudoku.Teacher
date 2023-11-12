using Sudoku.Teacher.Engine.Helpers;
using Sudoku.Teacher.Model.Explain;
using Sudoku.Teacher.Model.Result;
using static Sudoku.Teacher.Engine.Helpers.FieldHelpers;

namespace Sudoku.Teacher.Engine.Tactics;

public static class NakedTactics
{
    /// <summary>
    /// NakedX. 
    /// This tactic goes trough each block and finds X fields with some of the same X candidates, and only them. 
    /// Then the other fields of the block gets the X candidates eliminated.
    /// </summary>
    public static IEnumerable<Opportunity> NakedX(this GameBoard gb, int size)
    {
        foreach (Block b in gb.Blocks.Unsolved())
            foreach (Field[] fields in b.Fields.Unsolved().WithMaxCandidateCount(size).CartesianProductOfLength(size).WithMaxSharedCandidatesCount(size))
                if (b.Fields.Unsolved().Except2(fields).WithAnyCandidates(SharedCandidates(fields)).ToArray() is var fields2 && fields2.Any())
                    yield return new RemoveFieldsCandidates(fields2, SharedCandidates(fields),
                        new BlockColoring(b, 1),
                        new FieldsCandidatesColoring(fields2, SharedCandidates(fields), 2),
                        new FieldsCandidatesColoring(fields, SharedCandidates(fields), 3));
    }

    /// <summary>
    /// 2. NakedSingles. 
    /// Solves each field with only one possible value (candidate).
    /// </summary>
    public static IEnumerable<Opportunity> NakedSingles(this GameBoard gb) =>
        gb.Fields.Unsolved().WithCandidateCount(1).Select(f =>
            new SolveField(f, f.Candidates[0], new FieldCandidateColoring(f, f.Candidates[0], 1)));

    /// <summary>
    /// 4. Naked Pairs. 
    /// Goes through each block and finds two fields with the same two candidates, and only them. 
    /// Then the other fields of the block gets the two candidates eliminated.
    /// </summary>
    public static IEnumerable<Opportunity> NakedPairs(this GameBoard gb) => gb.NakedX(2);

    /// <summary>
    /// 6. Naked Triples. 
    /// Goes through each block and finds three fields with some of the same three candidates, and only them. 
    /// Then the other fields of the block gets the three candidates eliminated.
    /// </summary>
    public static IEnumerable<Opportunity> NakedTriples(this GameBoard gb) => gb.NakedX(3);

    /// <summary>
    /// 8. Naked Quads. 
    /// Goes through each block and finds four fields with some of the same four candidates, and only them. 
    /// Then the other fields of the block gets the four candidates eliminated.
    /// </summary>
    public static IEnumerable<Opportunity> NakedQuads(this GameBoard gb) => gb.NakedX(4);
}
