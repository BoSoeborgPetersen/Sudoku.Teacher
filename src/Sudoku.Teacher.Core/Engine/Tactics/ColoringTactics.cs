using static System.Linq.Enumerable;

namespace Sudoku.Teacher.Engine.Tactics;

/// <summary>
/// Two fields have a strong link, when they are the only ones in a block that can be a number, so exactly one of them is that number.
/// Fields connected through strong links make up a chain, where they are colored with 1 and 2 in turn. Then all the fields with the one color
/// are the number, and none of those with the other color.
/// </summary>
public static class ColoringTactics
{
    private record Link(Field Field, int Color)
    {
        public bool Sees(Link other) => Field.SameBlock(other.Field);
    }

    /// <summary>
    /// 15. Simple Coloring.
    /// Finds a chain that either has a color with two fields in the same block, so that color is wrong,
    /// or has both colors in the blocks of another field, so that field can not be the number.
    /// </summary>
    public static Opportunity? SimpleColoring(this GameBoard gb) =>
        Range(1, 9).Select(c => gb.Chains(c) is var chains ? WrongColor(c, chains) ?? gb.SeesBothColors(c, chains) : null).FirstOrDefault(o => o is not null);

    /// <summary>
    /// 16. Multi Coloring.
    /// Finds two chains, where either both colors of the first have a field in the same block as one of the colors in the second, so that color is wrong,
    /// or where a color from each share a block, so at least one of the opposite colors is right, and fields that see both of those can not be the number.
    /// </summary>
    public static Opportunity? MultiColoring(this GameBoard gb)
    {
        // Chains with a wrong color are handled by Simple Coloring, and their colors can not be trusted.
        var candidates = Range(1, 9).Select(c => (Candidate: c, Chains: gb.Chains(c))).Where(x => WrongColor(x.Candidate, x.Chains) is null).ToList();

        return candidates.Select(x => WrongColorInSecond(x.Candidate, x.Chains)).FirstOrDefault(o => o is not null)
            ?? candidates.Select(x => gb.SeesOppositeColors(x.Candidate, x.Chains)).FirstOrDefault(o => o is not null);
    }

    private static List<List<Link>> Chains(this GameBoard gb, int c)
    {
        ILookup<Field, Field> strongLinks = gb.Blocks.Select(b => b.Fields.WithCandidate(c).ToArray()).Where(fields => fields.Length == 2)
            .SelectMany(fields => (Field[][])[fields, [fields[1], fields[0]]]).ToLookup(link => link[0], link => link[1]);

        List<List<Link>> chains = [];
        HashSet<Field> visited = [];
        foreach (Field first in gb.Fields.Where(f => strongLinks.Contains(f) && visited.Add(f)))
        {
            List<Link> chain = [new(first, 1)];
            for (int i = 0; i < chain.Count; i++)
                chain.AddRange(strongLinks[chain[i].Field].OrderBy(f => f.ArrayPosition).Where(visited.Add).Select(f => new Link(f, Opposite(chain[i].Color))));
            chains.Add(chain);
        }
        return chains;
    }

    private static Opportunity? WrongColor(int c, List<List<Link>> chains) =>
        (from chain in chains
         from l1 in chain
         from l2 in chain
         where l1.Color == l2.Color && l1.Field.ArrayPosition < l2.Field.ArrayPosition && l1.Sees(l2)
         select new RemoveCandidates(WithColor(chain, l1.Color), [c],
         [
             .. Colors(chain),
             new CandidateColoring(WithColor(chain, l1.Color), [c], Role.Removed),
             new CandidateColoring(WithColor(chain, Opposite(l1.Color)), [c], Role.Reason)
         ])).FirstOrDefault();

    private static Opportunity? SeesBothColors(this GameBoard gb, int c, List<List<Link>> chains) =>
        (from chain in chains
         from l1 in chain
         from l2 in chain
         where l1.Color != l2.Color && l1.Field.ArrayPosition < l2.Field.ArrayPosition
         let fields = gb.Fields.WithCandidate(c).SeenBy([l1.Field, l2.Field]).Except(Fields(chain)).ToArray()
         where fields.Length > 0
         select new RemoveCandidates(fields, [c],
         [
             new FieldColoring(fields, 3),
             .. Colors(chain),
             new CandidateColoring(fields, [c], Role.Removed),
             new CandidateColoring(Fields(chain), [c], Role.Reason)
         ])).FirstOrDefault();

    private static Opportunity? WrongColorInSecond(int c, List<List<Link>> chains) =>
        (from chain1 in chains
         from chain2 in chains
         where chain1 != chain2
         from l1 in chain1
         from l2 in chain1
         where l1.Color != l2.Color
         from l3 in chain2
         where l3.Sees(l1)
         from l4 in chain2
         where l4 != l3 && l4.Color == l3.Color && l4.Sees(l2)
         let right = WithColor(chain2, Opposite(l3.Color))
         let wrong = WithColor(chain2, l3.Color)
         select new RemoveCandidates(wrong, [c],
         [
             .. Colors(chain1),
             new FieldColoring(wrong, 3),
             new FieldColoring(right, 4),
             new CandidateColoring([.. Fields(chain1), .. right], [c], Role.Reason),
             new CandidateColoring(wrong, [c], Role.Removed)
         ])).FirstOrDefault();

    private static Opportunity? SeesOppositeColors(this GameBoard gb, int c, List<List<Link>> chains) =>
        (from chain1 in chains
         from chain2 in chains
         where chain1 != chain2
         from l1 in chain1
         from l2 in chain1
         where l1.Color != l2.Color
         from l3 in chain2
         where l3.Sees(l1)
         from l4 in chain2
         where l4.Color != l3.Color
         let fields = gb.Fields.WithCandidate(c).SeenBy([l2.Field, l4.Field]).Except(Fields(chain1)).Except(Fields(chain2)).ToArray()
         where fields.Length > 0
         select new RemoveCandidates(fields, [c],
         [
             .. Colors(chain1),
             new FieldColoring(WithColor(chain2, l3.Color), l1.Color + 2),
             new FieldColoring(WithColor(chain2, l4.Color), l2.Color + 2),
             new CandidateColoring(fields, [c], Role.Removed),
             new CandidateColoring([.. Fields(chain1), .. Fields(chain2)], [c], Role.Reason)
         ])).FirstOrDefault();

    private static int Opposite(int color) => 3 - color;
    private static IEnumerable<Field> Fields(List<Link> chain) => chain.Select(l => l.Field);
    private static Field[] WithColor(List<Link> chain, int color) => [.. chain.Where(l => l.Color == color).Select(l => l.Field)];
    private static Coloring[] Colors(List<Link> chain) => [new FieldColoring(WithColor(chain, 1), 1), new FieldColoring(WithColor(chain, 2), 2)];
}
