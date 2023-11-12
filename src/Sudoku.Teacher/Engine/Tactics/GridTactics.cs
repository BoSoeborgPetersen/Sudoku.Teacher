using static Sudoku.Teacher.Engine.TacticEngine;
using static System.Linq.Enumerable;
using Sudoku.Teacher.Engine.Helpers;
using Sudoku.Teacher.Model.Result;
using Sudoku.Teacher.Model.Explain;

namespace Sudoku.Teacher.Engine.Tactics;

public static class GridTactics
{
    private static Line OppositeLine(GameBoard gb, Line l, Field f) => gb.Lines.Except(l).Single(l1 => l1.Fields.Contains(f));
    private static Line[] OppositeLines(GameBoard gb, Line[] lines, int c) =>
        lines.SelectMany(l => l.Fields.Unsolved().WithCandidate(c).Select(f => OppositeLine(gb, l, f))).DistinctBy(l => l.Position).ToArray();

    /// <summary>
    /// GridX. This tactic goes trough the lines and finds X with the same candidate only possible in maximum X fields of each line. 
    /// Then the candidate is remove from the opposite lines found with the getOppositeLines method, if they contain the candidate.
    /// </summary>
    public static IEnumerable<Opportunity> GridX(this GameBoard gb, int size)
    {
        foreach (int c in Range(1, 9))
            foreach (var lines in gb.Lines.Unsolved().WithCandidate(c).CartesianProductOfLength(size).Where(set => set.SameType() && set.All(l => l.CandidatesCount()[c] <= size)).Select(set => set.Cast<Line>().ToArray()))
                if (OppositeLines(gb, lines, c) is var oppositeLines && oppositeLines.Length == size)
                    if (oppositeLines.Unsolved().SelectMany(ol => ol.Fields.Unsolved().WithCandidate(c).Where(f => lines.All(l => !l.Fields.Contains(f)))) is IEnumerable<Field> fields && fields.Any())
                        yield return new RemoveFieldsCandidate(fields.ToArray(), c, new AreasColoring(oppositeLines, 2),
                            new AreasColoring(lines, 1), new AreasCandidateColoring(lines, c, 3),
                            new FieldsCandidateColoring(fields.ToArray(), c, 2));
    }

    /// <summary>
    /// 12. X-Wing (Grid 2 x 2). This tactic goes trough the lines and finds two with the same candidate only possible in exactly two fields of each line. 
    /// Then the candidate is remove from the opposite lines found with the getOppositeLines method, if they contain the candidate.
    /// </summary>
    public static IEnumerable<Opportunity> X_Wing(this GameBoard gb) => gb.GridX(2);

    /// <summary>
    /// 13. Sword-Fish (Grid 3 x 3). This tactic goes trough the lines and finds three with the same candidate only possible in maximum three fields of each line. 
    /// Then the candidate is remove from the opposite lines found with the getOppositeLines method, if they contain the candidate.
    /// </summary>
    public static IEnumerable<Opportunity> Sword_Fish(this GameBoard gb) => gb.GridX(3);

    /// <summary>
    /// 14. Jelly-Fish (Grid 4 x 4). This tactic goes trough the lines and finds four with the same candidate only possible in maximum four fields of each line. 
    /// Then the candidate is remove from the opposite lines found with the getOppositeLines method, if they contain the candidate.
    /// </summary>
    public static IEnumerable<Opportunity> Jelly_Fish(this GameBoard gb) => gb.GridX(4);

}
