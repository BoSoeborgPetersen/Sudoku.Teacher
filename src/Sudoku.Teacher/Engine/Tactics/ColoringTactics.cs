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

    private static List<List<Field>> UniqueChains(List<List<Field>> chains)
    {
        //var filtered = chains.Where(c1 => !chains.Except(c1).Any(c2 => c1.Count == c2.Count && c1.All(c2.Contains))).ToList();
        var filtered = chains.Count() < 2 ? chains : chains.DistinctBy(c => string.Join(":", c.Select(f => f.ArrayPosition).Order())).ToList();
        return filtered;
    }

    private static List<List<Field>> BuildChains(GameBoard gb, int c, Fields chain, Fields fields)
    {
        //return BuildChain(chain.Concat(fields.Take(1)), fields.Skip(1));
        return fields.Any() && fields.Where(f => chain.Any(f2 => HasStrongLink(gb, f, f2, c))) is var linkedFields && linkedFields.Any() ?
            linkedFields.SelectMany(f => UniqueChains(BuildChains(gb, c, chain.Concat(Fields(f)), fields.Except(f)))).ToList()
            : new() { chain.ToList() };
    }

    private static List<List<Field>> Chains(GameBoard gb, int c)
    {
        //var fields = gb.Fields.Unsolved().WithCandidate(c);
        ////List<List<Field>> chains = UniqueChains(fields.SelectMany(f => UniqueChains(BuildChains(gb, c, Fields(f), fields.Except(f))).Where(c1 => c1.Count() > 1)).ToList()).ToList();
        //List<List<Field>> chains = fields.SelectMany(f => UniqueChains(BuildChains(gb, c, Fields(f), fields.Except(f))).Where(c1 => c1.Count() > 1)).ToList();
        //var chains2 = UniqueChains(chains);
        //return chains;

        //var chains = gb.Fields.Unsolved().WithCandidate(c).Permute(chain => chain.All(f1 => chain.Except(f1).Any(f2 => HasStrongLink(gb, f1, f2, c)))).Where(set => set.Count() > 1).Select(set => set.ToList()).ToList();
        //Func<IEnumerable<Field>,bool> filter = chain => chain.Count() < 2 || chain.All(f1 => chain.Except(f1).Any(f2 => f2.ArrayPosition > f1.ArrayPosition && HasStrongLink(gb, f1, f2, c)));
        //Func<IEnumerable<Field>,bool> filter = chain => 
        //chain.Count() < 2 || chain.All(f1 => chain.Except(f1).Any(f2 => HasStrongLink(gb, f1, f2, c)));
        //Func<IEnumerable<Field>,bool> filter = chain => chain.Count() < 2 || HasStrongLink(gb, chain.First(), chain.Skip(1).First(), c);
        Func<IEnumerable<Field>, bool> filter = chain => chain.Count() < 2 || chain.Except(chain.First()).Any(f2 => HasStrongLink(gb, chain.First(), f2, c));
        var chains = gb.Fields.Unsolved().WithCandidate(c).CartesianProductWhere(filter).Where(set => set.Count() > 1).Select(set => set.ToList()).ToList();
        var chains2 = chains.Where(chain => !chains.Except(chain).Any(chain2 => chain.All(chain2.Contains))).Select(set => set.ToList()).ToList();
        var chainPermutations = chains2.CartesianProductWhere(set => set.All(c1 => set.Except(c1).Any(c2 => c1.Any(c2.Contains)))).Select(set => set.SelectMany(y => y).Distinct().ToList()).ToList();
        return chainPermutations.Where(c1 => c1.Any() && !chainPermutations.Any(c2 => c2.Count() > c1.Count() && c1.Any(c2.Contains))).Select(set => set.ToList()).ToList();
    }

    private static void ColorChains(GameBoard gb, List<List<Field>> chains, int c, Dictionary<Field, int> colors)
    {
        foreach (var chain in chains)
            foreach (Field f1 in chain)
                colors[f1] = chain.Except(f1).Where(f => colors[f] != 0 && HasStrongLink(gb, f1, f, c)).Select(f => colors[f] % 2 + 1).FirstOrDefault(1);
    }

    private static IEnumerable<Opportunity> InconsistentChain(List<List<Field>> chains, int c, Dictionary<Field, int> colors)
    {
        foreach (List<Field> c1 in chains)
            foreach (Field f1 in c1)
                foreach (Field f2 in c1)
                    if (f2.ArrayPosition > f1.ArrayPosition && colors[f1] == colors[f2] && f1.SameBlock(f2))
                        if (c1.Where(f => colors[f] == colors[f1]).ToArray() is var f3s && f3s.Any())
                            yield return new RemoveFieldsCandidate(f3s, c,
                                new FieldsColoring(c1.Where(f => colors[f] == 1).ToArray(), 1),
                                new FieldsColoring(c1.Where(f => colors[f] == 2).ToArray(), 2),
                                new FieldsCandidateColoring(f3s, c, 2),
                                new FieldsCandidateColoring(c1.Where(f => colors[f] == ((colors[f1] % 2) + 1)).ToArray(), c, 3));
    }

    private static IEnumerable<Opportunity> ChainExcludes(GameBoard gb, List<List<Field>> chains, int c, Dictionary<Field, int> colors)
    {
        foreach (List<Field> c1 in chains)
            foreach (Field f1 in c1)
                foreach (Field f2 in c1)
                    if (f2.ArrayPosition > f1.ArrayPosition && colors[f1] == ((colors[f2] % 2) + 1))
                        if (gb.Fields.Unsolved().WithCandidate(c).Where(f => f1.SameBlock(f) && f2.SameBlock(f) && !c1.Contains(f)).ToArray() is var f3s && f3s.Any())
                            yield return new RemoveFieldsCandidate(f3s, c,
                                new FieldsColoring(f3s, 3),
                                new FieldsColoring(c1.Where(f => colors[f] == 1).ToArray(), 1),
                                new FieldsColoring(c1.Where(f => colors[f] == 2).ToArray(), 2),
                                new FieldsCandidateColoring(f3s, c, 2),
                                new FieldsCandidateColoring(c1.ToArray(), c, 3));
    }

    /// <summary>
    /// 15. Simple Coloring. 
    /// This tactic gets the chains build, by the getChains method, and then haves them solved by the solveChains method.
    /// </summary>
    public static IEnumerable<Opportunity> SimpleColoring(this GameBoard gb)
    {
        foreach (int c in Range(1, 9))
        {
            List<List<Field>> chains = Chains(gb, c);

            Dictionary<Field, int> colors = gb.Fields.ToDictionary(f => f, f => 0);
            ColorChains(gb, chains, c, colors);

            foreach (var opportunity in InconsistentChain(chains, c, colors))
                yield return opportunity;

            foreach (var opportunity in ChainExcludes(gb, chains, c, colors))
                yield return opportunity;

        }
    }

    private static IEnumerable<Opportunity> InconsistentChains(GameBoard gb)
    {
        Dictionary<Field, int> colors = gb.Fields.ToDictionary(f => f, f => 0);
        foreach (int c in Range(1, 9))
        {
            var chains = Chains(gb, c);
            ColorChains(gb, chains, c, colors);
            //if (Chains(gb, c) is var chains && SolveChains(gb, chains, c, false) is var result && result.Item2 is var colors && result.Item1 is null)
            if (!InconsistentChain(chains, c, colors).Any())
                foreach (var c1 in chains)
                    foreach (var c2 in chains.Except(c1))
                        foreach (var f1 in c1)
                            foreach (var f2 in c1.Except(f1))
                                foreach (var f3 in c2.SameBlock(f1))
                                    foreach (var f4 in c2.Except(f3).SameBlock(f2))
                                        //if (!f1.SameColor(f2) && f3.SameColor(f4))
                                        if (colors[f1] != colors[f2] && colors[f3] == colors[f4])
                                            //if (c2.WithColor(f3.Color) is var f5s && f5s.Any())
                                            if (c2.Where(f => colors[f] == colors[f3]).ToArray() is var f5s && f5s.Any())
                                                yield return new RemoveFieldsCandidate(f5s.ToArray(), c,
                                                    new FieldsColoring(c1.Where(f => colors[f] == 1).ToArray(), 1),
                                                    new FieldsColoring(c1.Where(f => colors[f] == 2).ToArray(), 2),
                                                    new FieldsColoring(f5s, 3),
                                                    new FieldsColoring(c2.Where(f => !f5s.Contains(f)).ToArray(), 4),
                                                    new FieldsCandidateColoring(c1.ToArray(), c, 3),
                                                    new FieldsCandidateColoring(f5s, c, 2),
                                                    new FieldsCandidateColoring(c2.Where(f => !f5s.Contains(f)).ToArray(), c, 3));
        }
    }

    private static IEnumerable<Opportunity> ChainsExclude(GameBoard gb)
    {
        Dictionary<Field, int> colors = gb.Fields.ToDictionary(f => f, f => 0);
        foreach (int c in Range(1, 9))
        {
            var chains = Chains(gb, c);
            ColorChains(gb, chains, c, colors);
            //if (Chains(gb, c) is var chains && SolveChains(gb, chains, c, false) is var result && result.Item2 is var colors && result.Item1 is null)
            if (!InconsistentChain(chains, c, colors).Any())
                foreach (var c1 in chains)
                    foreach (var c2 in chains.Except(c1))
                        foreach (var f1 in c1)
                            foreach (var f2 in c1.Except(f1))
                                foreach (var f3 in c2.SameBlock(f1))
                                    foreach (var f4 in c2.Except(f3))
                                        //if ((colors[f1] != colors[f3] && colors[f2] != colors[f4]) || (colors[f1] == colors[f3] && colors[f2] == colors[f4]))
                                        if ((colors[f1] == colors[f3]) == (colors[f2] == colors[f4]))
                                            if (gb.Fields.Unsolved().WithCandidate(c).SameBlock(f2).SameBlock(f4).Where(f => !c1.Contains(f) && !c2.Contains(f)).ToArray() is var f5s && f5s.Any())
                                                yield return new RemoveFieldsCandidate(f5s.ToArray(), c,
                                                    //new FieldsColoring(f5s.ToArray(), ),
                                                    new FieldsColoring(c1.Where(f => colors[f] == 1).ToArray(), 1),
                                                    new FieldsColoring(c1.Where(f => colors[f] == 2).ToArray(), 2),
                                                    new FieldsColoring(c2.Where(f => colors[f] == 1).ToArray(), colors[f1] == colors[f3] ? 3 : 4),
                                                    new FieldsColoring(c2.Where(f => colors[f] == 2).ToArray(), colors[f1] == colors[f3] ? 4 : 3),
                                                    new FieldsCandidateColoring(f5s, c, 2),
                                                    new FieldsCandidateColoring(c1.ToArray(), c, 3),
                                                    new FieldsCandidateColoring(c2.ToArray(), c, 3));
        }
    }

    /// <summary>
    /// 16. Multi Coloring. 
    /// This tactic gets the chains build for the given candidate, by the getChains method, and makes sure they can not be solved by the solveChains method.
    /// Then it  goes though each pair of chains and tries to to use rule 1 by doing the following. If it finds a pair of fields with one from the one chain, 
    /// and one from the other chain that shares the same block, and then finds two fields with one from the one chain and one from the other chain, 
    /// with the opposite combination of colors as before, meaning that if the first two fields has the same color, the other two fields must have different color, 
    /// and the other way around, then it colors or removes the fields from the chain, where the fields in each of the combinations have the same color, 
    /// and with the color that those fields have.
    /// If the use of rule 1 does not give result, it tries rule 2, which requires that rule 1 found af pair of fields, with one from each chain that had the same color 
    /// and finds a pair of fields with one in each chain, that has the same color, but a different color then the two fields found by rule 1, 
    /// then it fields all fields on the GameBoard sharing a block with both the fields and either colors or removes the candidate from these fields.
    /// Finally if the tactic is set to coloring the fields in the two chains and the ones found by rule 2 and the candidate in them gets colored.
    /// <summary>
    public static IEnumerable<Opportunity> MultiColoring(this GameBoard gb)
    {
        foreach (var o in InconsistentChains(gb))
            yield return o;
        foreach (var o in ChainsExclude(gb))
            yield return o;
    }
}
