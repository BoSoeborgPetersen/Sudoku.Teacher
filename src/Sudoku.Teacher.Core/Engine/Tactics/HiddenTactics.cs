using static System.Linq.Enumerable;

namespace Sudoku.Teacher.Engine.Tactics;

public static class HiddenTactics
{
    /// <summary>
    /// 3. Hidden Singles.
    /// Solves a field with a candidate that is not possible in any other field of a block.
    /// </summary>
    public static Opportunity? HiddenSingles(this GameBoard gb)
    {
        foreach (Block block in gb.Blocks)
            foreach (int c in Range(1, 9))
                if (block.Fields.WithCandidate(c).Take(2).ToArray() is [var field])
                    return new SolveField(field, c, block, new FieldColoring(block.Fields, 1), new CandidateColoring([field], [c], Role.Solution));
        return null;
    }

    /// <summary>5. Hidden Pairs.</summary>
    public static Opportunity? HiddenPairs(this GameBoard gb) => gb.HiddenX(2);

    /// <summary>7. Hidden Triples.</summary>
    public static Opportunity? HiddenTriples(this GameBoard gb) => gb.HiddenX(3);

    /// <summary>9. Hidden Quads.</summary>
    public static Opportunity? HiddenQuads(this GameBoard gb) => gb.HiddenX(4);

    /// <summary>
    /// Finds X candidates that are only possible in the same X fields of a block.
    /// Those fields will use all of the numbers, so the other candidates can be removed from them.
    /// </summary>
    private static Opportunity? HiddenX(this GameBoard gb, int size)
    {
        foreach (Block block in gb.Blocks)
            foreach (int[] candidates in block.Fields.Unsolved.SelectMany(f => f.Candidates).CountBy(c => c)
                .Where(n => n.Value >= 2 && n.Value <= size).Select(n => n.Key).Combinations(size))
                if (block.Fields.WithAnyCandidate(candidates).ToArray() is var fields && fields.Length == size
                    && fields.AllCandidates.Except(candidates).ToArray() is { Length: > 0 } others)
                    return new KeepCandidates(fields, candidates,
                        new FieldColoring(block.Fields, 1),
                        new CandidateColoring(fields, candidates, Role.Reason),
                        new CandidateColoring(fields, others, Role.Removed));
        return null;
    }
}
