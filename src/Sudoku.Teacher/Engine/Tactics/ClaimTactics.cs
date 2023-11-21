using Sudoku.Teacher.Engine.Helpers;
using Sudoku.Teacher.Model.Explain;
using Sudoku.Teacher.Model.Result;
using static Sudoku.Teacher.Engine.Helpers.AreaHelpers;
using static System.Linq.Enumerable;

namespace Sudoku.Teacher.Engine.Tactics;

public static class ClaimTactics
{

    /// <summary>
    /// 10. Line Claims Box. This tactic goes trough each line with two sections that does not have the candidate and one that does. 
    /// For the box containing the third section of the line, the candidate is remove from the fields not also part of the line.
    /// </summary>
    public static Opportunity LineClaimsBox(this GameBoard gb)
    {
        foreach (Line l1 in gb.Lines.Unsolved())
            foreach (int c1 in Range(0, 9).Where(c => !l1.HasFinal(c)))
                foreach (Section s1 in l1.Sections.WithCandidate(c1).Where(s => l1.Sections.Except(s).All(s2 => !s2.HasCandidate(c1))))
                    if (s1.Neighbors.Cast<Section>().ToArray() is Section[] neightbors && neightbors.Any(n => n.HasCandidate(c1)))
                        return new RemoveSectionsCandidate(neightbors, c1,
                            new AreaColoring(l1, 2), new AreasColoring(neightbors, 1),
                            new AreaCandidateColoring(s1, c1, 3), new AreasCandidateColoring(neightbors, c1, 2));
        return null;
    }

    /// <summary>
    /// 11. Box Claims Line. This tactic goes trough each box with two sections that does not have the candidate and one that does. 
    /// For the line containing the third section of the box, the candidate is remove from the fields not also part of the box.
    /// The sections in have to be the same kind, either all have to be horizontal sections or vertical sections.
    /// </summary>
    public static Opportunity BoxClaimsLine(this GameBoard gb)
    {
        foreach (Box b1 in gb.Boxes.Unsolved())
            foreach (int c1 in Range(0, 9).Where(c => !b1.HasFinal(c)))
                foreach (Section s1 in b1.Sections.WithCandidate(c1).Where(s => Areas(s.Before, s.After).All(s2 => !s2.HasCandidate(c1))))
                    if (s1.Line.Sections.Except(s1) is IEnumerable<Section> sections && sections.Any(s2 => s2.HasCandidate(c1)))
                        return new RemoveSectionsCandidate(sections.ToArray(), c1,
                            new AreaColoring(b1, 2), new AreasColoring(sections.Cast<Area>().ToArray(), 1),
                            new AreaCandidateColoring(b1, c1, 3), new AreasCandidateColoring(sections.Cast<Area>().ToArray(), c1, 2));
        return null;
    }

}
