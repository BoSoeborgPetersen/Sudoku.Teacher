using Sudoku.Teacher.Engine.Helpers;
using Sudoku.Teacher.Model.Explain;
using Sudoku.Teacher.Model.Result;
using static Sudoku.Teacher.Engine.Helpers.FieldHelpers;
using static Sudoku.Teacher.Engine.TacticEngine;

namespace Sudoku.Teacher.Engine.Tactics;

public static class WingTactics
{
    /// <summary>
    /// 17. XY-Wing. 
    /// This tactic goes trough the fields and finds three fields, the first with the candidates (x,y), the second with (x,a), and the third with (y,a).
    /// Also the first and second field must have a weak link, the first and third field must have a weak link and the second and third must not have a weak link.
    /// Then all fields having a weak link with field two and three, can have the candidate a removed.
    /// </summary>
    public static IEnumerable<Opportunity> XY_Wing(this GameBoard gb)
    {
        foreach (Field f1 in gb.Fields.Unsolved().Where(x => x.CandidateCount == 2))
            foreach (Field f2 in gb.Fields.Unsolved().Except(f1).WithCandidateCount(2).Where(x => x.HasCandidateCount(f1.Candidates, 1) && f1.SameBlock(x)))
                foreach (Field f3 in gb.Fields.Unsolved().Except(f1, f2).Where(x => x.CandidateCount == 2 && x.HasCandidateCount(f1.Candidates, 1) && x.HasCandidateCount(f2.Candidates, 1) && f1.SameBlock(x) && !f2.SameBlock(x) && f1.Candidates.Union(f2.Candidates).Union(x.Candidates).Count() == 3))
                    if (gb.Fields.Unsolved().Except(f1, f2, f3).Where(x => x.SameBlock(f2) && x.SameBlock(f3) && x.HasCandidateCount(f2.Candidates.Intersect(f3.Candidates).ToList(), 1)).ToArray() is Field[] f4s && f4s.Any())
                        yield return new RemoveFieldsCandidates(f4s, f2.Candidates.Intersect(f3.Candidates),
                            new FieldColoring(f1, 1), new FieldColoring(f2, 3), new FieldColoring(f3, 3), new FieldsColoring(f4s, 2),
                            new FieldCandidatesColoring(f1, f1.Candidates, 3), new FieldCandidatesColoring(f2, f2.Candidates, 3),
                            new FieldCandidatesColoring(f3, f3.Candidates, 3),
                            new FieldsCandidatesColoring(f4s, f2.Candidates.Intersect(f3.Candidates), 2));
    }

    /// <summary>
    /// 18. XYZ-Wing. 
    /// This tactic goes trough the fields and finds three fields, the first with the candidates (x,y,a), the second with (x,a), and the third with (y,a).
    /// Also the first and second field must have a weak link, the first and third field must have a weak link and the second and third must not have a weak link.
    /// Then all fields having a weak link with field one, two and three, can have the candidate a removed.
    /// </summary>
    public static IEnumerable<Opportunity> XYZ_Wing(this GameBoard gb)
    {
        foreach (Field f1 in gb.Fields.Unsolved().WithCandidateCount(3))
            foreach (Field f2 in gb.Fields.Unsolved().Except(f1).WithCandidateCount(2).Where(x => x.HasCandidateCount(f1.Candidates, 2) && f1.SameBlock(x)))
                foreach (Field f3 in gb.Fields.Unsolved().Except(f1, f2).Where(x => x.CandidateCount == 2 && x.HasCandidateCount(f1.Candidates, 2) && f1.SameBlock(x) && !f2.SameBlock(x) && x.HasCandidateCount(f2.Candidates, 1)))
                    foreach (Field f4 in gb.Fields.Unsolved().Except(f1, f2, f3).Where(x => x.SameBlock(f1) && x.SameBlock(f2) && x.SameBlock(f3) && x.HasCandidateCount(f2.Candidates.Intersect(f3.Candidates).ToList(), 1)))
                        yield return new RemoveFieldsCandidates(new Field[] { f4 }, f2.Candidates.Intersect(f3.Candidates),
                            new FieldColoring(f1, 1), new FieldsColoring(Fields(f2, f3), 2), new FieldColoring(f4, 3),
                            new FieldCandidatesColoring(f1, f1.Candidates, 3), new FieldCandidatesColoring(f2, f2.Candidates, 3),
                            new FieldCandidatesColoring(f3, f3.Candidates, 3),
                            new FieldCandidatesColoring(f4, f2.Candidates.Intersect(f3.Candidates), 2));
    }

    /// <summary>
    /// 19. WXYZ-Wing. 
    /// This tactic goes trough the fields and finds four fields, the first with the candidates (x,y,z,a), the second with (x,a), the third with (y,a) and the fourth with (z,a).
    /// Also the first and second, the first and third, the first and fourth, and the second and third fields must have a weak link, while the second and fourth and the third and fourth fields must not have a weak link.
    /// Then all fields having a weak link with field one, two, three and four, can have the candidate a removed.
    /// </summary>
    public static IEnumerable<Opportunity> WXYZ_Wing(this GameBoard gb)
    {
        foreach (Field f1 in gb.Fields.Unsolved().WithCandidateCount(4))
            foreach (Field f2 in gb.Fields.Unsolved().Except(f1).WithCandidateCount(2).Where(x => x.HasCandidateCount(f1.Candidates, 2) && f1.SameBlock(x)))
                foreach (Field f3 in gb.Fields.Unsolved().Except(f1, f2).WithCandidateCount(2).Where(x => x.HasCandidateCount(f1.Candidates, 2) && f1.SameBlock(x) && f2.SameBlock(x) && x.HasCandidateCount(f2.Candidates, 1)))
                    foreach (Field f4 in gb.Fields.Unsolved().Except(f1, f2, f3).WithCandidateCount(2).Where(x => x != f1 && x != f2 && x != f3 && x.SameBlock(f1) && !x.SameBlock(f2) && !x.SameBlock(f3) && x.CandidateCount == 2 && x.HasCandidateCount(f1.Candidates, 2) && x.HasCandidateCount(f2.Candidates.Intersect(f3.Candidates).ToList(), 1)))
                        foreach (Field f5 in gb.Fields.Unsolved().Except(f1, f2, f3, f4).Where(x => x.SameBlock(f1) && x.SameBlock(f2) && x.SameBlock(f3) && x.SameBlock(f4) && x.HasCandidateCount(f2.Candidates.Intersect(f3.Candidates).ToList(), 1)))
                            yield return new RemoveFieldsCandidates(new Field[] { f5 }, f2.Candidates.Intersect(f3.Candidates),
                                new FieldColoring(f1, 1), new FieldColoring(f2, 2), new FieldColoring(f3, 2), new FieldColoring(f4, 2),
                                new FieldColoring(f5, 3), new FieldCandidatesColoring(f1, f1.Candidates, 3), new FieldCandidatesColoring(f2, f2.Candidates, 3),
                                new FieldCandidatesColoring(f3, f3.Candidates, 3), new FieldCandidatesColoring(f4, f4.Candidates, 3),
                                new FieldCandidatesColoring(f5, f2.Candidates.Intersect(f3.Candidates), 2));

        //foreach (Field[] fields in gb.Fields.Unsolved().CartesianProductOfLength(5).WithSameBlock())
        //    if (fields[0].HasCandidateCount(4) )
    }
}
