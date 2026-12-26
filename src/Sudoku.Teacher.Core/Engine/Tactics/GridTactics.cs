using static System.Linq.Enumerable;

namespace Sudoku.Teacher.Engine.Tactics;

public static class GridTactics
{
    /// <summary>12. X-Wing (2 x 2).</summary>
    public static Opportunity? X_Wing(this GameBoard gb) => gb.GridX(2);

    /// <summary>13. Sword-Fish (3 x 3).</summary>
    public static Opportunity? Sword_Fish(this GameBoard gb) => gb.GridX(3);

    /// <summary>14. Jelly-Fish (4 x 4).</summary>
    public static Opportunity? Jelly_Fish(this GameBoard gb) => gb.GridX(4);

    /// <summary>
    /// Finds X rows where a candidate is only possible in the same X columns (or the other way around).
    /// Each of the rows will use the number in its own column, so the candidate can be removed from the rest of the columns.
    /// </summary>
    private static Opportunity? GridX(this GameBoard gb, int size)
    {
        foreach (int c in Range(1, 9))
            foreach (bool isRow in (bool[])[true, false])
                foreach (Line[] lines in gb.Lines.Where(l => l is Row == isRow && l.Fields.WithCandidate(c).Count() is var n && n > 0 && n <= size).Combinations(size))
                    if (lines.Fields.WithCandidate(c).Select(f => gb.Line(!isRow, f.Position(isRow))).Distinct().ToArray() is var crossing && crossing.Length == size
                        && crossing.Fields.WithCandidate(c).Except(lines.Fields).ToArray() is { Length: > 0 } fields)
                        return new RemoveCandidates(fields, [c],
                            new FieldColoring(crossing.Fields, 2),
                            new FieldColoring(lines.Fields, 1),
                            new CandidateColoring(lines.Fields.WithCandidate(c), [c], Role.Reason),
                            new CandidateColoring(fields, [c], Role.Removed));
        return null;
    }
}
