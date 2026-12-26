namespace Sudoku.Teacher.Engine.Tactics;

/// <summary>
/// A wing has a pivot, and some pincers that share a block with it, and have two candidates each.
/// Whatever number the pivot is, one of them has to be the candidate that the pincers have in common,
/// so that candidate can be removed from the fields that share a block with all of those that can be it.
/// </summary>
public static class WingTactics
{
    /// <summary>
    /// 17. XY-Wing.
    /// The pivot has the candidates (x,y), and the pincers have (x,a) and (y,a).
    /// </summary>
    public static Opportunity? XY_Wing(this GameBoard gb)
    {
        foreach ((Field pivot, Field p1, Field p2, int a) in gb.Wings(pivotCandidates: 2))
            if (gb.Fields.WithCandidate(a).SeenBy([p1, p2]).ToArray() is { Length: > 0 } fields)
                return Remove(a, fields, pivot, [p1, p2], pincerColor: 3, color: 2);
        return null;
    }

    /// <summary>
    /// 18. XYZ-Wing.
    /// The pivot has the candidates (x,y,a), and the pincers have (x,a) and (y,a).
    /// </summary>
    public static Opportunity? XYZ_Wing(this GameBoard gb)
    {
        foreach ((Field pivot, Field p1, Field p2, int a) in gb.Wings(pivotCandidates: 3))
            if (gb.Fields.WithCandidate(a).SeenBy([pivot, p1, p2]).FirstOrDefault() is { } field)
                return Remove(a, [field], pivot, [p1, p2], pincerColor: 2, color: 3);
        return null;
    }

    /// <summary>
    /// 19. WXYZ-Wing.
    /// The pivot has the candidates (x,y,z,a), and the pincers have (x,a), (y,a) and (z,a), where only the first two share a block.
    /// </summary>
    public static Opportunity? WXYZ_Wing(this GameBoard gb)
    {
        foreach (Field pivot in gb.UnsolvedFields.Where(f => f.CandidateCount == 4))
            if (gb.Pincers(pivot, shared: 2) is var pincers)
                foreach (Field p1 in pincers)
                    foreach (Field p2 in pincers.Where(p => p.SameBlock(p1) && p.HasCandidateCount(p1.Candidates, 1)))
                        if (Shared(p1, p2) is var a)
                            foreach (Field p3 in pincers.Where(p => !p.SameBlock(p1) && !p.SameBlock(p2) && p.HasCandidate(a) && HaveCandidates(4, p1, p2, p)))
                                if (gb.Fields.WithCandidate(a).SeenBy([pivot, p1, p2, p3]).FirstOrDefault() is { } field)
                                    return Remove(a, [field], pivot, [p1, p2, p3], pincerColor: 2, color: 3);
        return null;
    }

    private static IEnumerable<(Field Pivot, Field Pincer1, Field Pincer2, int Shared)> Wings(this GameBoard gb, int pivotCandidates) =>
        from pivot in gb.UnsolvedFields
        where pivot.CandidateCount == pivotCandidates
        let pincers = gb.Pincers(pivot, shared: pivotCandidates - 1)
        from p1 in pincers
        from p2 in pincers
        where !p1.SameBlock(p2) && p2.HasCandidateCount(p1.Candidates, 1) && HaveCandidates(3, pivot, p1, p2)
        select (pivot, p1, p2, Shared(p1, p2));

    private static Field[] Pincers(this GameBoard gb, Field pivot, int shared) =>
        [.. gb.UnsolvedFields.SeenBy([pivot]).Where(f => f.CandidateCount == 2 && f.HasCandidateCount(pivot.Candidates, shared))];

    private static int Shared(Field f1, Field f2) => f1.Candidates.Find(f2.HasCandidate);

    private static bool HaveCandidates(int count, params Field[] fields) => fields.AllCandidates.Count() == count;

    private static RemoveCandidates Remove(int candidate, Field[] fields, Field pivot, Field[] pincers, int pincerColor, int color) =>
        new(fields, [candidate],
            new FieldColoring([pivot], 1),
            new FieldColoring(pincers, pincerColor),
            new FieldColoring(fields, color),
            new CandidateColoring([pivot, .. pincers], Enumerable.Range(1, 9), Role.Reason),
            new CandidateColoring(fields, [candidate], Role.Removed));
}
