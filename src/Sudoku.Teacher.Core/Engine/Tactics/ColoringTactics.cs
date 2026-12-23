using Sudoku.Teacher.Engine.Helpers;
using Sudoku.Teacher.Model.Explain;
using Sudoku.Teacher.Model.Result;
using static Sudoku.Teacher.Engine.Helpers.FieldHelpers;
using static System.Linq.Enumerable;
using Fields = System.Collections.Generic.IEnumerable<Sudoku.Teacher.Model.Field>;

namespace Sudoku.Teacher.Engine.Tactics;

public static class ColoringTactics
{
    // Maybe Call 'EitherOr'.
    private static bool HasStrongLink(GameBoard gb, Field f1, Field f2, int c) =>
        !f1.Solved && f1.HasCandidate(c) && !f2.Solved && f2.HasCandidate(c) && gb.Blocks.With(f1, f2).WithCandidateCount(c, 2).Any();

    /// <summary>
    /// Finds the chains for a candidate, i.e. the groups of (at least two) fields that are connected through strong links.
    /// </summary>
    private static List<List<Field>> Chains(GameBoard gb, int c)
    {
        List<List<Field>> chains = [];
        HashSet<Field> visited = [];
        foreach (Field f1 in gb.Fields.Unsolved().WithCandidate(c))
        {
            if (!visited.Add(f1)) continue;

            List<Field> chain = [f1];
            for (int i = 0; i < chain.Count; i++)
                chain.AddRange(gb.Fields.Where(f => !visited.Contains(f) && HasStrongLink(gb, chain[i], f, c)).ToList().Where(visited.Add));

            if (chain.Count > 1) chains.Add(chain);
        }
        return chains;
    }

    /// <summary>
    /// Colors the fields of each chain with alternating colors (1 and 2), so two fields with a strong link always have different colors.
    /// The fields of a chain are ordered, so each field (except the first) comes after a field that it has a strong link to.
    /// </summary>
    private static Dictionary<Field, int> ColorChains(GameBoard gb, List<List<Field>> chains, int c)
    {
        Dictionary<Field, int> colors = gb.Fields.ToDictionary(f => f, _ => 0);
        foreach (var chain in chains)
            foreach (Field f1 in chain)
                colors[f1] = chain.Where(f => colors[f] != 0 && HasStrongLink(gb, f1, f, c)).Select(f => OppositeColor(colors[f])).FirstOrDefault(1);
        return colors;
    }

    private static int OppositeColor(int color) => color % 2 + 1;

    private static Opportunity? InconsistentChain(List<List<Field>> chains, int c, Dictionary<Field, int> colors)
    {
        foreach (List<Field> c1 in chains)
            foreach (Field f1 in c1)
                foreach (Field f2 in c1)
                    if (f2.ArrayPosition > f1.ArrayPosition && colors[f1] == colors[f2] && f1.SameBlock(f2))
                        if (c1.Where(f => colors[f] == colors[f1]).ToArray() is var f3s && f3s.Any())
                            return new RemoveFieldsCandidate(f3s, c,
                                new FieldsColoring(c1.Where(f => colors[f] == 1).ToArray(), 1),
                                new FieldsColoring(c1.Where(f => colors[f] == 2).ToArray(), 2),
                                new FieldsCandidateColoring(f3s, c, 2),
                                new FieldsCandidateColoring(c1.Where(f => colors[f] == OppositeColor(colors[f1])).ToArray(), c, 3));
        return null;
    }

    private static Opportunity? ChainExcludes(GameBoard gb, List<List<Field>> chains, int c, Dictionary<Field, int> colors)
    {
        foreach (List<Field> c1 in chains)
            foreach (Field f1 in c1)
                foreach (Field f2 in c1)
                    if (f2.ArrayPosition > f1.ArrayPosition && colors[f1] == OppositeColor(colors[f2]))
                        if (gb.Fields.Unsolved().WithCandidate(c).Where(f => f1.SameBlock(f) && f2.SameBlock(f) && !c1.Contains(f)).ToArray() is var f3s && f3s.Any())
                            return new RemoveFieldsCandidate(f3s, c,
                                new FieldsColoring(f3s, 3),
                                new FieldsColoring(c1.Where(f => colors[f] == 1).ToArray(), 1),
                                new FieldsColoring(c1.Where(f => colors[f] == 2).ToArray(), 2),
                                new FieldsCandidateColoring(f3s, c, 2),
                                new FieldsCandidateColoring([.. c1], c, 3));
        return null;
    }

    /// <summary>
    /// 15. Simple Coloring.
    /// This tactic gets the chains build, by the getChains method, and then haves them solved by the solveChains method.
    /// </summary>
    public static Opportunity? SimpleColoring(this GameBoard gb)
    {
        foreach (int c in Range(1, 9))
        {
            var chains = Chains(gb, c);
            var colors = ColorChains(gb, chains, c);

            if ((InconsistentChain(chains, c, colors) ?? ChainExcludes(gb, chains, c, colors)) is Opportunity opportunity)
                return opportunity;
        }
        return null;
    }

