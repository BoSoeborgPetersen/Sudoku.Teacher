namespace Sudoku.Teacher.Engine.Tactics;

public static class NakedTactics
{
    /// <summary>
    /// 2. Naked Singles.
    /// Solves a field with only one candidate.
    /// </summary>
    public static Opportunity? NakedSingles(this GameBoard gb) =>
        gb.UnsolvedFields.FirstOrDefault(f => f.CandidateCount == 1) is { } field
            ? new SolveField(field, field.Candidates[0], null, new CandidateColoring([field], field.Candidates, Role.Solution)) : null;

    /// <summary>4. Naked Pairs.</summary>
    public static Opportunity? NakedPairs(this GameBoard gb) => gb.NakedX(2);

    /// <summary>6. Naked Triples.</summary>
    public static Opportunity? NakedTriples(this GameBoard gb) => gb.NakedX(3);

    /// <summary>8. Naked Quads.</summary>
    public static Opportunity? NakedQuads(this GameBoard gb) => gb.NakedX(4);

    /// <summary>
    /// Finds X fields in a block that only have the same X candidates between them.
    /// They will use all of those numbers, so the candidates can be removed from the other fields of the block.
    /// </summary>
    private static Opportunity? NakedX(this GameBoard gb, int size)
    {
        foreach (Block block in gb.Blocks)
            foreach (Field[] fields in block.Fields.Unsolved.Where(f => f.CandidateCount <= size).Combinations(size))
                if (fields.AllCandidates.ToArray() is var candidates && candidates.Length <= size
                    && block.Fields.WithAnyCandidate(candidates).Except(fields).ToArray() is { Length: > 0 } others)
                    return new RemoveCandidates(others, candidates,
                        new FieldColoring(block.Fields, 1),
                        new CandidateColoring(others, candidates, Role.Removed),
                        new CandidateColoring(fields, candidates, Role.Reason));
        return null;
    }
}
