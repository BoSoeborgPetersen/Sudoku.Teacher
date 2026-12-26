using static System.Linq.Enumerable;

namespace Sudoku.Teacher.Engine.Tactics;

public static class ClaimTactics
{
    /// <summary>10. Line Claims Box.</summary>
    public static Opportunity? LineClaimsBox(this GameBoard gb) => Claim(gb.Lines, s => s.OthersInLine, s => s.OthersInBox);

    /// <summary>11. Box Claims Line.</summary>
    public static Opportunity? BoxClaimsLine(this GameBoard gb) => Claim(gb.Boxes, s => s.OthersInBox, s => s.OthersInLine);

    /// <summary>
    /// A section belongs to both a line and a box. When a candidate is only possible in one section of the one, the number has to be there,
    /// so the candidate can be removed from the other sections of the other.
    /// </summary>
    private static Opportunity? Claim(IEnumerable<Block> blocks, Func<Section, IEnumerable<Section>> inside, Func<Section, IEnumerable<Section>> outside)
    {
        foreach (Block block in blocks)
            foreach (int c in Range(1, 9).Where(c => !block.HasFinal(c)))
                foreach (Section section in block.Sections.Where(s => s.HasCandidate(c) && !inside(s).Any(i => i.HasCandidate(c))))
                    if (outside(section).Fields.WithCandidate(c).ToArray() is { Length: > 0 } fields)
                        return new RemoveCandidates(fields, [c],
                            new FieldColoring(block.Fields, 2),
                            new FieldColoring(outside(section).Fields, 1),
                            new CandidateColoring(section.Fields.WithCandidate(c), [c], Role.Reason),
                            new CandidateColoring(fields, [c], Role.Removed));
        return null;
    }
}