    private static Opportunity? InconsistentChains(GameBoard gb)
    {
        foreach (int c in Range(1, 9))
        {
            var chains = Chains(gb, c);
            var colors = ColorChains(gb, chains, c);
            // Inconsistent chains are handled by Simple Coloring, and their colors can not be trusted.
            if (InconsistentChain(chains, c, colors) is null)
                foreach (var c1 in chains)
                    foreach (var c2 in chains.Except(c1))
                        foreach (var f1 in c1)
                            foreach (var f2 in c1.Except(f1))
                                foreach (var f3 in c2.SameBlock(f1))
                                    foreach (var f4 in c2.Except(f3).SameBlock(f2))
                                        if (colors[f1] != colors[f2] && colors[f3] == colors[f4])
                                            if (c2.Where(f => colors[f] == colors[f3]).ToArray() is var f5s && f5s.Any())
                                                return new RemoveFieldsCandidate(f5s, c,
                                                    new FieldsColoring(c1.Where(f => colors[f] == 1).ToArray(), 1),
                                                    new FieldsColoring(c1.Where(f => colors[f] == 2).ToArray(), 2),
                                                    new FieldsColoring(f5s, 3),
                                                    new FieldsColoring(c2.Where(f => !f5s.Contains(f)).ToArray(), 4),
                                                    new FieldsCandidateColoring([.. c1], c, 3),
                                                    new FieldsCandidateColoring(f5s, c, 2),
                                                    new FieldsCandidateColoring(c2.Where(f => !f5s.Contains(f)).ToArray(), c, 3));
        }
        return null;
    }

    private static Opportunity? ChainsExclude(GameBoard gb)
    {
        foreach (int c in Range(1, 9))
        {
            var chains = Chains(gb, c);
            var colors = ColorChains(gb, chains, c);
            // Inconsistent chains are handled by Simple Coloring, and their colors can not be trusted.
            if (InconsistentChain(chains, c, colors) is null)
                foreach (var c1 in chains)
                    foreach (var c2 in chains.Except(c1))
                        foreach (var f1 in c1)
                            foreach (var f2 in c1.Except(f1))
                                foreach (var f3 in c2.SameBlock(f1))
                                    foreach (var f4 in c2.Except(f3))
                                        // 'f1' and 'f3' can not both be true, so at least one of the opposite colors ('f2' or 'f4') is true.
                                        if (colors[f1] != colors[f2] && colors[f3] != colors[f4])
                                            if (gb.Fields.Unsolved().WithCandidate(c).SameBlock(f2).SameBlock(f4).Where(f => !c1.Contains(f) && !c2.Contains(f)).ToArray() is var f5s && f5s.Any())
                                                return new RemoveFieldsCandidate(f5s, c,
                                                    new FieldsColoring(c1.Where(f => colors[f] == 1).ToArray(), 1),
                                                    new FieldsColoring(c1.Where(f => colors[f] == 2).ToArray(), 2),
                                                    new FieldsColoring(c2.Where(f => colors[f] == 1).ToArray(), colors[f1] == colors[f3] ? 3 : 4),
                                                    new FieldsColoring(c2.Where(f => colors[f] == 2).ToArray(), colors[f1] == colors[f3] ? 4 : 3),
                                                    new FieldsCandidateColoring(f5s, c, 2),
                                                    new FieldsCandidateColoring([.. c1], c, 3),
                                                    new FieldsCandidateColoring([.. c2], c, 3));
        }
        return null;
    }

    /// <summary>
    /// 16. Multi Coloring.
    /// This tactic gets the chains build for the given candidate, by the getChains method, and makes sure they can not be solved by the solveChains method.
    /// Then it  goes though each pair of chains and tries to use rule 1 by doing the following. If it finds a pair of fields with one from the one chain,
    /// and one from the other chain that shares the same block, and then finds two fields with one from the one chain and one from the other chain,
    /// with the opposite combination of colors as before, meaning that if the first two fields has the same color, the other two fields must have different color,
    /// and the other way around, then it colors or removes the fields from the chain, where the fields in each of the combinations have the same color,
    /// and with the color that those fields have.
    /// If the use of rule 1 does not give result, it tries rule 2, which requires that rule 1 found af pair of fields, with one from each chain that had the same color
    /// and finds a pair of fields with one in each chain, that has the same color, but a different color then the two fields found by rule 1,
    /// then it fields all fields on the GameBoard sharing a block with both the fields and either colors or removes the candidate from these fields.
    /// Finally if the tactic is set to coloring the fields in the two chains and the ones found by rule 2 and the candidate in them gets colored.
    /// </summary>
    public static Opportunity? MultiColoring(this GameBoard gb)
    {
        return InconsistentChains(gb) ?? ChainsExclude(gb);
    }
}
